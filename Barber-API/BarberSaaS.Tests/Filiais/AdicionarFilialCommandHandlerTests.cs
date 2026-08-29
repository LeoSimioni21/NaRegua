using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.AssinaturasFiliais;
using BarberSaaS.Application.Filiais.Commands;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Domain.Assinaturas;
using BarberSaaS.Domain.Filiais;
using BarberSaaS.Domain.Planos;
using BarberSaaS.Tests.AssinaturasFiliais;
using Xunit;

namespace BarberSaaS.Tests.Filiais;

public class AdicionarFilialCommandHandlerTests
{
    private static AdicionarFilialRequest NovoRequest(int planoId = 1) => new(
        FilialName: "Barbearia 2",
        Address: "Rua Nova, 456",
        Phone: null,
        Latitude: -29.0,
        Longitude: -51.0,
        PlanoSaasId: planoId,
        CardToken: "card-token-456",
        Bandeira: "Visa",
        UltimosDigitos: "5678");

    private static (
        Mock<IFilialRepository> Filial,
        Mock<IAssinaturaFilialRepository> AssinaturaFilial,
        FakeMercadoPagoGateway Gateway,
        AssinaturaFilialFactory Factory) NovosMocks(PlanoSaas? plano = null)
    {
        var filialRepo = new Mock<IFilialRepository>();
        filialRepo.Setup(r => r.AddAsync(It.IsAny<Filial>())).Callback<Filial>(f => f.Id = 99).Returns(Task.CompletedTask);

        var assinaturaFilialRepo = new Mock<IAssinaturaFilialRepository>();
        assinaturaFilialRepo
            .Setup(r => r.GetPlanoByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(plano ?? new PlanoSaas { Id = 1, Nome = "Plano Completo", IntegrationType = "Interna", Price = 149.90m, IsActive = true });
        assinaturaFilialRepo
            .Setup(r => r.SalvarCartaoAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new BarberSaaS.Domain.Pagamentos.CartaoCredito { UserId = 1, MercadoPagoCardId = "x", Bandeira = "Visa", UltimosDigitos = "5678" });

        var gateway = new FakeMercadoPagoGateway();
        var factory = new AssinaturaFilialFactory(assinaturaFilialRepo.Object);

        return (filialRepo, assinaturaFilialRepo, gateway, factory);
    }

    [Fact]
    public async Task Cria_Filial_Com_OwnerId_Do_Chamador()
    {
        var (filialRepo, assinaturaFilialRepo, gateway, factory) = NovosMocks();
        Filial? adicionada = null;
        filialRepo.Setup(r => r.AddAsync(It.IsAny<Filial>())).Callback<Filial>(f => { f.Id = 99; adicionada = f; }).Returns(Task.CompletedTask);

        var handler = new AdicionarFilialCommandHandler(filialRepo.Object, assinaturaFilialRepo.Object, gateway, factory);
        var result = await handler.Handle(new AdicionarFilialCommand(OwnerId: 7, OwnerEmail: "dono@teste.com", NovoRequest()), CancellationToken.None);

        Assert.NotNull(adicionada);
        Assert.Equal(7, adicionada!.OwnerId);
        Assert.Equal(99, result.FilialId);
        Assert.Equal(1, gateway.ChamadasCriarAssinatura);
    }

    [Fact]
    public async Task Plano_Invalido_Nao_Chama_O_Gateway_Nem_Cria_Filial()
    {
        var (filialRepo, assinaturaFilialRepo, gateway, factory) = NovosMocks();
        assinaturaFilialRepo.Setup(r => r.GetPlanoByIdAsync(It.IsAny<int>())).ReturnsAsync((PlanoSaas?)null);

        var handler = new AdicionarFilialCommandHandler(filialRepo.Object, assinaturaFilialRepo.Object, gateway, factory);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new AdicionarFilialCommand(7, "dono@teste.com", NovoRequest()), CancellationToken.None));

        Assert.Equal(0, gateway.ChamadasCriarAssinatura);
        filialRepo.Verify(r => r.AddAsync(It.IsAny<Filial>()), Times.Never);
    }
}
