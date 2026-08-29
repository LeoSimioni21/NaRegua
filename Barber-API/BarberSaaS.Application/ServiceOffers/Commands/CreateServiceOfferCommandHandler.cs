using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.ServiceOffers.DTOs;
using BarberSaaS.Application.Interfaces.ServiceOffer;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.ServiceOffers.Commands;

public class CreateServiceOfferCommandHandler : IRequestHandler<CreateServiceOfferCommand, ServiceOfferResponse>
{
    private readonly IServiceOfferRepository _serviceOfferRepository;

    public CreateServiceOfferCommandHandler(IServiceOfferRepository serviceOfferRepository)
    {
        _serviceOfferRepository = serviceOfferRepository;
    }

    public async Task<ServiceOfferResponse> Handle(CreateServiceOfferCommand command, CancellationToken cancellationToken)
    {
        CampoValidator.ValidarObrigatorio(command.Request.Name, "Nome do serviço");
        CampoValidator.ValidarPositivo(command.Request.Price, "Preço");
        CampoValidator.ValidarPositivo(command.Request.DurationInMinutes, "Duração");

        var service = new BarberSaaS.Domain.Court.ServiceOffer
        {
            Name = command.Request.Name,
            Description = command.Request.Description,
            Price = command.Request.Price,
            DurationInMinutes = command.Request.DurationInMinutes,
            IsActive = command.Request.IsActive,
            FilialId = command.FilialId,
        };

        await _serviceOfferRepository.AddAsync(service);
        await _serviceOfferRepository.SaveChangesAsync();

        return new ServiceOfferResponse(service.Id, service.Name, service.Description, service.Price, service.DurationInMinutes, service.IsActive, service.FilialId);
    }
}
