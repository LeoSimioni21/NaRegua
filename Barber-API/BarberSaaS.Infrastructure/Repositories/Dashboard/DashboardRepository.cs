using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.Dashboard;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _appDbContext;

    public DashboardRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<int> CountAppointmentsTodayAsync(int? barberId = null, int? filialId = null)
    {
        var inicioDoDia = DateTime.Today;
        var fimDoDia = inicioDoDia.AddDays(1);

        var query = _appDbContext.Schedulings
            .Where(s => s.StartTime >= inicioDoDia && s.StartTime < fimDoDia);

        if (barberId.HasValue)
        {
            query = query.Where(s => s.BarberId == barberId.Value);
        }

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        return await query.CountAsync();
    }

    // Faturamento = dinheiro que efetivamente entrou. Usa PaidAt (quando o
    // pagamento foi registrado), não StartTime (quando o corte está marcado) —
    // um agendamento Pending/Confirmed ainda não gerou faturamento nenhum,
    // só quando alguém confirma o recebimento é que PaymentStatus vira "Paid".
    public async Task<decimal> SumRevenueTodayAsync(int? barberId = null, int? filialId = null)
    {
        var inicioDoDia = DateTime.Today;
        var fimDoDia = inicioDoDia.AddDays(1);

        var query = _appDbContext.Schedulings
            .Where(s => s.PaymentStatus == "Paid" && s.PaidAt >= inicioDoDia && s.PaidAt < fimDoDia);

        if (barberId.HasValue)
        {
            query = query.Where(s => s.BarberId == barberId.Value);
        }

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        return await query.SumAsync(s => (decimal?)s.PriceCharged) ?? 0m;
    }

    public async Task<decimal> SumRevenueMonthAsync(int? barberId = null, int? filialId = null)
    {
        var inicioDoMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var inicioProximoMes = inicioDoMes.AddMonths(1);

        var query = _appDbContext.Schedulings
            .Where(s => s.PaymentStatus == "Paid" && s.PaidAt >= inicioDoMes && s.PaidAt < inicioProximoMes);

        if (barberId.HasValue)
        {
            query = query.Where(s => s.BarberId == barberId.Value);
        }

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        return await query.SumAsync(s => (decimal?)s.PriceCharged) ?? 0m;
    }

    // Valor "na mesa": agendamentos de hoje que ainda não foram pagos.
    public async Task<decimal> SumPendingRevenueTodayAsync(int? barberId = null, int? filialId = null)
    {
        var inicioDoDia = DateTime.Today;
        var fimDoDia = inicioDoDia.AddDays(1);

        var query = _appDbContext.Schedulings
            .Where(s => s.PaymentStatus == "Unpaid" && s.Status != "Cancelled"
                && s.StartTime >= inicioDoDia && s.StartTime < fimDoDia);

        if (barberId.HasValue)
        {
            query = query.Where(s => s.BarberId == barberId.Value);
        }

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        return await query.SumAsync(s => (decimal?)s.PriceCharged) ?? 0m;
    }

    public async Task<int> CountDistinctClientsAsync(int? filialId = null)
    {
        var query = _appDbContext.Schedulings.AsQueryable();

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        return await query.Select(s => s.ClientId).Distinct().CountAsync();
    }

    public async Task<List<(int Year, int Month, decimal Total)>> SumRevenueByMonthAsync(DateTime desde, int? filialId = null)
    {
        var query = _appDbContext.Schedulings
            .Where(s => s.PaymentStatus == "Paid" && s.PaidAt != null && s.PaidAt >= desde);

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        var agrupado = await query
            .GroupBy(s => new { s.PaidAt!.Value.Year, s.PaidAt!.Value.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(s => s.PriceCharged) })
            .ToListAsync();

        return agrupado.Select(g => (g.Year, g.Month, g.Total)).ToList();
    }

    // Mesma convenção de SumRevenueTodayAsync/SumRevenueMonthAsync: recebido = PaidAt na
    // janela, não StartTime — dinheiro conta quando foi de fato pago, não quando marcado.
    public async Task<decimal> SumRevenueInRangeAsync(DateTime from, DateTime toExclusivo, int? barberId = null, int? filialId = null)
    {
        var query = _appDbContext.Schedulings
            .Where(s => s.PaymentStatus == "Paid" && s.PaidAt >= from && s.PaidAt < toExclusivo);

        if (barberId.HasValue)
        {
            query = query.Where(s => s.BarberId == barberId.Value);
        }

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        return await query.SumAsync(s => (decimal?)s.PriceCharged) ?? 0m;
    }

    public async Task<int> CountNewClientsInRangeAsync(DateTime from, DateTime toExclusivo, int? filialId = null)
    {
        var query = _appDbContext.Schedulings.AsQueryable();

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        var primeiroAgendamentoPorCliente = await query
            .GroupBy(s => s.ClientId)
            .Select(g => g.Min(s => s.StartTime))
            .ToListAsync();

        return primeiroAgendamentoPorCliente.Count(d => d >= from && d < toExclusivo);
    }

    public async Task<(string? Nome, int Quantidade)> GetServicoMaisVendidoAsync(DateTime from, DateTime toExclusivo, int? barberId = null, int? filialId = null)
    {
        var query = _appDbContext.Schedulings
            .Where(s => s.StartTime >= from && s.StartTime < toExclusivo && s.Status != "Cancelled");

        if (barberId.HasValue)
        {
            query = query.Where(s => s.BarberId == barberId.Value);
        }

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        // Agrupa por ServiceOfferId (coluna simples) em vez de ServiceOffer.Name — agrupar
        // direto por uma propriedade de navegação numa query traduzida pro SQL é um padrão
        // sem precedente neste projeto; o nome busca-se à parte, já com o Id resolvido.
        var top = await query
            .GroupBy(s => s.ServiceOfferId)
            .Select(g => new { ServiceOfferId = g.Key, Quantidade = g.Count() })
            .OrderByDescending(g => g.Quantidade)
            .FirstOrDefaultAsync();

        if (top == null)
        {
            return (null, 0);
        }

        var nome = await _appDbContext.ServiceOffers
            .Where(s => s.Id == top.ServiceOfferId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync();

        return (nome, top.Quantidade);
    }
}
