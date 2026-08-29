using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Scheduling;

public interface ISchedulingRepository
{
    // Retorna sempre com Client, Barber e ServiceOffer carregados, paginado.
    // dateFrom/dateTo filtram por StartTime dentro de [dateFrom, dateTo] (inclusive nos dois lados).
    Task<(List<BarberSaaS.Domain.scheduling.scheduling> Items, int TotalCount)> GetAllPagedAsync(
        DateTime? dateFrom, DateTime? dateTo, int? barberId, string? status, int? clientId,
        int? filialId, int page, int pageSize);

    // Soma de PriceCharged (agendado = tudo não cancelado; recebido = PaymentStatus=Paid)
    // sobre TODO o período filtrado, não só a página atual.
    Task<(decimal TotalAgendado, decimal TotalRecebido)> GetTotaisAsync(
        DateTime? dateFrom, DateTime? dateTo, int? barberId, string? status, int? clientId, int? filialId);
    Task<BarberSaaS.Domain.scheduling.scheduling?> GetByIdAsync(int id);
    Task<List<BarberSaaS.Domain.scheduling.scheduling>> GetUpcomingAsync(int take, int? barberId = null, int? filialId = null);

    // Para relatórios/analytics: todos os agendamentos com StartTime dentro de
    // [from, to), navegações carregadas.
    Task<List<BarberSaaS.Domain.scheduling.scheduling>> GetInRangeAsync(DateTime from, DateTime to, int? barberId = null, int? filialId = null);

    // Igual a GetInRangeAsync, mas só a contagem — usado pelos comparativos período-sobre-
    // período do dashboard (não precisa materializar Client/Barber/ServiceOffer só pra contar).
    Task<int> CountInRangeAsync(DateTime from, DateTime to, string? status = null, int? barberId = null, int? filialId = null);

    // Existe algum agendamento não cancelado desse barbeiro/cliente cujo intervalo
    // [StartTime, EndTime) cruza com o intervalo informado? (excludeId ignora o próprio
    // registro em edições)
    Task<bool> HasBarberConflictAsync(int barberId, DateTime startTime, DateTime endTime, int? excludeId);
    Task<bool> HasClientConflictAsync(int clientId, DateTime startTime, DateTime endTime, int? excludeId);

    Task AddAsync(BarberSaaS.Domain.scheduling.scheduling scheduling);
    void DeleteByIdAsync(int id);

    Task SaveChangesAsync();
}
