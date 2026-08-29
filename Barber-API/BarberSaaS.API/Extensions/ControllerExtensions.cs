using System.Security.Claims;
using BarberSaaS.Application.Auth;
using Microsoft.AspNetCore.Mvc;

namespace BarberSaaS.API.Extensions;

public static class ControllerExtensions
{
    // Id do usuário autenticado, extraído do claim gerado no login (JwtTokenGenerator).
    public static int GetCurrentUserId(this ControllerBase controller)
    {
        var value = controller.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : 0;
    }

    // Filial (barbearia) do usuário autenticado — presente para Admin/Barber, ausente para Client.
    public static int? GetCurrentFilialId(this ControllerBase controller)
    {
        var value = controller.User.FindFirstValue(AppClaimTypes.FilialId);
        return int.TryParse(value, out var id) ? id : (int?)null;
    }

    // E-mail do usuário autenticado, extraído do claim gerado no login — usado como
    // `payer_email` nas chamadas ao Mercado Pago.
    public static string GetCurrentEmail(this ControllerBase controller)
    {
        return controller.User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
    }
}
