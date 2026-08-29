using System;
using System.Text.RegularExpressions;

namespace BarberSaaS.Application.Validacao;

// Validações de campo simples reaproveitadas por vários handlers (cadastro de usuário,
// registro de filial etc). Lança BusinessException direto — quem chama só precisa invocar,
// sem `if` espalhado em cada handler.
public static class CampoValidator
{
    private const int TamanhoMinimoSenha = 8;

    // Regex simples de formato (não valida se o domínio existe de verdade) — suficiente pra
    // recusar entradas obviamente inválidas como "not-an-email".
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public static void ValidarEmail(string? email, string nomeCampo = "E-mail")
    {
        if (string.IsNullOrWhiteSpace(email) || !EmailRegex.IsMatch(email))
        {
            throw new BusinessException($"{nomeCampo} inválido.");
        }
    }

    public static void ValidarSenha(string? senha, string nomeCampo = "Senha")
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < TamanhoMinimoSenha)
        {
            throw new BusinessException($"{nomeCampo} precisa ter pelo menos {TamanhoMinimoSenha} caracteres.");
        }
    }

    public static void ValidarObrigatorio(string? valor, string nomeCampo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new BusinessException($"{nomeCampo} é obrigatório.");
        }
    }

    public static void ValidarLatitude(double latitude)
    {
        if (latitude < -90 || latitude > 90)
        {
            throw new BusinessException("Latitude fora do intervalo válido (-90 a 90).");
        }
    }

    public static void ValidarLongitude(double longitude)
    {
        if (longitude < -180 || longitude > 180)
        {
            throw new BusinessException("Longitude fora do intervalo válido (-180 a 180).");
        }
    }

    public static void ValidarPositivo(decimal valor, string nomeCampo)
    {
        if (valor <= 0)
        {
            throw new BusinessException($"{nomeCampo} precisa ser maior que zero.");
        }
    }

    public static void ValidarPositivo(int valor, string nomeCampo)
    {
        if (valor <= 0)
        {
            throw new BusinessException($"{nomeCampo} precisa ser maior que zero.");
        }
    }

    private static readonly string[] TiposDeIntegracaoValidos = { "Interna", "Externa" };

    // "Interna" (Plano Completo) ou "Externa" (Plano Básico) — nunca aceita/coage
    // silenciosamente outro valor pra um dos dois (isso mascararia bug do chamador).
    public static void ValidarIntegrationType(string? integrationType)
    {
        if (integrationType == null || Array.IndexOf(TiposDeIntegracaoValidos, integrationType) < 0)
        {
            throw new BusinessException("Tipo de integração inválido — use \"Interna\" ou \"Externa\".");
        }
    }

    private static readonly string[] CiclosDeCobrancaValidos = { "Monthly", "Yearly" };

    public static void ValidarBillingCycle(string? billingCycle)
    {
        if (billingCycle == null || Array.IndexOf(CiclosDeCobrancaValidos, billingCycle) < 0)
        {
            throw new BusinessException("Ciclo de cobrança inválido — use \"Monthly\" ou \"Yearly\".");
        }
    }
}
