using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Plano;

namespace BarberSaaS.Application.Planos.Commands;

public class DeletePlanoCommandHandler : IRequestHandler<DeletePlanoCommand>
{
    private readonly IPlanoRepository _planoRepository;

    public DeletePlanoCommandHandler(IPlanoRepository planoRepository)
    {
        _planoRepository = planoRepository;
    }

    public async Task Handle(DeletePlanoCommand command, CancellationToken cancellationToken)
    {
        var plano = await _planoRepository.GetByIdAsync(command.Id);
        if (plano == null)
        {
            throw new BusinessException("Plano não encontrado na base de dados");
        }

        _planoRepository.DeleteByIdAsync(command.Id);
        await _planoRepository.SaveChangesAsync();
    }
}
