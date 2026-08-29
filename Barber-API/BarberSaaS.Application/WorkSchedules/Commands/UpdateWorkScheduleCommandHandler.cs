using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Disponibilidade;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.WorkSchedules.DTOs;
using BarberSaaS.Domain.Disponibilidade;

namespace BarberSaaS.Application.WorkSchedules.Commands;

public class UpdateWorkScheduleCommandHandler : IRequestHandler<UpdateWorkScheduleCommand, WorkScheduleResponse>
{
    private readonly IWorkScheduleRepository _workScheduleRepository;
    private readonly IUserRepository _userRepository;

    public UpdateWorkScheduleCommandHandler(IWorkScheduleRepository workScheduleRepository, IUserRepository userRepository)
    {
        _workScheduleRepository = workScheduleRepository;
        _userRepository = userRepository;
    }

    public async Task<WorkScheduleResponse> Handle(UpdateWorkScheduleCommand command, CancellationToken cancellationToken)
    {
        var barber = await _userRepository.GetByIdAsync(command.BarberId);
        if (barber == null || barber.Role != "Barber" || barber.FilialId != command.FilialId)
        {
            throw new BusinessException("Profissional não encontrado nesta filial.");
        }

        var horarios = command.Request.Horarios;

        // Um item por dia — sem isso o ReplaceHorariosAsync gravaria duas linhas pro mesmo
        // dia e GetHorarioAsync (usado no agendamento) pegaria uma delas arbitrariamente.
        if (horarios.Select(h => h.DiaDaSemana).Distinct().Count() != horarios.Count)
        {
            throw new BusinessException("Cada dia da semana só pode ter um horário de expediente.");
        }

        foreach (var item in horarios)
        {
            if (item.HoraInicio >= item.HoraFim)
            {
                throw new BusinessException($"Horário inválido em {item.DiaDaSemana}: início precisa ser antes do fim.");
            }
        }

        var novosHorarios = horarios
            .Select(h => new HorarioTrabalho
            {
                BarberId = barber.Id,
                DiaDaSemana = h.DiaDaSemana,
                HoraInicio = h.HoraInicio,
                HoraFim = h.HoraFim,
            })
            .ToList();

        await _workScheduleRepository.ReplaceHorariosAsync(barber.Id, novosHorarios);
        await _workScheduleRepository.SaveChangesAsync();

        var folgas = await _workScheduleRepository.ListFolgasAsync(barber.Id);

        return new WorkScheduleResponse(
            barber.Id,
            barber.Name,
            novosHorarios.Select(h => new HorarioSemanalItem(h.DiaDaSemana, h.HoraInicio, h.HoraFim)).ToList(),
            folgas.Select(f => new FolgaResponse(f.Id, f.Data, f.Motivo)).ToList()
        );
    }
}
