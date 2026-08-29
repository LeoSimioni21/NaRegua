using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Scheduling;

namespace BarberSaaS.Application.Schedulings.Commands;

public class DeleteSchedulingCommandHandler : IRequestHandler<DeleteSchedulingCommand>
{
    private readonly ISchedulingRepository _schedulingRepository;

    public DeleteSchedulingCommandHandler(ISchedulingRepository schedulingRepository)
    {
        _schedulingRepository = schedulingRepository;
    }

    public async Task Handle(DeleteSchedulingCommand command, CancellationToken cancellationToken)
    {
        var scheduling = await _schedulingRepository.GetByIdAsync(command.Id);
        if (scheduling == null)
        {
            throw new BusinessException("Agendamento não encontrado na base de dados");
        }

        _schedulingRepository.DeleteByIdAsync(command.Id);
        await _schedulingRepository.SaveChangesAsync();
    }
}
