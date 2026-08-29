using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Produtos.DTOs;
using BarberSaaS.Application.Interfaces.Produto;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.Produtos.Commands;

public class CreateProdutoCommandHandler : IRequestHandler<CreateProdutoCommand, ProdutoResponse>
{
    private readonly IProdutoRepository _produtoRepository;

    public CreateProdutoCommandHandler(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ProdutoResponse> Handle(CreateProdutoCommand command, CancellationToken cancellationToken)
    {
        CampoValidator.ValidarObrigatorio(command.Request.Name, "Nome do produto");
        CampoValidator.ValidarPositivo(command.Request.Price, "Preço");

        var produto = new BarberSaaS.Domain.Produtos.Produto
        {
            Name = command.Request.Name,
            Description = command.Request.Description,
            Price = command.Request.Price,
            ImageUrl = command.Request.ImageUrl,
            IsActive = command.Request.IsActive,
            FilialId = command.FilialId,
        };

        await _produtoRepository.AddAsync(produto);
        await _produtoRepository.SaveChangesAsync();

        return new ProdutoResponse(produto.Id, produto.Name, produto.Description, produto.Price, produto.ImageUrl, produto.IsActive, produto.FilialId!.Value);
    }
}
