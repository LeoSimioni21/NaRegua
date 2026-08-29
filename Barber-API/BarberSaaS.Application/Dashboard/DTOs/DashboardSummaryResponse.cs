using System.Collections.Generic;
using BarberSaaS.Application.Schedulings.DTOs;

namespace BarberSaaS.Application.Dashboard.DTOs;

public record DashboardSummaryResponse
(
    int AppointmentsToday,
    decimal RevenueToday,
    decimal RevenueMonth,
    decimal PendingRevenueToday,
    int TotalClients,
    int TotalBarbers,
    List<SchedulingResponse> Upcoming
);
