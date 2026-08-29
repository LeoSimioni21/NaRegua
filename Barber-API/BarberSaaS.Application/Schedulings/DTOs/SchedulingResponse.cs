using System;

namespace BarberSaaS.Application.Schedulings.DTOs;

public record SchedulingResponse
(
    int Id,
    DateTime StartTime,
    DateTime EndTime,
    int ClientId,
    string ClientName,
    int BarberId,
    string BarberName,
    int ServiceOfferId,
    string ServiceName,
    decimal PriceCharged,
    string Status,
    string? Notes,
    string PaymentStatus,
    string? PaymentMethod,
    DateTime? PaidAt,
    int? FilialId,
    string? FilialName
);
