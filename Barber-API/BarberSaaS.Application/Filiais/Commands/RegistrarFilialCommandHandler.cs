using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Auth;
using BarberSaaS.Application.Interfaces.Pagamento;
using BarberSaaS.Application.AssinaturasFiliais;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.Filiais.Commands;

public class RegistrarFilialCommandHandler : IRequestHandler<RegistrarFilialCommand, RegistrarFilialResponse>
{
    private readonly IFilialRepository _filialRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAssinaturaFilialRepository _assinaturaFilialRepository;
    private readonly IGoogleAuthService _googleAuthService;
    private readonly IMercadoPagoGateway _gateway;
    private readonly IAssinaturaFilialFactory _assinaturaFilialFactory;

    public RegistrarFilialCommandHandler(
        IFilialRepository filialRepository,
        IUserRepository userRepository,
        IAssinaturaFilialRepository assinaturaFilialRepository,
        IGoogleAuthService googleAuthService,
        IMercadoPagoGateway gateway,
        IAssinaturaFilialFactory assinaturaFilialFactory)
    {
        _filialRepository = filialRepository;
        _userRepository = userRepository;
        _assinaturaFilialRepository = assinaturaFilialRepository;
        _googleAuthService = googleAuthService;
        _gateway = gateway;
        _assinaturaFilialFactory = assinaturaFilialFactory;
    }

    public async Task<RegistrarFilialResponse> Handle(RegistrarFilialCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        CampoValidator.ValidarObrigatorio(request.FilialName, "Nome da barbearia");
        CampoValidator.ValidarObrigatorio(request.Address, "Endereço");
        CampoValidator.ValidarLatitude(request.Latitude);
        CampoValidator.ValidarLongitude(request.Longitude);
        CampoValidator.ValidarObrigatorio(request.CardToken, "Cartão");

        // A conta do Admin nasce com senha OU com Google, nunca os dois — e-mail/nome
        // definitivos só saem daqui, nunca do que o formulário mandou em AdminEmail/AdminName
        // quando é via Google (só o token verificado é confiável).
        string adminNome;
        string adminEmail;
        string? passwordHash;

        if (!string.IsNullOrWhiteSpace(request.GoogleIdToken))
        {
            var googleUser = await _googleAuthService.ValidateTokenAsync(request.GoogleIdToken);
            if (googleUser == null)
            {
                throw new BusinessException("Token do Google inválido ou expirado.");
            }

            adminNome = googleUser.Name;
            adminEmail = googleUser.Email;
            passwordHash = null;
        }
        else
        {
            CampoValidator.ValidarObrigatorio(request.AdminName, "Nome do responsável");
            CampoValidator.ValidarEmail(request.AdminEmail, "E-mail do responsável");
            CampoValidator.ValidarSenha(request.AdminPassword, "Senha do responsável");

            adminNome = request.AdminName;
            adminEmail = request.AdminEmail;
            passwordHash = BCrypt.Net.BCrypt.HashPassword(request.AdminPassword!);
        }

        var emailExistente = await _userRepository.GetByEmailAsync(adminEmail);
        if (emailExistente != null)
        {
            throw new BusinessException("Email já cadastrado no sistema, verifique na base de dados");
        }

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

        // Cobra ANTES de criar qualquer coisa — nunca deixa nascer uma barbearia (ou
        // "aguardando pagamento" parado) sem o cartão ter sido pedido e cobrado de verdade.
        // Se o Mercado Pago recusar, a exceção sobe e nada é persistido.
        var resultadoAssinatura = await _gateway.CriarAssinaturaAsync(
            request.CardToken,
            adminEmail,
            plano.Price,
            motivo: $"SasBarber - {plano.Nome}",
            externalReference: $"filial-cadastro-{adminEmail}");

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
        };

        var admin = new BarberSaaS.Domain.User.User
        {
            Name = adminNome,
            Email = adminEmail,
            PasswordHash = passwordHash,
            Role = "Admin",
            CreatedAt = DateTime.Now,
        };

        var (filialCriada, adminCriado) = await _filialRepository.RegistrarComAdminAsync(filial, admin);

        await _assinaturaFilialFactory.CriarAsync(
            filialCriada.Id, plano.Id, adminCriado.Id, request.Bandeira, request.UltimosDigitos, resultadoAssinatura);

        return new RegistrarFilialResponse(filialCriada.Id, filialCriada.Name, adminCriado.Id, adminCriado.Email);
    }
}
