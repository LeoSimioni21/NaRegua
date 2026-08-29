using System.Collections.Generic;
using MediatR;
using BarberSaaS.Application.Dashboard.DTOs;

namespace BarberSaaS.Application.Dashboard.Queries;

public record GetMonthlyRevenueQuery(int? FilialId) : IRequest<List<MonthlyRevenuePoint>>;
