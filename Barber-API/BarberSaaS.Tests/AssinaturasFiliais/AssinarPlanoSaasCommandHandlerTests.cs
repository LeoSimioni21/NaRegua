using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.AssinaturasFiliais.Commands;
using BarberSaaS.Application.AssinaturasFiliais.DTOs;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Domain.Assinaturas;
using BarberSaaS.Domain.Pagamentos;
using BarberSaaS.Domain.Planos;
using Xunit;

namespace BarberSaaS.Tests.AssinaturasFiliais;

public class AssinarPlanoSaasCommandHandlerTests
{
    private static PlanoSaas NovoPlano(int id, string integrationType, bool ativo = true) => new()
    {
        Id = id,
        Nome = "Plano Teste",
        Price = 100m,
        BillingCycle = "Monthly",
        IntegrationType = integrationType,
        IsActive = ativo,
    };

    private static AssinarPlanoRequest NovoRequest(int planoId) => new(planoId, "card-token-123", "Visa", "1234");

    [Fact]
    public async Task Plano_Inexistente_Lanca_BusinessException()
    {
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetPlanoByIdAsync(It.IsAny<int>())).ReturnsAsync((PlanoSaas?)null);
        var gateway = new FakeMercadoPagoGateway();

        var handler = new AssinarPlanoSaasCommandHandler(repo.Object, gateway);
        var command = new AssinarPlanoSaasCommand(FilialId: 1, PayerUserId: 5, PayerEmail: "admin@teste.com", NovoRequest(planoId: 1));

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(command, CancellationToken.None));
        Assert.Equal(0, gateway.ChamadasCriarAssinatura);
    }

    [Fact]
    public async Task Primeira_Assinatura_Cria_Registro_Novo_Como_PendingPayment()
    {
        var plano = NovoPlano(id: 1, integrationType: "Interna");
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetPlanoByIdAsync(1)).ReturnsAsync(plano);
        repo.Setup(r => r.GetByFilialIdAsync(10)).ReturnsAsync((AssinaturaFilial?)null);
        repo.Setup(r => r.SalvarCartaoAsync(5, It.IsAny<string>(), "Visa", "1234"))
            .ReturnsAsync(new CartaoCredito { UserId = 5, MercadoPagoCardId = "x", Bandeira = "Visa", UltimosDigitos = "1234" });

        AssinaturaFilial? adicionada = null;
        repo.Setup(r => r.AddAsync(It.IsAny<AssinaturaFilial>()))
            .Callback<AssinaturaFilial>(a => adicionada = a)
            .Returns(Task.CompletedTask);

        var gateway = new FakeMercadoPagoGateway();

        var handler = new AssinarPlanoSaasCommandHandler(repo.Object, gateway);
        var command = new AssinarPlanoSaasCommand(FilialId: 10, PayerUserId: 5, PayerEmail: "admin@teste.com", NovoRequest(planoId: 1));

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(adicionada);
        Assert.Equal("PendingPayment", result.Status); // nunca libera antes do webhook confirmar
        Assert.Equal(1, gateway.ChamadasCriarAssinatura);
        Assert.Equal(0, gateway.ChamadasCancelar); // não havia assinatura anterior pra cancelar
        repo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Trocar_Plano_Com_Assinatura_Ativa_Cancela_A_Antiga_No_Mercado_Pago()
    {
        var planoNovo = NovoPlano(id: 2, integrationType: "Interna");
        var existente = new AssinaturaFilial
        {
            Id = 99,
            FilialId = 10,
            PlanoSaasId = 1,
            Status = "Active",
            MercadoPagoPreapprovalId = "preapproval-antigo",
        };

        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetPlanoByIdAsync(2)).ReturnsAsync(planoNovo);
        repo.Setup(r => r.GetByFilialIdAsync(10)).ReturnsAsync(existente);
        repo.Setup(r => r.SalvarCartaoAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new CartaoCredito { UserId = 5, MercadoPagoCardId = "x", Bandeira = "Visa", UltimosDigitos = "1234" });

        var gateway = new FakeMercadoPagoGateway();

        var handler = new AssinarPlanoSaasCommandHandler(repo.Object, gateway);
        var command = new AssinarPlanoSaasCommand(FilialId: 10, PayerUserId: 5, PayerEmail: "admin@teste.com", NovoRequest(planoId: 2));

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(1, gateway.ChamadasCancelar);
        Assert.Contains("preapproval-antigo", gateway.PreapprovalsCancelados);
        Assert.Equal(1, gateway.ChamadasCriarAssinatura);
        Assert.Equal("PendingPayment", result.Status);
        Assert.Equal(existente.Id, result.Id); // mesma linha reaproveitada (índice único em FilialId), nunca cria uma segunda
        repo.Verify(r => r.AddAsync(It.IsAny<AssinaturaFilial>()), Times.Never);
    }

    [Fact]
    public async Task Plano_Com_IntegrationType_Invalido_Lanca_BusinessException()
    {
        var plano = NovoPlano(id: 1, integrationType: "QualquerCoisa");
        var repo = new Mock<IAssinaturaFilialRepository>();
        repo.Setup(r => r.GetPlanoByIdAsync(1)).ReturnsAsync(plano);
        var gateway = new FakeMercadoPagoGateway();

        var handler = new AssinarPlanoSaasCommandHandler(repo.Object, gateway);
        var command = new AssinarPlanoSaasCommand(FilialId: 10, PayerUserId: 5, PayerEmail: "admin@teste.com", NovoRequest(planoId: 1));

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(command, CancellationToken.None));
    }
}
