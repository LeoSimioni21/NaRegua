namespace BarberSaaS.Application.Dashboard.DTOs;

// Label: "Dinheiro" | "Cartao" | "Pix" | "Pendente" (ainda não pago)
public record PaymentBreakdownItem(string Label, int Count, decimal Amount, decimal Percentage);
