using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Planos.DTOs;
using BarberSaaS.Application.Interfaces.Plano;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.Planos.Commands;

public class UpdatePlanoCommandHandler : IRequestHandler<UpdatePlanoCommand, PlanoResponse>
{
    private readonly IPlanoRepository _planoRepository;

    public UpdatePlanoCommandHandler(IPlanoRepository planoRepository)
    {
        _planoRepository = planoRepository;
    }

    public async Task<PlanoResponse> Handle(UpdatePlanoCommand command, CancellationToken cancellationToken)
    {
        var plano = await _planoRepository.GetByIdAsync(command.Id);
        if (plano == null)
        {
            throw new BusinessException("Plano não encontrado na base de dados");
        }

        CampoValidator.ValidarObrigatorio(command.Request.Name, "Nome do plano");
        CampoValidator.ValidarPositivo(command.Request.Price, "Preço");
        CampoValidator.ValidarBillingCycle(command.Request.BillingCycle);
        if (command.Request.ServicesIncludedPerCycle.HasValue)
        {
            CampoValidator.ValidarPositivo(command.Request.ServicesIncludedPerCycle.Value, "Serviços incluídos por ciclo");
        }

        plano.Name = command.Request.Name;
        plano.Description = command.Request.Description;
        plano.Price = command.Request.Price;
        plano.BillingCycle = command.Request.BillingCycle;
        plano.ServicesIncludedPerCycle = command.Request.ServicesIncludedPerCycle;
        plano.IsActive = command.Request.IsActive;

        await _planoRepository.SaveChangesAsync();

        return new PlanoResponse(plano.Id, plano.Name, plano.Description, plano.Price, plano.BillingCycle, plano.ServicesIncludedPerCycle, plano.IsActive);
    }
}
