using System.Collections.Generic;
using MediatR;
using BarberSaaS.Application.AssinaturasFiliais.DTOs;

namespace BarberSaaS.Application.AssinaturasFiliais.Queries;

public record GetPlanosSaasQuery : IRequest<List<PlanoSaasResponse>>;
