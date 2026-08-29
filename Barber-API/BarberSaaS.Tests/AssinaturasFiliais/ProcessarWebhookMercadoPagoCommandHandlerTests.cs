using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application.AssinaturasFiliais.Commands;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Pagamento;
using BarberSaaS.Domain.Assinaturas;
using BarberSaaS.Domain.Filiais;
using BarberSaaS.Domain.Planos;
using Xunit;

namespace BarberSaaS.Tests.AssinaturasFiliais;

public class ProcessarWebhookMercadoPagoCommandHandlerTests
{
    private static AssinaturaFilial NovaAssinaturaPendente() => new()
    {
        Id = 1,
        FilialId = 10,
        Status = "PendingPayment",
        MercadoPagoPreapprovalId = "preapproval-1",
        Filial = new Filial { Id = 10, IntegrationType = "Externa" },
        PlanoSaas = new PlanoSaas { Id = 1, IntegrationType = "Interna" },
    };

    [Fact]
    public async Task Notificacao_De_Preapproval_Autorizada_Ativa_A_Assinatura_E_Libera_O_Plano()
    {
        var assinatura = NovaAssinaturaPendente();
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetByPreapprovalIdAsync("preapproval-1")).ReturnsAsync(assinatura);

        var gateway = new FakeMercadoPagoGateway { StatusRetornadoAoBuscarAssinatura = "authorized" };

        var handler = new ProcessarWebhookMercadoPagoCommandHandler(repo.Object, gateway);
        await handler.Handle(new ProcessarWebhookMercadoPagoCommand("subscription_preapproval", "preapproval-1"), CancellationToken.None);

        Assert.Equal("Active", assinatura.Status);
        Assert.Equal("Interna", assinatura.Filial.IntegrationType); // libera o plano que foi de fato pago
        repo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Notificacao_De_Pagamento_Aprovado_Tambem_Ativa_Via_PreapprovalId()
    {
        var assinatura = NovaAssinaturaPendente();
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetByPreapprovalIdAsync("preapproval-1")).ReturnsAsync(assinatura);

        var gateway = new FakeMercadoPagoGateway
        {
            PagamentoRetornado = new PagamentoResult("pay-1", "approved", "preapproval-1"),
        };

        var handler = new ProcessarWebhookMercadoPagoCommandHandler(repo.Object, gateway);
        await handler.Handle(new ProcessarWebhookMercadoPagoCommand("payment", "pay-1"), CancellationToken.None);

        Assert.Equal("Active", assinatura.Status);
        Assert.Equal("Interna", assinatura.Filial.IntegrationType);
    }

    [Fact]
    public async Task Pagamento_Sem_PreapprovalId_Vinculado_E_Ignorado()
    {
        var repo = new Mock<IAssinaturaFilialRepository>();
        var gateway = new FakeMercadoPagoGateway
        {
            PagamentoRetornado = new PagamentoResult("pay-1", "approved", null),
        };

        var handler = new ProcessarWebhookMercadoPagoCommandHandler(repo.Object, gateway);
        await handler.Handle(new ProcessarWebhookMercadoPagoCommand("payment", "pay-1"), CancellationToken.None);

        repo.Verify(r => r.GetByPreapprovalIdAsync(It.IsAny<string>()), Times.Never);
        repo.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task Assinatura_Nao_Encontrada_Nao_Estoura_Excecao()
    {
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetByPreapprovalIdAsync(It.IsAny<string>())).ReturnsAsync((AssinaturaFilial?)null);
        var gateway = new FakeMercadoPagoGateway();

        var handler = new ProcessarWebhookMercadoPagoCommandHandler(repo.Object, gateway);
        await handler.Handle(new ProcessarWebhookMercadoPagoCommand("preapproval", "id-desconhecido"), CancellationToken.None);

        repo.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task Assinatura_Ja_Cancelada_Por_Nos_Nunca_E_Reaberta_Por_Notificacao_Atrasada()
    {
        var assinatura = NovaAssinaturaPendente();
        assinatura.Status = "Cancelled";
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetByPreapprovalIdAsync("preapproval-1")).ReturnsAsync(assinatura);

        var gateway = new FakeMercadoPagoGateway { StatusRetornadoAoBuscarAssinatura = "authorized" };

        var handler = new ProcessarWebhookMercadoPagoCommandHandler(repo.Object, gateway);
        await handler.Handle(new ProcessarWebhookMercadoPagoCommand("preapproval", "preapproval-1"), CancellationToken.None);

        Assert.Equal("Cancelled", assinatura.Status);
        repo.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}
