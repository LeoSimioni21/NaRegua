using System;
using System.Collections.Generic;

namespace BarberSaaS.Domain.Assinaturas;

public class Assinatura
{
    public int Id { get; set; }

    public int ClientId { get; set; }
    public virtual BarberSaaS.Domain.User.User Client { get; set; } = null!;

    public int PlanoId { get; set; }
    public virtual BarberSaaS.Domain.Planos.Plano Plano { get; set; } = null!;

    public int? CartaoCreditoId { get; set; }
    public virtual BarberSaaS.Domain.Pagamentos.CartaoCredito? CartaoCredito { get; set; }

    // PendingPayment, Active, PastDue, Cancelled
    public string Status { get; set; } = "PendingPayment";

    public DateTime StartDate { get; set; } = DateTime.Now;
    public DateTime? NextBillingDate { get; set; }
    public DateTime? CancelledAt { get; set; }

    // Id da assinatura recorrente (preapproval) no Mercado Pago
    public string? MercadoPagoSubscriptionId { get; set; }

    public virtual ICollection<BarberSaaS.Domain.scheduling.scheduling> Schedulings { get; set; } = new List<BarberSaaS.Domain.scheduling.scheduling>();
}
