using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Users.Commands.User;
using BarberSaaS.Application.Users.DTOs.User;
using BarberSaaS.Domain.User;
using Xunit;

namespace BarberSaaS.Tests.Users;

public class UpdateUserCommandHandlerTests
{
    private static User NovoUsuario(int id, string role, int? filialId) => new()
    {
        Id = id,
        Name = "Fulano",
        Email = "fulano@teste.com",
        Role = role,
        FilialId = filialId,
    };

    private static UpdateUserRequest NovoRequest() => new("Fulano Editado", "fulano@teste.com");

    [Fact]
    public async Task Admin_De_Outra_Filial_Nao_Consegue_Editar_Admin_De_Outra_Filial()
    {
        var alvo = NovoUsuario(id: 5, role: "Admin", filialId: 1);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(alvo);
        repo.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var handler = new UpdateUserCommandHandler(repo.Object);
        var command = new UpdateUserCommand(5, NovoRequest(), CallerUserId: 99, CallerFilialId: 2);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(command, CancellationToken.None));
        repo.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task Admin_Consegue_Editar_Barber_Da_Propria_Filial()
    {
        var alvo = NovoUsuario(id: 5, role: "Barber", filialId: 1);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(alvo);
        repo.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var handler = new UpdateUserCommandHandler(repo.Object);
        var command = new UpdateUserCommand(5, NovoRequest(), CallerUserId: 99, CallerFilialId: 1);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal("Fulano Editado", result.Name);
        repo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Usuario_Consegue_Editar_A_Propria_Conta()
    {
        var alvo = NovoUsuario(id: 5, role: "Client", filialId: null);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(alvo);
        repo.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var handler = new UpdateUserCommandHandler(repo.Object);
        var command = new UpdateUserCommand(5, NovoRequest(), CallerUserId: 5, CallerFilialId: null);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal("Fulano Editado", result.Name);
    }
}
