using MediatR;
using BarberSaaS.Application.Planos.DTOs;

namespace BarberSaaS.Application.Planos.Queries;

public record GetPlanoByIdQuery(int Id) : IRequest<PlanoResponse>;
