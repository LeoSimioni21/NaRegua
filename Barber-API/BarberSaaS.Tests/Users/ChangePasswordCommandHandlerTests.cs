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

public class ChangePasswordCommandHandlerTests
{
    private static User NovoUsuario(int id, string role, int? filialId, string? passwordHash) => new()
    {
        Id = id,
        Name = "Fulano",
        Email = "fulano@teste.com",
        Role = role,
        FilialId = filialId,
        PasswordHash = passwordHash,
    };

    [Fact]
    public async Task Admin_De_Outra_Filial_Nao_Consegue_Trocar_Senha_De_Barber_De_Outra_Filial()
    {
        var alvo = NovoUsuario(id: 3, role: "Barber", filialId: 1, passwordHash: BCrypt.Net.BCrypt.HashPassword("senha123"));
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(alvo);

        var handler = new ChangePasswordCommandHandler(repo.Object);
        var command = new ChangePasswordCommand(3, new ChangePasswordRequest("senha123", "novaSenha456"), CallerUserId: 99, CallerFilialId: 2);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Conta_Google_Sem_Senha_Lanca_BusinessException_Em_Vez_De_Estourar()
    {
        var alvo = NovoUsuario(id: 4, role: "Client", filialId: null, passwordHash: null);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(alvo);

        var handler = new ChangePasswordCommandHandler(repo.Object);
        var command = new ChangePasswordCommand(4, new ChangePasswordRequest("qualquer", "novaSenha456"), CallerUserId: 4, CallerFilialId: null);

        // Antes da correção, isso estourava um NullReferenceException/ArgumentNullException
        // de dentro do BCrypt.Verify em vez de um erro de negócio tratável.
        var ex = await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(command, CancellationToken.None));
        Assert.Contains("login social", ex.Message);
    }

    [Fact]
    public async Task Senha_Atual_Incorreta_Lanca_BusinessException()
    {
        var alvo = NovoUsuario(id: 4, role: "Client", filialId: null, passwordHash: BCrypt.Net.BCrypt.HashPassword("correta"));
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(alvo);

        var handler = new ChangePasswordCommandHandler(repo.Object);
        var command = new ChangePasswordCommand(4, new ChangePasswordRequest("errada", "novaSenha456"), CallerUserId: 4, CallerFilialId: null);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Senha_Correta_Troca_Com_Sucesso()
    {
        var alvo = NovoUsuario(id: 4, role: "Client", filialId: null, passwordHash: BCrypt.Net.BCrypt.HashPassword("correta"));
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(alvo);

        var handler = new ChangePasswordCommandHandler(repo.Object);
        var command = new ChangePasswordCommand(4, new ChangePasswordRequest("correta", "novaSenha456"), CallerUserId: 4, CallerFilialId: null);

        await handler.Handle(command, CancellationToken.None);

        Assert.True(BCrypt.Net.BCrypt.Verify("novaSenha456", alvo.PasswordHash));
        repo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
