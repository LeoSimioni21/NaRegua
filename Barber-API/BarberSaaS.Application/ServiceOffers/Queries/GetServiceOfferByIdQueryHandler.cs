using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.ServiceOffers.DTOs;
using BarberSaaS.Application.Interfaces.ServiceOffer;

namespace BarberSaaS.Application.ServiceOffers.Queries;

public class GetServiceOfferByIdQueryHandler : IRequestHandler<GetServiceOfferByIdQuery, ServiceOfferResponse>
{
    private readonly IServiceOfferRepository _serviceOfferRepository;

    public GetServiceOfferByIdQueryHandler(IServiceOfferRepository serviceOfferRepository)
    {
        _serviceOfferRepository = serviceOfferRepository;
    }

    public async Task<ServiceOfferResponse> Handle(GetServiceOfferByIdQuery query, CancellationToken cancellationToken)
    {
        var service = await _serviceOfferRepository.GetByIdAsync(query.Id);

        if (service == null)
        {
            throw new BusinessException("Serviço não encontrado na base de dados");
        }

        return new ServiceOfferResponse(service.Id, service.Name, service.Description, service.Price, service.DurationInMinutes, service.IsActive, service.FilialId);
    }
}
