using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Disponibilidade;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.WorkSchedules.DTOs;
using BarberSaaS.Domain.Disponibilidade;

namespace BarberSaaS.Application.WorkSchedules.Commands;

public class AddFolgaCommandHandler : IRequestHandler<AddFolgaCommand, FolgaResponse>
{
    private readonly IWorkScheduleRepository _workScheduleRepository;
    private readonly IUserRepository _userRepository;

    public AddFolgaCommandHandler(IWorkScheduleRepository workScheduleRepository, IUserRepository userRepository)
    {
        _workScheduleRepository = workScheduleRepository;
        _userRepository = userRepository;
    }

    public async Task<FolgaResponse> Handle(AddFolgaCommand command, CancellationToken cancellationToken)
    {
        var barber = await _userRepository.GetByIdAsync(command.BarberId);
        if (barber == null || barber.Role != "Barber" || barber.FilialId != command.FilialId)
        {
            throw new BusinessException("Profissional não encontrado nesta filial.");
        }

        if (command.Request.Data.Date < DateTime.Today)
        {
            throw new BusinessException("Não é possível lançar folga para uma data que já passou.");
        }

        var folga = new Folga
        {
            BarberId = barber.Id,
            Data = command.Request.Data.Date,
            Motivo = command.Request.Motivo,
        };

        await _workScheduleRepository.AddFolgaAsync(folga);
        await _workScheduleRepository.SaveChangesAsync();

        return new FolgaResponse(folga.Id, folga.Data, folga.Motivo);
    }
}
