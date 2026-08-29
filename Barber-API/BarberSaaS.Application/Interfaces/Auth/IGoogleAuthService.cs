using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Auth;

public record GoogleUserInfo(string Email, string Name);

public interface IGoogleAuthService
{
    // Retorna null se o token for inválido/expirado/de outro Client ID (nunca confiar
    // em dados de usuário vindos do próprio corpo da requisição — só do token verificado).
    Task<GoogleUserInfo?> ValidateTokenAsync(string idToken);
}
