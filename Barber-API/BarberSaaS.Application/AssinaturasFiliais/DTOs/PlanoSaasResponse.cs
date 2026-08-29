namespace BarberSaaS.Application.AssinaturasFiliais.DTOs;

public record PlanoSaasResponse(int Id, string Nome, string? Descricao, decimal Price, string BillingCycle, string IntegrationType);
