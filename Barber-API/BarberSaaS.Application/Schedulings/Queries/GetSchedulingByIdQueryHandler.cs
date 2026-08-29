using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;
using BarberSaaS.Application.Interfaces.Scheduling;

namespace BarberSaaS.Application.Schedulings.Queries;

public class GetSchedulingByIdQueryHandler : IRequestHandler<GetSchedulingByIdQuery, SchedulingResponse>
{
    private readonly ISchedulingRepository _schedulingRepository;

    public GetSchedulingByIdQueryHandler(ISchedulingRepository schedulingRepository)
    {
        _schedulingRepository = schedulingRepository;
    }

    public async Task<SchedulingResponse> Handle(GetSchedulingByIdQuery query, CancellationToken cancellationToken)
    {
        var scheduling = await _schedulingRepository.GetByIdAsync(query.Id);

        if (scheduling == null)
        {
            throw new BusinessException("Agendamento não encontrado na base de dados");
        }

        return SchedulingMapper.ToResponse(scheduling);
    }
}
