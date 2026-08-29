using System.Collections.Generic;
using MediatR;
using BarberSaaS.Application.Planos.DTOs;

namespace BarberSaaS.Application.Planos.Queries;

public record GetPlanosQuery : IRequest<List<PlanoResponse>>;
