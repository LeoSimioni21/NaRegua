namespace BarberSaaS.Application.Planos.DTOs;

public record PlanoRequest(string Name, string? Description, decimal Price, string BillingCycle, int? ServicesIncludedPerCycle, bool IsActive);
