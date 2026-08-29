using System.Collections.Generic;

namespace BarberSaaS.Domain.Planos;

public class Plano
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }

    // "Monthly" ou "Yearly"
    public string BillingCycle { get; set; } = "Monthly";

    // Quantidade de serviços inclusos por ciclo de cobrança. Null = ilimitado.
    public int? ServicesIncludedPerCycle { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual ICollection<BarberSaaS.Domain.Assinaturas.Assinatura> Assinaturas { get; set; } = new List<BarberSaaS.Domain.Assinaturas.Assinatura>();
}
