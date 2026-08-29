namespace BarberSaaS.Application.Filiais.DTOs;

// Um Admin já logado cadastra mais uma barbearia pra própria conta (rede de barbearias) —
// mesmo fluxo de plano/pagamento do cadastro público (RegistrarFilialRequest), mas sem os
// campos de conta (já está autenticado, o dono já existe).
public record AdicionarFilialRequest(
    string FilialName,
    string Address,
    string? Phone,
    double Latitude,
    double Longitude,
    int PlanoSaasId,
    string CardToken,
    string Bandeira,
    string UltimosDigitos,
    string? ExternalBookingUrl = null
);

public record AdicionarFilialResponse(int FilialId, string FilialName);
