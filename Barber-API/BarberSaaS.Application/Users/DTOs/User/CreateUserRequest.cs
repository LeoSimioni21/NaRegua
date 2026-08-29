using System;
using System.Collections.Generic;
using System.Text;

namespace BarberSaaS.Application.Users.DTOs.User
{
    public record CreateUserRequest
    (
        string Name,
        string Email,
        string Password,
        string Role,
        string? Cpf = null,
        string? Celular = null,
        string? Cep = null,
        // Nunca vem confiável do corpo da requisição — sempre resolvido/sobrescrito
        // pelo controller (UserController.Create) a partir do papel do chamador.
        int? FilialId = null
    );
}
