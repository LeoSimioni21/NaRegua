using System;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.Application.Auth.DTOs
{
    public record LoginResponse
    (
        string Token,
        DateTime ExpiresAt,
        UserResponse User
    );
}
