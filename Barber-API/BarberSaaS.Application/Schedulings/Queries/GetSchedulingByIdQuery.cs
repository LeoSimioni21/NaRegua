using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;

namespace BarberSaaS.Application.Schedulings.Queries;

public record GetSchedulingByIdQuery(int Id) : IRequest<SchedulingResponse>;
