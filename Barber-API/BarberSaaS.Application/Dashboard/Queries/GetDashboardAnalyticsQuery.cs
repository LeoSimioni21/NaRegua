using System;
using MediatR;
using BarberSaaS.Application.Dashboard.DTOs;

namespace BarberSaaS.Application.Dashboard.Queries;

public record GetDashboardAnalyticsQuery(DateTime From, DateTime To, int? BarberId = null, int? FilialId = null) : IRequest<DashboardAnalyticsResponse>;
