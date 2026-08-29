using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.ServiceOffers.DTOs;
using BarberSaaS.Application.Interfaces.ServiceOffer;

namespace BarberSaaS.Application.ServiceOffers.Queries;

public class GetServiceOffersQueryHandler : IRequestHandler<GetServiceOffersQuery, List<ServiceOfferResponse>>
{
    private readonly IServiceOfferRepository _serviceOfferRepository;

    public GetServiceOffersQueryHandler(IServiceOfferRepository serviceOfferRepository)
    {
        _serviceOfferRepository = serviceOfferRepository;
    }

    public async Task<List<ServiceOfferResponse>> Handle(GetServiceOffersQuery query, CancellationToken cancellationToken)
    {
        var services = await _serviceOfferRepository.GetAllAsync(query.FilialId);

        return services
            .Select(s => new ServiceOfferResponse(s.Id, s.Name, s.Description, s.Price, s.DurationInMinutes, s.IsActive, s.FilialId))
            .ToList();
    }
}
