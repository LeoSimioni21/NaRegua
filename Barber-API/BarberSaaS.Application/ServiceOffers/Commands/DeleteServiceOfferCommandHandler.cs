using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.ServiceOffer;

namespace BarberSaaS.Application.ServiceOffers.Commands;

public class DeleteServiceOfferCommandHandler : IRequestHandler<DeleteServiceOfferCommand>
{
    private readonly IServiceOfferRepository _serviceOfferRepository;

    public DeleteServiceOfferCommandHandler(IServiceOfferRepository serviceOfferRepository)
    {
        _serviceOfferRepository = serviceOfferRepository;
    }

    public async Task Handle(DeleteServiceOfferCommand command, CancellationToken cancellationToken)
    {
        var service = await _serviceOfferRepository.GetByIdAsync(command.Id);

        if (service == null || service.FilialId != command.FilialId)
        {
            throw new BusinessException("Serviço não encontrado na base de dados");
        }

        _serviceOfferRepository.DeleteByIdAsync(command.Id);
        await _serviceOfferRepository.SaveChangesAsync();
    }
}
