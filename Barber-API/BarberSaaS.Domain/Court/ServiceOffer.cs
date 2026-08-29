using BarberSaaS.Domain.scheduling;
using System;
using System.Collections.Generic;

namespace BarberSaaS.Domain.Court;

public class ServiceOffer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // ex: "Corte Degradê + Barba"
    public string? Description { get; set; }
    public decimal Price { get; set; } // Equivalente ao courtValue
    public int DurationInMinutes { get; set; } // Muito importante para evitar choque de horários! (ex: 30, 45)
    public bool IsActive { get; set; } = true;

    // Cada barbearia tem seu próprio catálogo de serviços.
    public int FilialId { get; set; }
    public virtual BarberSaaS.Domain.Filiais.Filial Filial { get; set; } = null!;

    public virtual ICollection<BarberSaaS.Domain.scheduling.scheduling> Schedulings { get; set; } = new List<BarberSaaS.Domain.scheduling.scheduling>();
}
