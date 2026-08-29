using MediatR;
using BarberSaaS.Application.Dashboard.DTOs;

namespace BarberSaaS.Application.Dashboard.Queries;

public record GetDashboardSummaryQuery(int? BarberId = null, int? FilialId = null) : IRequest<DashboardSummaryResponse>;
