using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.Scheduling;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class SchedulingRepository : ISchedulingRepository
{
    private readonly AppDbContext _appDbContext;

    public SchedulingRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    private IQueryable<BarberSaaS.Domain.scheduling.scheduling> ComNavegacoes()
    {
        return _appDbContext.Schedulings
            .Include(s => s.Client)
            .Include(s => s.Barber)
            .Include(s => s.ServiceOffer)
            .Include(s => s.Filial);
    }

    private IQueryable<BarberSaaS.Domain.scheduling.scheduling> ComFiltros(
        IQueryable<BarberSaaS.Domain.scheduling.scheduling> query,
        DateTime? dateFrom, DateTime? dateTo, int? barberId, string? status, int? clientId, int? filialId = null)
    {
        if (dateFrom.HasValue)
        {
            query = query.Where(s => s.StartTime >= dateFrom.Value.Date);
        }

        if (dateTo.HasValue)
        {
            var fimDoDia = dateTo.Value.Date.AddDays(1);
            query = query.Where(s => s.StartTime < fimDoDia);
        }

        if (barberId.HasValue)
        {
            query = query.Where(s => s.BarberId == barberId.Value);
        }

        if (clientId.HasValue)
        {
            query = query.Where(s => s.ClientId == clientId.Value);
        }

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(s => s.Status == status);
        }

        return query;
    }

    public async Task<(List<BarberSaaS.Domain.scheduling.scheduling> Items, int TotalCount)> GetAllPagedAsync(
        DateTime? dateFrom, DateTime? dateTo, int? barberId, string? status, int? clientId,
        int? filialId, int page, int pageSize)
    {
        var query = ComFiltros(ComNavegacoes(), dateFrom, dateTo, barberId, status, clientId, filialId);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(s => s.StartTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(decimal TotalAgendado, decimal TotalRecebido)> GetTotaisAsync(
        DateTime? dateFrom, DateTime? dateTo, int? barberId, string? status, int? clientId, int? filialId)
    {
        var query = ComFiltros(_appDbContext.Schedulings, dateFrom, dateTo, barberId, status, clientId, filialId);

        var totalAgendado = await query
            .Where(s => s.Status != "Cancelled")
            .SumAsync(s => (decimal?)s.PriceCharged) ?? 0m;

        var totalRecebido = await query
            .Where(s => s.PaymentStatus == "Paid")
            .SumAsync(s => (decimal?)s.PriceCharged) ?? 0m;

        return (totalAgendado, totalRecebido);
    }

    public async Task<BarberSaaS.Domain.scheduling.scheduling?> GetByIdAsync(int id)
    {
        return await ComNavegacoes().FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<BarberSaaS.Domain.scheduling.scheduling>> GetUpcomingAsync(int take, int? barberId = null, int? filialId = null)
    {
        var agora = DateTime.Now;

        var query = ComNavegacoes()
            .Where(s => s.StartTime >= agora && (s.Status == "Pending" || s.Status == "Confirmed"));

        if (barberId.HasValue)
        {
            query = query.Where(s => s.BarberId == barberId.Value);
        }

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        return await query
            .OrderBy(s => s.StartTime)
            .Take(take)
            .ToListAsync();
    }

    public async Task<List<BarberSaaS.Domain.scheduling.scheduling>> GetInRangeAsync(DateTime from, DateTime to, int? barberId = null, int? filialId = null)
    {
        var query = ComNavegacoes().Where(s => s.StartTime >= from && s.StartTime < to);

        if (barberId.HasValue)
        {
            query = query.Where(s => s.BarberId == barberId.Value);
        }

        if (filialId.HasValue)
        {
            query = query.Where(s => s.FilialId == filialId.Value);
        }

        return await query.OrderBy(s => s.StartTime).ToListAsync();
    }

    public async Task<int> CountInRangeAsync(DateTime from, DateTime to, string? status = null, int? barberId = null, int? filialId = null)
    {
        var query = _appDbContext.Schedulings.Where(s => s.StartTime >= from && s.StartTime < to);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(s => s.Status == status);
        }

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

    public async Task<bool> HasBarberConflictAsync(int barberId, DateTime startTime, DateTime endTime, int? excludeId)
    {
        var query = _appDbContext.Schedulings.Where(s =>
            s.BarberId == barberId &&
            s.Status != "Cancelled" &&
            s.StartTime < endTime &&
            startTime < s.EndTime);

        if (excludeId.HasValue)
        {
            query = query.Where(s => s.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<bool> HasClientConflictAsync(int clientId, DateTime startTime, DateTime endTime, int? excludeId)
    {
        var query = _appDbContext.Schedulings.Where(s =>
            s.ClientId == clientId &&
            s.Status != "Cancelled" &&
            s.StartTime < endTime &&
            startTime < s.EndTime);

        if (excludeId.HasValue)
        {
            query = query.Where(s => s.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task AddAsync(BarberSaaS.Domain.scheduling.scheduling scheduling)
    {
        await _appDbContext.Schedulings.AddAsync(scheduling);
    }

    public void DeleteByIdAsync(int id)
    {
        var scheduling = _appDbContext.Schedulings.Find(id);
        if (scheduling != null)
        {
            _appDbContext.Schedulings.Remove(scheduling);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _appDbContext.SaveChangesAsync();
    }
}
