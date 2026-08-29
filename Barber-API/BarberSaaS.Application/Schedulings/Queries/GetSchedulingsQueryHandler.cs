using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;
using BarberSaaS.Application.Interfaces.Scheduling;

namespace BarberSaaS.Application.Schedulings.Queries;

public class GetSchedulingsQueryHandler : IRequestHandler<GetSchedulingsQuery, SchedulingsPageResponse>
{
    private const int MaxPageSize = 100;

    private readonly ISchedulingRepository _schedulingRepository;

    public GetSchedulingsQueryHandler(ISchedulingRepository schedulingRepository)
    {
        _schedulingRepository = schedulingRepository;
    }

    public async Task<SchedulingsPageResponse> Handle(GetSchedulingsQuery query, CancellationToken cancellationToken)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > MaxPageSize ? 10 : query.PageSize;

        var (items, totalCount) = await _schedulingRepository.GetAllPagedAsync(
            query.DateFrom, query.DateTo, query.BarberId, query.Status, query.ClientId, query.FilialId, page, pageSize);

        var (totalAgendado, totalRecebido) = await _schedulingRepository.GetTotaisAsync(
            query.DateFrom, query.DateTo, query.BarberId, query.Status, query.ClientId, query.FilialId);

        return new SchedulingsPageResponse(
            items.Select(SchedulingMapper.ToResponse).ToList(),
            totalCount,
            page,
            pageSize,
            totalAgendado,
            totalRecebido
        );
    }
}
