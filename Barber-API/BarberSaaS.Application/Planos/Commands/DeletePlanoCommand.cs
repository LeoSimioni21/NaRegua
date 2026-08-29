using MediatR;

namespace BarberSaaS.Application.Planos.Commands;

public record DeletePlanoCommand(int Id) : IRequest;
