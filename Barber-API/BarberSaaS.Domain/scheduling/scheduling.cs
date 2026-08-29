using System;

namespace BarberSaaS.Domain.scheduling;

public class scheduling
{
    public int Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public int ClientId { get; set; }
    // Caminho absoluto para a classe User
    public virtual BarberSaaS.Domain.User.User Client { get; set; } = null!;

    public int BarberId { get; set; }
    // Caminho absoluto para a classe User
    public virtual BarberSaaS.Domain.User.User Barber { get; set; } = null!;

    public int ServiceOfferId { get; set; }
    // Caminho absoluto para a classe ServiceOffer
    public virtual BarberSaaS.Domain.Court.ServiceOffer ServiceOffer { get; set; } = null!;

    public decimal PriceCharged { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? Notes { get; set; }

    // Faturamento só deve contar o que foi de fato recebido — nunca o valor
    // de um agendamento que ainda está Pending/Confirmed. "Unpaid" é o
    // padrão; quando coberto por assinatura já nasce "Paid" (o cliente já
    // pagou via mensalidade), senão fica pendente até alguém confirmar o
    // recebimento (dinheiro/cartão/pix).
    public string PaymentStatus { get; set; } = "Unpaid";
    public string? PaymentMethod { get; set; }
    public DateTime? PaidAt { get; set; }

    public int? FilialId { get; set; }
    public virtual BarberSaaS.Domain.Filiais.Filial? Filial { get; set; }

    // Preenchido quando o atendimento é coberto por uma assinatura ativa,
    // em vez de cobrado avulso.
    public int? AssinaturaId { get; set; }
    public virtual BarberSaaS.Domain.Assinaturas.Assinatura? Assinatura { get; set; }
}