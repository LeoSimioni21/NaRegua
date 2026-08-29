namespace BarberSaaS.Application.Dashboard.DTOs;

// Tipo: "PagamentoAtrasado" | "SemConfirmacao" | "CancelamentoAlto"
public record CriticalPointItem(string Tipo, string Titulo, string Descricao, int? SchedulingId);
