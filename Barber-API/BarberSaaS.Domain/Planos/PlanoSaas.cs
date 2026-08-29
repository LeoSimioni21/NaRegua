using System.Collections.Generic;

namespace BarberSaaS.Domain.Planos;

// Plano de ASSINATURA DA BARBEARIA COM O SASBARBER — não confundir com `Plano`, que é o
// plano de corte que o Cliente final assina NA barbearia. Este aqui é a receita do próprio
// SasBarber: cada linha corresponde a um dos 2 níveis oferecidos (Completo/Básico), e
// `IntegrationType` é o que a Filial passa a ter quando a assinatura desse plano fica ativa.
public class PlanoSaas
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Price { get; set; }

    // "Monthly" — único ciclo suportado por enquanto.
    public string BillingCycle { get; set; } = "Monthly";

    // "Interna" (Plano Completo) ou "Externa" (Plano Básico) — mesmo vocabulário de
    // `Filial.IntegrationType`, é o valor que a Filial recebe quando essa assinatura fica ativa.
    public string IntegrationType { get; set; } = "Interna";

    public bool IsActive { get; set; } = true;

    public virtual ICollection<BarberSaaS.Domain.Assinaturas.AssinaturaFilial> Assinaturas { get; set; } = new List<BarberSaaS.Domain.Assinaturas.AssinaturaFilial>();
}
