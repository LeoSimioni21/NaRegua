namespace BarberSaaS.Application.Filiais.DTOs;

public record FilialRequest(
    string Name,
    string Address,
    string? Phone,
    double Latitude,
    double Longitude,
    bool IsActive,
    string IntegrationType,
    string? ExternalBookingUrl = null);
