using System;

namespace BarberSaaS.Application.Schedulings.DTOs;

public record SchedulingRequest
(
    DateTime StartTime,
    int ClientId,
    int BarberId,
    int ServiceOfferId,
    int? FilialId,
    string? Notes,
    // Quando informado, tenta cobrir esse agendamento pela assinatura do cliente —
    // sempre revalidado no servidor (dono da assinatura, status Active, cota restante).
    int? AssinaturaId = null
);
