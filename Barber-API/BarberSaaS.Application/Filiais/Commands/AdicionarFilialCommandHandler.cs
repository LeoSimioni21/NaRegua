using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.AssinaturasFiliais;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Application.Interfaces.Pagamento;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.Filiais.Commands;

public class AdicionarFilialCommandHandler : IRequestHandler<AdicionarFilialCommand, AdicionarFilialResponse>
{
    private readonly IFilialRepository _filialRepository;
    private readonly IAssinaturaFilialRepository _assinaturaFilialRepository;
    private readonly IMercadoPagoGateway _gateway;
    private readonly IAssinaturaFilialFactory _assinaturaFilialFactory;

    public AdicionarFilialCommandHandler(
        IFilialRepository filialRepository,
        IAssinaturaFilialRepository assinaturaFilialRepository,
        IMercadoPagoGateway gateway,
        IAssinaturaFilialFactory assinaturaFilialFactory)
    {
        _filialRepository = filialRepository;
        _assinaturaFilialRepository = assinaturaFilialRepository;
        _gateway = gateway;
        _assinaturaFilialFactory = assinaturaFilialFactory;
    }

    public async Task<AdicionarFilialResponse> Handle(AdicionarFilialCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        CampoValidator.ValidarObrigatorio(request.FilialName, "Nome da barbearia");
        CampoValidator.ValidarObrigatorio(request.Address, "Endereço");
        CampoValidator.ValidarLatitude(request.Latitude);
        CampoValidator.ValidarLongitude(request.Longitude);
        CampoValidator.ValidarObrigatorio(request.CardToken, "Cartão");

        var plano = await _assinaturaFilialRepository.GetPlanoByIdAsync(request.PlanoSaasId);
        if (plano == null || !plano.IsActive)
        {
            throw new BusinessException("Plano não encontrado ou inativo.");
        }
        CampoValidator.ValidarIntegrationType(plano.IntegrationType);

        if (plano.IntegrationType == "Externa" && string.IsNullOrWhiteSpace(request.ExternalBookingUrl))
        {
            throw new BusinessException("Informe o link de agendamento do sistema externo.");
        }

        // Mesma regra do cadastro público: cobra ANTES de criar a Filial — nunca nasce uma
        // barbearia nova (nem "aguardando pagamento") sem o cartão ter sido pedido de verdade.
        var resultadoAssinatura = await _gateway.CriarAssinaturaAsync(
            request.CardToken,
            command.OwnerEmail,
            plano.Price,
            motivo: $"SasBarber - {plano.Nome}",
            externalReference: $"filial-adicional-{command.OwnerId}-{request.FilialName}");

        var filial = new BarberSaaS.Domain.Filiais.Filial
        {
            Name = request.FilialName,
            Address = request.Address,
            Phone = request.Phone,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsActive = true,
            IntegrationType = plano.IntegrationType,
            ExternalBookingUrl = plano.IntegrationType == "Externa" ? request.ExternalBookingUrl : null,
            OwnerId = command.OwnerId,
        };

        await _filialRepository.AddAsync(filial);
        await _filialRepository.SaveChangesAsync();

        await _assinaturaFilialFactory.CriarAsync(
            filial.Id, plano.Id, command.OwnerId, request.Bandeira, request.UltimosDigitos, resultadoAssinatura);

        return new AdicionarFilialResponse(filial.Id, filial.Name);
    }
}
