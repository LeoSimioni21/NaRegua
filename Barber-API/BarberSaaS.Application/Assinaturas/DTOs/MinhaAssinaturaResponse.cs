namespace BarberSaaS.Application.Assinaturas.DTOs;

// ServicosRestantes null = plano ilimitado nesse ciclo.
public record MinhaAssinaturaResponse(
    int AssinaturaId,
    string PlanoNome,
    int? ServicesIncludedPerCycle,
    int ServicosUsadosNoCiclo,
    int? ServicosRestantes
);
