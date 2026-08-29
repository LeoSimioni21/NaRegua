namespace BarberSaaS.Application.Users.DTOs.User
{
    public record UpdateUserRequest
    (
        string Name,
        string Email,
        string? Cpf = null,
        string? Celular = null,
        string? Cep = null
    );
}
