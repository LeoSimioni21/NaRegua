using MediatR;
using BarberSaaS.Application.Planos.DTOs;

namespace BarberSaaS.Application.Planos.Commands;

public record UpdatePlanoCommand(int Id, PlanoRequest Request) : IRequest<PlanoResponse>;
