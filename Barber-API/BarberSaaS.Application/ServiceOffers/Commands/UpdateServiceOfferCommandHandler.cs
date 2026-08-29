using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.ServiceOffers.DTOs;
using BarberSaaS.Application.Interfaces.ServiceOffer;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.ServiceOffers.Commands;

public class UpdateServiceOfferCommandHandler : IRequestHandler<UpdateServiceOfferCommand, ServiceOfferResponse>
{
    private readonly IServiceOfferRepository _serviceOfferRepository;

    public UpdateServiceOfferCommandHandler(IServiceOfferRepository serviceOfferRepository)
    {
        _serviceOfferRepository = serviceOfferRepository;
    }

    public async Task<ServiceOfferResponse> Handle(UpdateServiceOfferCommand command, CancellationToken cancellationToken)
    {
        var service = await _serviceOfferRepository.GetByIdAsync(command.Id);

        // Não revela se o serviço existe em outra filial — mesma mensagem de "não encontrado".
        if (service == null || service.FilialId != command.FilialId)
        {
            throw new BusinessException("Serviço não encontrado na base de dados");
        }

        CampoValidator.ValidarObrigatorio(command.Request.Name, "Nome do serviço");
        CampoValidator.ValidarPositivo(command.Request.Price, "Preço");
        CampoValidator.ValidarPositivo(command.Request.DurationInMinutes, "Duração");

        service.Name = command.Request.Name;
        service.Description = command.Request.Description;
        service.Price = command.Request.Price;
        service.DurationInMinutes = command.Request.DurationInMinutes;
        service.IsActive = command.Request.IsActive;

        await _serviceOfferRepository.SaveChangesAsync();

        return new ServiceOfferResponse(service.Id, service.Name, service.Description, service.Price, service.DurationInMinutes, service.IsActive, service.FilialId);
    }
}
