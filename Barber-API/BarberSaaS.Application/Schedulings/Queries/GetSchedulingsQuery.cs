using System;
using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;

namespace BarberSaaS.Application.Schedulings.Queries;

public record GetSchedulingsQuery(
    DateTime? DateFrom,
    DateTime? DateTo,
    int? BarberId,
    string? Status,
    int? ClientId = null,
    int? FilialId = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<SchedulingsPageResponse>;
