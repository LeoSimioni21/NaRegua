namespace BarberSaaS.Application.Dashboard.DTOs;

// Demanda = agendamentos criados/atribuídos no período.
// Entrega = quantos desses foram concluídos (Completed).
// Eficacia = Entrega / Demanda, em %.
// CapacidadeHoras = soma das durações dos serviços concluídos, em horas.
public record ProfessionalPerformanceItem
(
    int BarberId,
    string BarberName,
    int Demanda,
    int Entrega,
    int Cancelados,
    decimal Eficacia,
    decimal CapacidadeHoras,
    decimal Faturamento
);
