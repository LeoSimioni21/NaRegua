using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Produto;

namespace BarberSaaS.Application.Produtos.Commands;

public class DeleteProdutoCommandHandler : IRequestHandler<DeleteProdutoCommand>
{
    private readonly IProdutoRepository _produtoRepository;

    public DeleteProdutoCommandHandler(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task Handle(DeleteProdutoCommand command, CancellationToken cancellationToken)
    {
        var produto = await _produtoRepository.GetByIdAsync(command.Id);

        if (produto == null || produto.FilialId != command.FilialId)
        {
            throw new BusinessException("Produto não encontrado na base de dados");
        }

        _produtoRepository.DeleteByIdAsync(command.Id);
        await _produtoRepository.SaveChangesAsync();
    }
}
