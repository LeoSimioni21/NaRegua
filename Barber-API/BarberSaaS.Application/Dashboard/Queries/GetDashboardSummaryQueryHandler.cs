using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Dashboard.DTOs;
using BarberSaaS.Application.Interfaces.Dashboard;
using BarberSaaS.Application.Interfaces.Scheduling;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Schedulings;

namespace BarberSaaS.Application.Dashboard.Queries;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryResponse>
{
    private const int QuantidadeProximos = 5;

    private readonly IDashboardRepository _dashboardRepository;
    private readonly ISchedulingRepository _schedulingRepository;
    private readonly IUserRepository _userRepository;

    public GetDashboardSummaryQueryHandler(
        IDashboardRepository dashboardRepository,
        ISchedulingRepository schedulingRepository,
        IUserRepository userRepository)
    {
        _dashboardRepository = dashboardRepository;
        _schedulingRepository = schedulingRepository;
        _userRepository = userRepository;
    }

    public async Task<DashboardSummaryResponse> Handle(GetDashboardSummaryQuery query, CancellationToken cancellationToken)
    {
        var appointmentsToday = await _dashboardRepository.CountAppointmentsTodayAsync(query.BarberId, query.FilialId);
        var revenueToday = await _dashboardRepository.SumRevenueTodayAsync(query.BarberId, query.FilialId);
        var revenueMonth = await _dashboardRepository.SumRevenueMonthAsync(query.BarberId, query.FilialId);
        var pendingRevenueToday = await _dashboardRepository.SumPendingRevenueTodayAsync(query.BarberId, query.FilialId);

        // Client não tem FilialId — "clientes da filial" é medido por quem já agendou nela.
        var totalClientes = await _dashboardRepository.CountDistinctClientsAsync(query.FilialId);
        var barbeiros = await _userRepository.GetAllAsync("Barber", query.FilialId);

        var proximos = await _schedulingRepository.GetUpcomingAsync(QuantidadeProximos, query.BarberId, query.FilialId);

        return new DashboardSummaryResponse(
            appointmentsToday,
            revenueToday,
            revenueMonth,
            pendingRevenueToday,
            totalClientes,
            barbeiros.Count,
            proximos.Select(SchedulingMapper.ToResponse).ToList()
        );
    }
}
