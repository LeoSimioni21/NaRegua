namespace BarberSaaS.Application.ServiceOffers.DTOs;

public record ServiceOfferRequest
(
    string Name,
    string? Description,
    decimal Price,
    int DurationInMinutes,
    bool IsActive
);
