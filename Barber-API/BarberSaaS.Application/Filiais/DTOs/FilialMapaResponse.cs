namespace BarberSaaS.Application.Filiais.DTOs;

// Formato enxuto — só o necessário para desenhar os pins no mapa público.
public record FilialMapaResponse(int Id, string Name, string Address, double Latitude, double Longitude, string IntegrationType);
