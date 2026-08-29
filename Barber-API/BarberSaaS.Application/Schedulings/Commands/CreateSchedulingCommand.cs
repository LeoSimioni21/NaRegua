using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;

namespace BarberSaaS.Application.Schedulings.Commands;

public record CreateSchedulingCommand(SchedulingRequest Request) : IRequest<SchedulingResponse>;
