using System.Collections.Generic;

namespace BarberSaaS.Application.Filiais.DTOs;

public record FilialServiceSummaryResponse(int Id, string Name, string? Description, decimal Price, int DurationInMinutes);

public record BarberSummaryResponse(int Id, string Name);

public record ProdutoSummaryResponse(int Id, string Name, string? Description, decimal Price, string? ImageUrl);

// Detalhe público de uma barbearia — usado na tela de agendamento do cliente.
// Só traz serviços ativos e barbeiros (nunca o Admin, que também usa FilialId).
// Quando IntegrationType = "Externa", Services/Barbers vêm sempre vazios (a
// barbearia não usa nosso catálogo) e o front deve mostrar o redirecionamento
// pra ExternalBookingUrl em vez do fluxo de agendamento interno.
public record FilialDetailResponse(
    int Id,
    string Name,
    string Address,
    string? Phone,
    double Latitude,
    double Longitude,
    string IntegrationType,
    string? ExternalBookingUrl,
    List<FilialServiceSummaryResponse> Services,
    List<BarberSummaryResponse> Barbers,
    List<ProdutoSummaryResponse> Produtos
);
