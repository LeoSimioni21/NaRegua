using System;

namespace BarberSaaS.Domain.Disponibilidade;

// Exceção pontual à grade de HorarioTrabalho (folga, férias, atestado etc.)
public class Folga
{
    public int Id { get; set; }

    public int BarberId { get; set; }
    public virtual BarberSaaS.Domain.User.User Barber { get; set; } = null!;

    public DateTime Data { get; set; }
    public string? Motivo { get; set; }
}
