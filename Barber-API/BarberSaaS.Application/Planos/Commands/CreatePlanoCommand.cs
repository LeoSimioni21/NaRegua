using MediatR;
using BarberSaaS.Application.Planos.DTOs;

namespace BarberSaaS.Application.Planos.Commands;

public record CreatePlanoCommand(PlanoRequest Request) : IRequest<PlanoResponse>;
