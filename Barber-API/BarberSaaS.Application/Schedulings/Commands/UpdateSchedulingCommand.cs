using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;

namespace BarberSaaS.Application.Schedulings.Commands;

public record UpdateSchedulingCommand(int Id, SchedulingRequest Request) : IRequest<SchedulingResponse>;
