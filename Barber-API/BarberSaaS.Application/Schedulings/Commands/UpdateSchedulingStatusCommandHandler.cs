using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;
using BarberSaaS.Application.Interfaces.Scheduling;

namespace BarberSaaS.Application.Schedulings.Commands;

public class UpdateSchedulingStatusCommandHandler : IRequestHandler<UpdateSchedulingStatusCommand, SchedulingResponse>
{
    private static readonly string[] StatusValidos = ["Pending", "Confirmed", "Completed", "Cancelled"];

    private readonly ISchedulingRepository _schedulingRepository;

    public UpdateSchedulingStatusCommandHandler(ISchedulingRepository schedulingRepository)
    {
        _schedulingRepository = schedulingRepository;
    }

    public async Task<SchedulingResponse> Handle(UpdateSchedulingStatusCommand command, CancellationToken cancellationToken)
    {
        if (!StatusValidos.Contains(command.Status))
        {
            throw new BusinessException("Status inválido.");
        }

        var scheduling = await _schedulingRepository.GetByIdAsync(command.Id);
        if (scheduling == null)
        {
            throw new BusinessException("Agendamento não encontrado na base de dados");
        }

        scheduling.Status = command.Status;
        await _schedulingRepository.SaveChangesAsync();

        return SchedulingMapper.ToResponse(scheduling);
    }
}
