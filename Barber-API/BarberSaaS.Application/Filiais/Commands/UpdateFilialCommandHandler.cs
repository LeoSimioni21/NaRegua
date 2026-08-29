using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.Filiais.Commands;

public class UpdateFilialCommandHandler : IRequestHandler<UpdateFilialCommand, FilialMapaResponse>
{
    private readonly IFilialRepository _filialRepository;

    public UpdateFilialCommandHandler(IFilialRepository filialRepository)
    {
        _filialRepository = filialRepository;
    }

    public async Task<FilialMapaResponse> Handle(UpdateFilialCommand command, CancellationToken cancellationToken)
    {
        var filial = await _filialRepository.GetByIdAsync(command.Id);

        if (filial == null)
        {
            throw new BusinessException("Barbearia não encontrada.");
        }

        var request = command.Request;

        CampoValidator.ValidarObrigatorio(request.Name, "Nome da barbearia");
        CampoValidator.ValidarObrigatorio(request.Address, "Endereço");
        CampoValidator.ValidarLatitude(request.Latitude);
        CampoValidator.ValidarLongitude(request.Longitude);
        CampoValidator.ValidarIntegrationType(request.IntegrationType);

        if (request.IntegrationType == "Externa" && string.IsNullOrWhiteSpace(request.ExternalBookingUrl))
        {
            throw new BusinessException("Informe o link de agendamento do sistema externo.");
        }

        filial.Name = request.Name;
        filial.Address = request.Address;
        filial.Phone = request.Phone;
        filial.Latitude = request.Latitude;
        filial.Longitude = request.Longitude;
        filial.IsActive = request.IsActive;
        filial.IntegrationType = request.IntegrationType;
        filial.ExternalBookingUrl = request.IntegrationType == "Externa" ? request.ExternalBookingUrl : null;

        await _filialRepository.SaveChangesAsync();

        return new FilialMapaResponse(filial.Id, filial.Name, filial.Address, filial.Latitude, filial.Longitude, filial.IntegrationType);
    }
}
