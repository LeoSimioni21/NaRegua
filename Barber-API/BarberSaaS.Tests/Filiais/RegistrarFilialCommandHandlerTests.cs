using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.AssinaturasFiliais;
using BarberSaaS.Application.Filiais.Commands;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Auth;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Domain.Filiais;
using BarberSaaS.Domain.Pagamentos;
using BarberSaaS.Domain.Planos;
using BarberSaaS.Domain.User;
using BarberSaaS.Tests.AssinaturasFiliais;
using Xunit;

namespace BarberSaaS.Tests.Filiais;

public class RegistrarFilialCommandHandlerTests
{
    private static RegistrarFilialRequest NovoRequest(int planoId = 1) => new(
        FilialName: "Barbearia Teste",
        Address: "Rua Teste, 123",
        Phone: null,
        Latitude: -29.16,
        Longitude: -51.17,
        AdminName: "Admin Teste",
        AdminEmail: "admin@teste.com",
        PlanoSaasId: planoId,
        CardToken: "card-token-123",
        Bandeira: "Visa",
        UltimosDigitos: "1234",
        AdminPassword: "senha12345");

    private static (
        Mock<IFilialRepository> Filial,
        Mock<IUserRepository> User,
        Mock<IAssinaturaFilialRepository> AssinaturaFilial,
        Mock<IGoogleAuthService> Google,
        FakeMercadoPagoGateway Gateway,
        IAssinaturaFilialFactory Factory) NovosMocks(PlanoSaas? plano = null)
    {
        var filialRepo = new Mock<IFilialRepository>();
        filialRepo
            .Setup(r => r.RegistrarComAdminAsync(It.IsAny<Filial>(), It.IsAny<User>()))
            .ReturnsAsync((Filial f, User a) =>
            {
                f.Id = 1;
                a.Id = 1;
                return (f, a);
            });

        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var assinaturaFilialRepo = new Mock<IAssinaturaFilialRepository>();
        assinaturaFilialRepo
            .Setup(r => r.GetPlanoByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(plano ?? new PlanoSaas { Id = 1, Nome = "Plano Completo", IntegrationType = "Interna", Price = 149.90m, IsActive = true });
        assinaturaFilialRepo
            .Setup(r => r.SalvarCartaoAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new CartaoCredito { UserId = 1, MercadoPagoCardId = "x", Bandeira = "Visa", UltimosDigitos = "1234" });

        var googleAuth = new Mock<IGoogleAuthService>();
        var gateway = new FakeMercadoPagoGateway();
        var factory = new AssinaturaFilialFactory(assinaturaFilialRepo.Object);

        return (filialRepo, userRepo, assinaturaFilialRepo, googleAuth, gateway, factory);
    }

    [Fact]
    public async Task Falha_No_Gateway_Nao_Cria_Filial_Nem_Admin()
    {
        var (filialRepo, userRepo, assinaturaFilialRepo, googleAuth, _, factory) = NovosMocks();

        var gatewayComFalha = new Mock<BarberSaaS.Application.Interfaces.Pagamento.IMercadoPagoGateway>();
        gatewayComFalha
            .Setup(g => g.CriarAssinaturaAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>()))
            .ThrowsAsync(new BarberSaaS.Infrastructure.Pagamentos.MercadoPagoException("cartão recusado"));

        var handler = new RegistrarFilialCommandHandler(filialRepo.Object, userRepo.Object, assinaturaFilialRepo.Object, googleAuth.Object, gatewayComFalha.Object, factory);

        await Assert.ThrowsAsync<BarberSaaS.Infrastructure.Pagamentos.MercadoPagoException>(() =>
            handler.Handle(new RegistrarFilialCommand(NovoRequest()), CancellationToken.None));

        filialRepo.Verify(r => r.RegistrarComAdminAsync(It.IsAny<Filial>(), It.IsAny<User>()), Times.Never);
        assinaturaFilialRepo.Verify(r => r.AddAsync(It.IsAny<BarberSaaS.Domain.Assinaturas.AssinaturaFilial>()), Times.Never);
    }

    [Fact]
    public async Task Pagamento_Autorizado_Cria_Assinatura_Ja_Ativa()
    {
        var (filialRepo, userRepo, assinaturaFilialRepo, googleAuth, gateway, factory) = NovosMocks();
        gateway.StatusRetornadoAoCriar = "authorized";

        BarberSaaS.Domain.Assinaturas.AssinaturaFilial? adicionada = null;
        assinaturaFilialRepo
            .Setup(r => r.AddAsync(It.IsAny<BarberSaaS.Domain.Assinaturas.AssinaturaFilial>()))
            .Callback<BarberSaaS.Domain.Assinaturas.AssinaturaFilial>(a => adicionada = a)
            .Returns(Task.CompletedTask);

        var handler = new RegistrarFilialCommandHandler(filialRepo.Object, userRepo.Object, assinaturaFilialRepo.Object, googleAuth.Object, gateway, factory);
        await handler.Handle(new RegistrarFilialCommand(NovoRequest()), CancellationToken.None);

        Assert.NotNull(adicionada);
        Assert.Equal("Active", adicionada!.Status);
        Assert.NotNull(adicionada.NextBillingDate);
        filialRepo.Verify(r => r.RegistrarComAdminAsync(It.IsAny<Filial>(), It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task Pagamento_Nao_Autorizado_Na_Hora_Fica_PendingPayment_Mas_Barbearia_Ja_Existe()
    {
        var (filialRepo, userRepo, assinaturaFilialRepo, googleAuth, gateway, factory) = NovosMocks();
        gateway.StatusRetornadoAoCriar = "pending";

        BarberSaaS.Domain.Assinaturas.AssinaturaFilial? adicionada = null;
        assinaturaFilialRepo
            .Setup(r => r.AddAsync(It.IsAny<BarberSaaS.Domain.Assinaturas.AssinaturaFilial>()))
            .Callback<BarberSaaS.Domain.Assinaturas.AssinaturaFilial>(a => adicionada = a)
            .Returns(Task.CompletedTask);

        var handler = new RegistrarFilialCommandHandler(filialRepo.Object, userRepo.Object, assinaturaFilialRepo.Object, googleAuth.Object, gateway, factory);
        await handler.Handle(new RegistrarFilialCommand(NovoRequest()), CancellationToken.None);

        Assert.Equal("PendingPayment", adicionada!.Status);
        filialRepo.Verify(r => r.RegistrarComAdminAsync(It.IsAny<Filial>(), It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task Email_Ja_Cadastrado_Nunca_Chega_A_Cobrar_O_Cartao()
    {
        var (filialRepo, userRepo, assinaturaFilialRepo, googleAuth, gateway, factory) = NovosMocks();
        userRepo.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync(new User { Id = 5, Name = "X", Email = "admin@teste.com", Role = "Client" });

        var handler = new RegistrarFilialCommandHandler(filialRepo.Object, userRepo.Object, assinaturaFilialRepo.Object, googleAuth.Object, gateway, factory);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(new RegistrarFilialCommand(NovoRequest()), CancellationToken.None));
        Assert.Equal(0, gateway.ChamadasCriarAssinatura);
    }
}
