namespace BarberSaaS.Application.Users;

// Garante que o valor de Role sempre saia em uma grafia canônica (Admin/Barber/Client),
// independente de como foi digitado/gravado originalmente no banco (ex: "admin", "ADMIN").
// Sem isso, comparações sensíveis a maiúsculas/minúsculas (claims de role no JWT,
// [Authorize(Roles=...)], guards no frontend) falham silenciosamente.
public static class RoleNormalizer
{
    public static string Normalize(string? role)
    {
        return role?.Trim().ToLowerInvariant() switch
        {
            "admin" => "Admin",
            "barber" => "Barber",
            "client" => "Client",
            _ => role ?? string.Empty,
        };
    }
}
