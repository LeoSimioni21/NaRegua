using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.Filiais.Commands;
using BarberSaaS.Application.Interfaces.Auth;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Domain.Filiais;
using BarberSaaS.Domain.User;
using Xunit;

namespace BarberSaaS.Tests.Filiais;

public class TrocarFilialAtivaCommandHandlerTests
{
    private static Filial NovaFilial(int id, int ownerId, string integrationType = "Interna") => new()
    {
        Id = id,
        Name = "Barbearia " + id,
        Address = "Rua X",
        IntegrationType = integrationType,
        OwnerId = ownerId,
    };

    [Fact]
    public async Task Nao_Deixa_Trocar_Para_Filial_De_Outro_Dono()
    {
        var filial = NovaFilial(id: 5, ownerId: 99); // dono é outro usuário, não quem chama
        var filialRepo = new Mock<IFilialRepository>();
        filialRepo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(filial);

        var userRepo = new Mock<IUserRepository>();
        var jwt = new Mock<IJwtTokenGenerator>();

        var handler = new TrocarFilialAtivaCommandHandler(filialRepo.Object, userRepo.Object, jwt.Object);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new TrocarFilialAtivaCommand(OwnerId: 7, FilialId: 5), CancellationToken.None));

        jwt.Verify(j => j.GenerateToken(It.IsAny<User>(), It.IsAny<int?>()), Times.Never);
    }

    [Fact]
    public async Task Filial_Inexistente_Lanca_BusinessException()
    {
        var filialRepo = new Mock<IFilialRepository>();
        filialRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Filial?)null);

        var handler = new TrocarFilialAtivaCommandHandler(filialRepo.Object, new Mock<IUserRepository>().Object, new Mock<IJwtTokenGenerator>().Object);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new TrocarFilialAtivaCommand(7, 5), CancellationToken.None));
    }

    [Fact]
    public async Task Dono_Consegue_Trocar_E_Recebe_Token_Com_A_Nova_Filial()
    {
        var filial = NovaFilial(id: 5, ownerId: 7, integrationType: "Externa");
        var filialRepo = new Mock<IFilialRepository>();
        filialRepo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(filial);

        var admin = new User { Id = 7, Name = "Dono", Email = "dono@teste.com", Role = "Admin", FilialId = 1 };
        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(admin);

        var jwt = new Mock<IJwtTokenGenerator>();
        jwt.Setup(j => j.GenerateToken(admin, 5)).Returns(("token-fake", DateTime.UtcNow.AddHours(8)));

        var handler = new TrocarFilialAtivaCommandHandler(filialRepo.Object, userRepo.Object, jwt.Object);
        var result = await handler.Handle(new TrocarFilialAtivaCommand(7, 5), CancellationToken.None);

        Assert.Equal("token-fake", result.Token);
        Assert.Equal(5, result.User.FilialId);
        Assert.Equal("Externa", result.User.FilialIntegrationType);
        jwt.Verify(j => j.GenerateToken(admin, 5), Times.Once);
    }
}
