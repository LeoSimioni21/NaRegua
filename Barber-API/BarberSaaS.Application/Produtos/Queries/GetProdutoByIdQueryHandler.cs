using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Produtos.DTOs;
using BarberSaaS.Application.Interfaces.Produto;

namespace BarberSaaS.Application.Produtos.Queries;

public class GetProdutoByIdQueryHandler : IRequestHandler<GetProdutoByIdQuery, ProdutoResponse>
{
    private readonly IProdutoRepository _produtoRepository;

    public GetProdutoByIdQueryHandler(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ProdutoResponse> Handle(GetProdutoByIdQuery query, CancellationToken cancellationToken)
    {
        var produto = await _produtoRepository.GetByIdAsync(query.Id);

        if (produto == null)
        {
            throw new BusinessException("Produto não encontrado na base de dados");
        }

        return new ProdutoResponse(produto.Id, produto.Name, produto.Description, produto.Price, produto.ImageUrl, produto.IsActive, produto.FilialId!.Value);
    }
}
