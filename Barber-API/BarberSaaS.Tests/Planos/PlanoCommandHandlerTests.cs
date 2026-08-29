using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.Interfaces.Plano;
using BarberSaaS.Application.Planos.Commands;
using BarberSaaS.Application.Planos.DTOs;
using BarberSaaS.Domain.Planos;
using Xunit;

namespace BarberSaaS.Tests.Planos;

public class PlanoCommandHandlerTests
{
    private static PlanoRequest NovoRequest(string billingCycle = "Monthly", decimal price = 99m) =>
        new("Plano Teste", "Descrição", price, billingCycle, 4, true);

    [Fact]
    public async Task Create_Rejeita_BillingCycle_Fora_Do_Vocabulario_Conhecido()
    {
        var repo = new Mock<IPlanoRepository>();
        var handler = new CreatePlanoCommandHandler(repo.Object);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new CreatePlanoCommand(NovoRequest(billingCycle: "Weekly")), CancellationToken.None));
    }

    [Fact]
    public async Task Create_Persiste_Com_Sucesso()
    {
        var repo = new Mock<IPlanoRepository>();
        var handler = new CreatePlanoCommandHandler(repo.Object);

        var result = await handler.Handle(new CreatePlanoCommand(NovoRequest()), CancellationToken.None);

        Assert.Equal("Plano Teste", result.Name);
        repo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Update_Plano_Inexistente_Lanca_BusinessException()
    {
        var repo = new Mock<IPlanoRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Plano?)null);
        var handler = new UpdatePlanoCommandHandler(repo.Object);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new UpdatePlanoCommand(1, NovoRequest()), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_Plano_Inexistente_Lanca_BusinessException()
    {
        var repo = new Mock<IPlanoRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Plano?)null);
        var handler = new DeletePlanoCommandHandler(repo.Object);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(new DeletePlanoCommand(1), CancellationToken.None));
    }
}
