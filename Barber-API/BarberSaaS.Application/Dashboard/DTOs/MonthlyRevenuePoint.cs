namespace BarberSaaS.Application.Dashboard.DTOs;

public record MonthlyRevenuePoint(int Year, int Month, string Label, decimal Total);
