using MediatR;

namespace BarberSaaS.Application.Schedulings.Commands;

public record DeleteSchedulingCommand(int Id) : IRequest;
