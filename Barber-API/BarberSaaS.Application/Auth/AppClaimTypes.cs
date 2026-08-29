namespace BarberSaaS.Application.Auth;

public static class AppClaimTypes
{
    // Claim customizada que carrega a filial (barbearia) do usuário autenticado —
    // presente para Admin (dono da filial) e Barber (onde atende); ausente para Client.
    public const string FilialId = "filialId";
}
