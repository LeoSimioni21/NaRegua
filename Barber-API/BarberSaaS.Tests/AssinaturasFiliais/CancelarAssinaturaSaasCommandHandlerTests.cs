using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.AssinaturasFiliais.Commands;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Domain.Assinaturas;
using BarberSaaS.Domain.Filiais;
using BarberSaaS.Domain.Planos;
using Xunit;

namespace BarberSaaS.Tests.AssinaturasFiliais;

public class CancelarAssinaturaSaasCommandHandlerTests
{
    private static AssinaturaFilial NovaAssinaturaAtiva(string? preapprovalId = "preapproval-1") => new()
    {
        Id = 1,
        FilialId = 10,
        Status = "Active",
        MercadoPagoPreapprovalId = preapprovalId,
        Filial = new Filial { Id = 10, IntegrationType = "Interna" },
        PlanoSaas = new PlanoSaas { Id = 1, IntegrationType = "Interna" },
    };

    [Fact]
    public async Task Sem_Assinatura_Lanca_BusinessException()
    {
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetByFilialIdAsync(10)).ReturnsAsync((AssinaturaFilial?)null);
        var gateway = new FakeMercadoPagoGateway();

        var handler = new CancelarAssinaturaSaasCommandHandler(repo.Object, gateway);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(new CancelarAssinaturaSaasCommand(10), CancellationToken.None));
    }

    [Fact]
    public async Task Cancelamento_E_Imediato_Derruba_IntegrationType_Na_Hora()
    {
        var assinatura = NovaAssinaturaAtiva();
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetByFilialIdAsync(10)).ReturnsAsync(assinatura);
        var gateway = new FakeMercadoPagoGateway();

        var handler = new CancelarAssinaturaSaasCommandHandler(repo.Object, gateway);
        await handler.Handle(new CancelarAssinaturaSaasCommand(10), CancellationToken.None);

        Assert.Equal("Cancelled", assinatura.Status);
        Assert.NotNull(assinatura.CancelledAt);
        Assert.Equal("Externa", assinatura.Filial.IntegrationType); // perde o acesso na hora, sem esperar o fim do ciclo pago
        Assert.Equal(1, gateway.ChamadasCancelar);
        repo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Ja_Cancelada_Lanca_BusinessException_Sem_Chamar_O_Gateway_De_Novo()
    {
        var assinatura = NovaAssinaturaAtiva();
        assinatura.Status = "Cancelled";
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetByFilialIdAsync(10)).ReturnsAsync(assinatura);
        var gateway = new FakeMercadoPagoGateway();

        var handler = new CancelarAssinaturaSaasCommandHandler(repo.Object, gateway);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(new CancelarAssinaturaSaasCommand(10), CancellationToken.None));
        Assert.Equal(0, gateway.ChamadasCancelar);
    }
}
