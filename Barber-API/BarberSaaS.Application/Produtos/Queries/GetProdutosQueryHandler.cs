using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Produtos.DTOs;
using BarberSaaS.Application.Interfaces.Produto;

namespace BarberSaaS.Application.Produtos.Queries;

public class GetProdutosQueryHandler : IRequestHandler<GetProdutosQuery, List<ProdutoResponse>>
{
    private readonly IProdutoRepository _produtoRepository;

    public GetProdutosQueryHandler(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<List<ProdutoResponse>> Handle(GetProdutosQuery query, CancellationToken cancellationToken)
    {
        var produtos = await _produtoRepository.GetAllAsync(query.FilialId);

        return produtos
            .Select(p => new ProdutoResponse(p.Id, p.Name, p.Description, p.Price, p.ImageUrl, p.IsActive, p.FilialId!.Value))
            .ToList();
    }
}
