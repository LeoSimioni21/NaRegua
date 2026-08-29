namespace BarberSaaS.Application.ServiceOffers.DTOs;

public record ServiceOfferResponse
(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int DurationInMinutes,
    bool IsActive,
    int FilialId
);
