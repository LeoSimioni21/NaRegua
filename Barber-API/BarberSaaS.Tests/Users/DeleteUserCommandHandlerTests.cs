using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Users.Commands.User;
using BarberSaaS.Domain.User;
using Xunit;

namespace BarberSaaS.Tests.Users;

public class DeleteUserCommandHandlerTests
{
    private static User NovoUsuario(int id, string role, int? filialId) => new()
    {
        Id = id,
        Name = "Fulano",
        Email = "fulano@teste.com",
        Role = role,
        FilialId = filialId,
    };

    [Fact]
    public async Task Admin_Nao_Consegue_Apagar_Barber_De_Outra_Filial()
    {
        var alvo = NovoUsuario(id: 7, role: "Barber", filialId: 1);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(alvo);

        var handler = new DeleteUserCommandHandler(repo.Object);
        var command = new DeleteUserCommand(7, CallerFilialId: 2);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(command, CancellationToken.None));
        repo.Verify(r => r.DeleteByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Admin_Consegue_Apagar_Barber_Da_Propria_Filial()
    {
        var alvo = NovoUsuario(id: 7, role: "Barber", filialId: 1);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(alvo);

        var handler = new DeleteUserCommandHandler(repo.Object);
        var command = new DeleteUserCommand(7, CallerFilialId: 1);

        await handler.Handle(command, CancellationToken.None);

        repo.Verify(r => r.DeleteByIdAsync(7), Times.Once);
    }

    [Fact]
    public async Task Admin_Consegue_Apagar_Um_Client_Sem_Filial()
    {
        var alvo = NovoUsuario(id: 8, role: "Client", filialId: null);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(8)).ReturnsAsync(alvo);

        var handler = new DeleteUserCommandHandler(repo.Object);
        var command = new DeleteUserCommand(8, CallerFilialId: 1);

        await handler.Handle(command, CancellationToken.None);

        repo.Verify(r => r.DeleteByIdAsync(8), Times.Once);
    }
}
