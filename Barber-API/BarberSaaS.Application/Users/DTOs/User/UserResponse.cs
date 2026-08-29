using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace BarberSaaS.Application.Users.DTOs.User
{
    public record UserResponse
    (
        int Id,
        string Name,
        string Email,
        string Role,
        DateTime CreatedAt,
        string? Cpf = null,
        string? Celular = null,
        string? Cep = null,
        // Só preenchido pra Admin/Barber (dono/atende numa filial) — front usa isso
        // logo após o login pra decidir sidebar/home sem precisar de outra chamada.
        int? FilialId = null,
        string? FilialIntegrationType = null
    );
}
