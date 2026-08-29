using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.AssinaturasFiliais.DTOs;
using BarberSaaS.Application.Interfaces.Assinatura;

namespace BarberSaaS.Application.AssinaturasFiliais.Queries;

public class GetPlanosSaasQueryHandler : IRequestHandler<GetPlanosSaasQuery, List<PlanoSaasResponse>>
{
    private readonly IAssinaturaFilialRepository _repository;

    public GetPlanosSaasQueryHandler(IAssinaturaFilialRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PlanoSaasResponse>> Handle(GetPlanosSaasQuery query, CancellationToken cancellationToken)
    {
        var planos = await _repository.GetPlanosAtivosAsync();
        return planos
            .Select(p => new PlanoSaasResponse(p.Id, p.Nome, p.Descricao, p.Price, p.BillingCycle, p.IntegrationType))
            .ToList();
    }
}
