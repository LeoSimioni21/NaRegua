using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Disponibilidade;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.WorkSchedules.DTOs;

namespace BarberSaaS.Application.WorkSchedules.Queries;

public class GetWorkScheduleQueryHandler : IRequestHandler<GetWorkScheduleQuery, WorkScheduleResponse>
{
    private readonly IWorkScheduleRepository _workScheduleRepository;
    private readonly IUserRepository _userRepository;

    public GetWorkScheduleQueryHandler(IWorkScheduleRepository workScheduleRepository, IUserRepository userRepository)
    {
        _workScheduleRepository = workScheduleRepository;
        _userRepository = userRepository;
    }

    public async Task<WorkScheduleResponse> Handle(GetWorkScheduleQuery query, CancellationToken cancellationToken)
    {
        var barber = await _userRepository.GetByIdAsync(query.BarberId);

        // Mesma mensagem tanto pra "não existe" quanto pra "existe mas é de outra filial" —
        // não revela pra um Admin que um profissional de outra barbearia existe.
        if (barber == null || barber.Role != "Barber" || barber.FilialId != query.FilialId)
        {
            throw new BusinessException("Profissional não encontrado nesta filial.");
        }

        var horarios = await _workScheduleRepository.ListHorariosAsync(barber.Id);
        var folgas = await _workScheduleRepository.ListFolgasAsync(barber.Id);

        return new WorkScheduleResponse(
            barber.Id,
            barber.Name,
            horarios.Select(h => new HorarioSemanalItem(h.DiaDaSemana, h.HoraInicio, h.HoraFim)).ToList(),
            folgas.Select(f => new FolgaResponse(f.Id, f.Data, f.Motivo)).ToList()
        );
    }
}
