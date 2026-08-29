namespace BarberSaaS.Application.Schedulings.DTOs;

// PaymentMethod esperado: "Dinheiro", "Cartao" ou "Pix".
public record RegisterPaymentRequest(string PaymentMethod);
