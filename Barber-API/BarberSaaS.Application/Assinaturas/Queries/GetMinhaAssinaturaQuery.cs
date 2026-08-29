using MediatR;
using BarberSaaS.Application.Assinaturas.DTOs;

namespace BarberSaaS.Application.Assinaturas.Queries;

public record GetMinhaAssinaturaQuery(int ClientId) : IRequest<MinhaAssinaturaResponse?>;
