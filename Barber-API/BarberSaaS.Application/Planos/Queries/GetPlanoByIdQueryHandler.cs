using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Planos.DTOs;
using BarberSaaS.Application.Interfaces.Plano;

namespace BarberSaaS.Application.Planos.Queries;

public class GetPlanoByIdQueryHandler : IRequestHandler<GetPlanoByIdQuery, PlanoResponse>
{
    private readonly IPlanoRepository _planoRepository;

    public GetPlanoByIdQueryHandler(IPlanoRepository planoRepository)
    {
        _planoRepository = planoRepository;
    }

    public async Task<PlanoResponse> Handle(GetPlanoByIdQuery query, CancellationToken cancellationToken)
    {
        var plano = await _planoRepository.GetByIdAsync(query.Id);
        if (plano == null)
        {
            throw new BusinessException("Plano não encontrado na base de dados");
        }

        return new PlanoResponse(plano.Id, plano.Name, plano.Description, plano.Price, plano.BillingCycle, plano.ServicesIncludedPerCycle, plano.IsActive);
    }
}
