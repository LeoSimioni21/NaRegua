using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.AssinaturasFiliais.DTOs;
using BarberSaaS.Application.Interfaces.Assinatura;

namespace BarberSaaS.Application.AssinaturasFiliais.Queries;

public class GetMinhaAssinaturaSaasQueryHandler : IRequestHandler<GetMinhaAssinaturaSaasQuery, AssinaturaFilialResponse?>
{
    private readonly IAssinaturaFilialRepository _repository;

    public GetMinhaAssinaturaSaasQueryHandler(IAssinaturaFilialRepository repository)
    {
        _repository = repository;
    }

    public async Task<AssinaturaFilialResponse?> Handle(GetMinhaAssinaturaSaasQuery query, CancellationToken cancellationToken)
    {
        var assinatura = await _repository.GetByFilialIdAsync(query.FilialId);
        if (assinatura == null)
        {
            return null;
        }

        var plano = new PlanoSaasResponse(
            assinatura.PlanoSaas.Id,
            assinatura.PlanoSaas.Nome,
            assinatura.PlanoSaas.Descricao,
            assinatura.PlanoSaas.Price,
            assinatura.PlanoSaas.BillingCycle,
            assinatura.PlanoSaas.IntegrationType);

        return new AssinaturaFilialResponse(
            assinatura.Id,
            assinatura.Status,
            plano,
            assinatura.StartDate,
            assinatura.NextBillingDate,
            assinatura.CancelledAt);
    }
}
