using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Disponibilidade;

public interface IWorkScheduleRepository
{
    Task<BarberSaaS.Domain.Disponibilidade.HorarioTrabalho?> GetHorarioAsync(int barberId, DayOfWeek diaDaSemana);
    Task<bool> TemFolgaAsync(int barberId, DateTime data);

    // CRUD usado pela tela de ajuste de horário/folga por profissional — os dois métodos
    // acima continuam existindo só pra validação de agendamento (Create/UpdateScheduling,
    // GetAvailableSlots), não mexi neles.
    Task<List<BarberSaaS.Domain.Disponibilidade.HorarioTrabalho>> ListHorariosAsync(int barberId);

    // Substitui a grade semanal inteira do barbeiro de uma vez — mais simples e sem risco de
    // ficar entrada duplicada/orfã por dia da semana do que fazer diff item a item.
    Task ReplaceHorariosAsync(int barberId, List<BarberSaaS.Domain.Disponibilidade.HorarioTrabalho> novosHorarios);

    Task<List<BarberSaaS.Domain.Disponibilidade.Folga>> ListFolgasAsync(int barberId);
    Task AddFolgaAsync(BarberSaaS.Domain.Disponibilidade.Folga folga);
    Task<BarberSaaS.Domain.Disponibilidade.Folga?> GetFolgaByIdAsync(int id);
    void RemoveFolga(BarberSaaS.Domain.Disponibilidade.Folga folga);

    Task SaveChangesAsync();
}
