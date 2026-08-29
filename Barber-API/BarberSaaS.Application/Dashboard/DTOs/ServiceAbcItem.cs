namespace BarberSaaS.Application.Dashboard.DTOs;

// Classe: "A" | "B" | "C" — classificação ABC/Pareto por faturamento.
public record ServiceAbcItem
(
    int ServiceOfferId,
    string ServiceName,
    decimal Revenue,
    decimal PercentageOfTotal,
    decimal CumulativePercentage,
    string Classe
);
