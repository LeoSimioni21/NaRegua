namespace BarberSaaS.Application.Users.DTOs.User
{
    public record ChangePasswordRequest
    (
        string SenhaAtual,
        string NovaSenha
    );
}
