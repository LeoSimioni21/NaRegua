using System.Collections.Generic;

namespace BarberSaaS.Application.Schedulings.DTOs;

// TotalAgendado/TotalRecebido somam TODO o período filtrado (não só a página
// atual) — senão o total mostrado na tela mudaria dependendo de qual página
// o usuário está vendo, o que seria enganoso.
public record SchedulingsPageResponse
(
    List<SchedulingResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    decimal TotalAgendado,
    decimal TotalRecebido
);
