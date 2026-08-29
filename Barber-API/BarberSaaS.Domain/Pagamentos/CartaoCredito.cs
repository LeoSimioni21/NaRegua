using System;
using System.Collections.Generic;

namespace BarberSaaS.Domain.Pagamentos;

// Nunca armazena o número do cartão. Guarda apenas a referência tokenizada
// devolvida pelo gateway de pagamento (Mercado Pago) e os dados de exibição.
public class CartaoCredito
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public virtual BarberSaaS.Domain.User.User User { get; set; } = null!;

    public string MercadoPagoCardId { get; set; } = string.Empty;
    public string Bandeira { get; set; } = string.Empty;
    public string UltimosDigitos { get; set; } = string.Empty;
    public bool IsDefault { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual ICollection<BarberSaaS.Domain.Assinaturas.Assinatura> Assinaturas { get; set; } = new List<BarberSaaS.Domain.Assinaturas.Assinatura>();
}
