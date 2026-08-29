using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Assinaturas.DTOs;
using BarberSaaS.Application.Interfaces.Assinatura;

namespace BarberSaaS.Application.Assinaturas.Queries;

public class GetMinhaAssinaturaQueryHandler : IRequestHandler<GetMinhaAssinaturaQuery, MinhaAssinaturaResponse?>
{
    private readonly IAssinaturaRepository _assinaturaRepository;

    public GetMinhaAssinaturaQueryHandler(IAssinaturaRepository assinaturaRepository)
    {
        _assinaturaRepository = assinaturaRepository;
    }

    public async Task<MinhaAssinaturaResponse?> Handle(GetMinhaAssinaturaQuery query, CancellationToken cancellationToken)
    {
        var assinatura = await _assinaturaRepository.GetAtivaByClientIdAsync(query.ClientId);
        if (assinatura == null)
        {
            return null;
        }

        var (inicio, fim) = CicloAssinatura.CalcularLimites(assinatura);
        var usados = await _assinaturaRepository.CountSchedulingsNoCicloAsync(assinatura.Id, inicio, fim);

        var incluidos = assinatura.Plano.ServicesIncludedPerCycle;
        var restantes = incluidos.HasValue ? Math.Max(0, incluidos.Value - usados) : (int?)null;

        return new MinhaAssinaturaResponse(assinatura.Id, assinatura.Plano.Name, incluidos, usados, restantes);
    }
}
