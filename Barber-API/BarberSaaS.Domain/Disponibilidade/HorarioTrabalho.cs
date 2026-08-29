using System;

namespace BarberSaaS.Domain.Disponibilidade;

// Grade semanal fixa de atendimento de um barbeiro (ex: Segunda 09:00-18:00)
public class HorarioTrabalho
{
    public int Id { get; set; }

    public int BarberId { get; set; }
    public virtual BarberSaaS.Domain.User.User Barber { get; set; } = null!;

    public DayOfWeek DiaDaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFim { get; set; }
}
