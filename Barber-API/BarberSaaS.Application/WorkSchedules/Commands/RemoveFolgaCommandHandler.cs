using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Disponibilidade;
using BarberSaaS.Application.Interfaces.User;

namespace BarberSaaS.Application.WorkSchedules.Commands;

public class RemoveFolgaCommandHandler : IRequestHandler<RemoveFolgaCommand>
{
    private readonly IWorkScheduleRepository _workScheduleRepository;
    private readonly IUserRepository _userRepository;

    public RemoveFolgaCommandHandler(IWorkScheduleRepository workScheduleRepository, IUserRepository userRepository)
    {
        _workScheduleRepository = workScheduleRepository;
        _userRepository = userRepository;
    }

    public async Task Handle(RemoveFolgaCommand command, CancellationToken cancellationToken)
    {
        var folga = await _workScheduleRepository.GetFolgaByIdAsync(command.FolgaId);
        if (folga == null)
        {
            throw new BusinessException("Folga não encontrada.");
        }

        // A folga não guarda FilialId direto — confirma o isolamento pelo dono (barbeiro).
        var barber = await _userRepository.GetByIdAsync(folga.BarberId);
        if (barber == null || barber.FilialId != command.FilialId)
        {
            throw new BusinessException("Folga não encontrada.");
        }

        _workScheduleRepository.RemoveFolga(folga);
        await _workScheduleRepository.SaveChangesAsync();
    }
}
