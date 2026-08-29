using System;

namespace BarberSaaS.Application.AssinaturasFiliais.DTOs;

public record AssinaturaFilialResponse(
    int Id,
    string Status,
    PlanoSaasResponse Plano,
    DateTime StartDate,
    DateTime? NextBillingDate,
    DateTime? CancelledAt);
