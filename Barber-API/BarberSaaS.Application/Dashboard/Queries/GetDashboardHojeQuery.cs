using MediatR;
using BarberSaaS.Application.Dashboard.DTOs;

namespace BarberSaaS.Application.Dashboard.Queries;

// Periodo: "Hoje" | "Semana" | "Mes" — controla a janela do comparativo (Desempenho e
// Outros indicadores); AgendamentosHoje/AtendidosHoje/RecebidoHoje/AReceberHoje e a agenda
// do dia são sempre "hoje", independente do período escolhido.
public record GetDashboardHojeQuery(string Periodo, int? BarberId, int? FilialId) : IRequest<DashboardHojeResponse>;
