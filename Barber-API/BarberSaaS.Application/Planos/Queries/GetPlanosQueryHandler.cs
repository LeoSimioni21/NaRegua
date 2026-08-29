using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Planos.DTOs;
using BarberSaaS.Application.Interfaces.Plano;

namespace BarberSaaS.Application.Planos.Queries;

public class GetPlanosQueryHandler : IRequestHandler<GetPlanosQuery, List<PlanoResponse>>
{
    private readonly IPlanoRepository _planoRepository;

    public GetPlanosQueryHandler(IPlanoRepository planoRepository)
    {
        _planoRepository = planoRepository;
    }

    public async Task<List<PlanoResponse>> Handle(GetPlanosQuery query, CancellationToken cancellationToken)
    {
        var planos = await _planoRepository.GetAllAsync();

        return planos
            .Select(p => new PlanoResponse(p.Id, p.Name, p.Description, p.Price, p.BillingCycle, p.ServicesIncludedPerCycle, p.IsActive))
            .ToList();
    }
}
