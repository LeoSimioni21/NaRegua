using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.Interfaces.Produto;
using BarberSaaS.Application.Produtos.Commands;
using BarberSaaS.Application.Produtos.DTOs;
using BarberSaaS.Domain.Produtos;
using Xunit;

namespace BarberSaaS.Tests.Produtos;

public class ProdutoCommandHandlerTests
{
    private static ProdutoRequest NovoRequest(string name = "Pomada", decimal price = 30m) =>
        new(name, "Descrição", price, null, true);

    [Fact]
    public async Task Create_Rejeita_Preco_Zero_Ou_Negativo()
    {
        var repo = new Mock<IProdutoRepository>();
        var handler = new CreateProdutoCommandHandler(repo.Object);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new CreateProdutoCommand(1, NovoRequest(price: 0m)), CancellationToken.None));
        repo.Verify(r => r.AddAsync(It.IsAny<Produto>()), Times.Never);
    }

    [Fact]
    public async Task Create_Persiste_Produto_Na_Filial_Do_Chamador()
    {
        var repo = new Mock<IProdutoRepository>();
        Produto? adicionado = null;
        repo.Setup(r => r.AddAsync(It.IsAny<Produto>())).Callback<Produto>(p => adicionado = p).Returns(Task.CompletedTask);

        var handler = new CreateProdutoCommandHandler(repo.Object);
        var result = await handler.Handle(new CreateProdutoCommand(7, NovoRequest()), CancellationToken.None);

        Assert.Equal(7, result.FilialId);
        Assert.NotNull(adicionado);
        Assert.Equal(7, adicionado!.FilialId);
        repo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Update_De_Produto_De_Outra_Filial_Lanca_BusinessException()
    {
        var produto = new Produto { Id = 1, Name = "X", Price = 10m, FilialId = 1 };
        var repo = new Mock<IProdutoRepository>();
        repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(produto);

        var handler = new UpdateProdutoCommandHandler(repo.Object);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new UpdateProdutoCommand(1, FilialId: 2, NovoRequest()), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_De_Produto_De_Outra_Filial_Lanca_BusinessException()
    {
        var produto = new Produto { Id = 1, Name = "X", Price = 10m, FilialId = 1 };
        var repo = new Mock<IProdutoRepository>();
        repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(produto);

        var handler = new DeleteProdutoCommandHandler(repo.Object);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new DeleteProdutoCommand(1, FilialId: 2), CancellationToken.None));
        repo.Verify(r => r.DeleteByIdAsync(It.IsAny<int>()), Times.Never);
    }
}
