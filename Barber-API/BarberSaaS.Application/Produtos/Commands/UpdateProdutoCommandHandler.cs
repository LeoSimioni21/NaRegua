using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Produtos.DTOs;
using BarberSaaS.Application.Interfaces.Produto;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.Produtos.Commands;

public class UpdateProdutoCommandHandler : IRequestHandler<UpdateProdutoCommand, ProdutoResponse>
{
    private readonly IProdutoRepository _produtoRepository;

    public UpdateProdutoCommandHandler(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ProdutoResponse> Handle(UpdateProdutoCommand command, CancellationToken cancellationToken)
    {
        var produto = await _produtoRepository.GetByIdAsync(command.Id);

        // Não revela se o produto existe em outra filial — mesma mensagem de "não encontrado".
        if (produto == null || produto.FilialId != command.FilialId)
        {
            throw new BusinessException("Produto não encontrado na base de dados");
        }

        CampoValidator.ValidarObrigatorio(command.Request.Name, "Nome do produto");
        CampoValidator.ValidarPositivo(command.Request.Price, "Preço");

        produto.Name = command.Request.Name;
        produto.Description = command.Request.Description;
        produto.Price = command.Request.Price;
        produto.ImageUrl = command.Request.ImageUrl;
        produto.IsActive = command.Request.IsActive;

        await _produtoRepository.SaveChangesAsync();

        return new ProdutoResponse(produto.Id, produto.Name, produto.Description, produto.Price, produto.ImageUrl, produto.IsActive, produto.FilialId!.Value);
    }
}
