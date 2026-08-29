using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;

namespace BarberSaaS.Application.Schedulings.Commands;

public record UpdateSchedulingStatusCommand(int Id, string Status) : IRequest<SchedulingResponse>;
