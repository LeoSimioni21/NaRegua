using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Planos.DTOs;
using BarberSaaS.Application.Interfaces.Plano;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.Planos.Commands;

public class CreatePlanoCommandHandler : IRequestHandler<CreatePlanoCommand, PlanoResponse>
{
    private readonly IPlanoRepository _planoRepository;

    public CreatePlanoCommandHandler(IPlanoRepository planoRepository)
    {
        _planoRepository = planoRepository;
    }

    public async Task<PlanoResponse> Handle(CreatePlanoCommand command, CancellationToken cancellationToken)
    {
        CampoValidator.ValidarObrigatorio(command.Request.Name, "Nome do plano");
        CampoValidator.ValidarPositivo(command.Request.Price, "Preço");
        CampoValidator.ValidarBillingCycle(command.Request.BillingCycle);
        if (command.Request.ServicesIncludedPerCycle.HasValue)
        {
            CampoValidator.ValidarPositivo(command.Request.ServicesIncludedPerCycle.Value, "Serviços incluídos por ciclo");
        }

        var plano = new BarberSaaS.Domain.Planos.Plano
        {
            Name = command.Request.Name,
            Description = command.Request.Description,
            Price = command.Request.Price,
            BillingCycle = command.Request.BillingCycle,
            ServicesIncludedPerCycle = command.Request.ServicesIncludedPerCycle,
            IsActive = command.Request.IsActive,
        };

        await _planoRepository.AddAsync(plano);
        await _planoRepository.SaveChangesAsync();

        return new PlanoResponse(plano.Id, plano.Name, plano.Description, plano.Price, plano.BillingCycle, plano.ServicesIncludedPerCycle, plano.IsActive);
    }
}
