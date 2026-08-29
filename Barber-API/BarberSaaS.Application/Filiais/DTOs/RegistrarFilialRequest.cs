namespace BarberSaaS.Application.Filiais.DTOs;

// Cadastro público de uma nova barbearia — cria a Filial e seu Admin dono atomicamente.
// PlanoSaasId escolhe o plano do SasBarber já no cadastro (Completo/Básico), e o pagamento
// é cobrado NA HORA (CardToken vem do MP.js, tokenizado no navegador) — nunca fica
// "aguardando pagamento" sem ninguém ter pedido o cartão; se o Mercado Pago recusar, o
// cadastro inteiro falha e nada é criado (ver RegistrarFilialCommandHandler).
// IntegrationType da Filial é derivado do plano, nunca aceito como string solta do cliente.
// ExternalBookingUrl só é obrigatória quando o plano escolhido é do tipo "Externa".
//
// A conta do Admin nasce de um dos dois jeitos, nunca os dois: com senha (AdminPassword) ou
// via Google (GoogleIdToken) — mesmo princípio do login social já usado em
// LoginComGoogleCommandHandler, o e-mail/nome vêm do token verificado, nunca do que o
// formulário mandou (AdminEmail/AdminName viram só um fallback de exibição pro caso sem Google).
public record RegistrarFilialRequest(
    string FilialName,
    string Address,
    string? Phone,
    double Latitude,
    double Longitude,
    string AdminName,
    string AdminEmail,
    int PlanoSaasId,
    string CardToken,
    string Bandeira,
    string UltimosDigitos,
    string? AdminPassword = null,
    string? GoogleIdToken = null,
    string? ExternalBookingUrl = null
);

public record RegistrarFilialResponse(int FilialId, string FilialName, int AdminId, string AdminEmail);
