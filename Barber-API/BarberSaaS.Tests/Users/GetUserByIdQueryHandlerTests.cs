using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Users.DTOs.User;
using BarberSaaS.Application.Users.Queries.User;
using BarberSaaS.Domain.User;
using Xunit;

namespace BarberSaaS.Tests.Users;

// Cobre a correção de isolamento multi-tenant: um Admin não pode ler dados de um
// Admin/Barber de outra filial, mas continua podendo ler os próprios dados e os de
// qualquer Client (que não pertence a filial nenhuma).
public class GetUserByIdQueryHandlerTests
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
    public async Task Admin_De_Outra_Filial_Nao_Consegue_Ler_Barber_De_Outra_Filial()
    {
        var alvo = NovoUsuario(id: 10, role: "Barber", filialId: 1);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(alvo);

        var handler = new GetUserByIdQueryHandler(repo.Object);
        var query = new GetUserByIdQuery(new GetUserByIdRequest(10), CallerUserId: 99, CallerFilialId: 2);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Admin_Da_Mesma_Filial_Consegue_Ler_Barber_Da_Propria_Filial()
    {
        var alvo = NovoUsuario(id: 10, role: "Barber", filialId: 1);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(alvo);

        var handler = new GetUserByIdQueryHandler(repo.Object);
        var query = new GetUserByIdQuery(new GetUserByIdRequest(10), CallerUserId: 99, CallerFilialId: 1);

        var result = await handler.Handle(query, CancellationToken.None);

        Assert.Equal(10, result.Id);
    }

    [Fact]
    public async Task Qualquer_Admin_Consegue_Ler_Um_Client_Sem_Filial()
    {
        var alvo = NovoUsuario(id: 20, role: "Client", filialId: null);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(20)).ReturnsAsync(alvo);

        var handler = new GetUserByIdQueryHandler(repo.Object);
        var query = new GetUserByIdQuery(new GetUserByIdRequest(20), CallerUserId: 99, CallerFilialId: 1);

        var result = await handler.Handle(query, CancellationToken.None);

        Assert.Equal(20, result.Id);
    }

    [Fact]
    public async Task Usuario_Consegue_Ler_O_Proprio_Registro_Mesmo_Sem_Bater_A_Filial()
    {
        // Caso defensivo: a filial do caller pode nem estar presente (ex: claim ausente),
        // mas se o alvo é o próprio usuário autenticado, o acesso nunca deve ser bloqueado.
        var alvo = NovoUsuario(id: 10, role: "Barber", filialId: 1);
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(alvo);

        var handler = new GetUserByIdQueryHandler(repo.Object);
        var query = new GetUserByIdQuery(new GetUserByIdRequest(10), CallerUserId: 10, CallerFilialId: null);

        var result = await handler.Handle(query, CancellationToken.None);

        Assert.Equal(10, result.Id);
    }

    [Fact]
    public async Task Usuario_Inexistente_Lanca_BusinessException()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((User?)null);

        var handler = new GetUserByIdQueryHandler(repo.Object);
        var query = new GetUserByIdQuery(new GetUserByIdRequest(999), CallerUserId: 1, CallerFilialId: 1);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(query, CancellationToken.None));
    }
}
