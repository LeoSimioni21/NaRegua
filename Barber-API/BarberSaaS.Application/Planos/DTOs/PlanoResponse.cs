namespace BarberSaaS.Application.Planos.DTOs;

public record PlanoResponse(int Id, string Name, string? Description, decimal Price, string BillingCycle, int? ServicesIncludedPerCycle, bool IsActive);
