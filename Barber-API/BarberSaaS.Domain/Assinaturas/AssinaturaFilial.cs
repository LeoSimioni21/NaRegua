using System;

namespace BarberSaaS.Domain.Assinaturas;

// Assinatura da BARBEARIA com o SasBarber (Plano Completo/Básico) — não confundir com
// `Assinatura`, que é o plano de corte do Cliente final numa barbearia. Uma Filial tem no
// máximo uma linha aqui (índice único em FilialId, ver AppDbContext).
public class AssinaturaFilial
{
    public int Id { get; set; }

    public int FilialId { get; set; }
    public virtual BarberSaaS.Domain.Filiais.Filial Filial { get; set; } = null!;

    public int PlanoSaasId { get; set; }
    public virtual BarberSaaS.Domain.Planos.PlanoSaas PlanoSaas { get; set; } = null!;

    public int? CartaoCreditoId { get; set; }
    public virtual BarberSaaS.Domain.Pagamentos.CartaoCredito? CartaoCredito { get; set; }

    // PendingPayment, Active, PastDue, Cancelled — mesmo vocabulário de Assinatura.Status.
    public string Status { get; set; } = "PendingPayment";

    public DateTime StartDate { get; set; } = DateTime.Now;
    public DateTime? NextBillingDate { get; set; }
    public DateTime? CancelledAt { get; set; }

    // Id da assinatura recorrente (preapproval) no Mercado Pago.
    public string? MercadoPagoPreapprovalId { get; set; }
}
