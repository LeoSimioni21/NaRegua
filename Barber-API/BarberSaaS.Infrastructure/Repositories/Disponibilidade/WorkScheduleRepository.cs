using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.Disponibilidade;
using BarberSaaS.Domain.Disponibilidade;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class WorkScheduleRepository : IWorkScheduleRepository
{
    private readonly AppDbContext _appDbContext;

    public WorkScheduleRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<HorarioTrabalho?> GetHorarioAsync(int barberId, DayOfWeek diaDaSemana)
    {
        return await _appDbContext.HorariosTrabalho
            .FirstOrDefaultAsync(h => h.BarberId == barberId && h.DiaDaSemana == diaDaSemana);
    }

    public async Task<bool> TemFolgaAsync(int barberId, DateTime data)
    {
        return await _appDbContext.Folgas
            .AnyAsync(f => f.BarberId == barberId && f.Data.Date == data.Date);
    }

    public async Task<List<HorarioTrabalho>> ListHorariosAsync(int barberId)
    {
        return await _appDbContext.HorariosTrabalho
            .Where(h => h.BarberId == barberId)
            .OrderBy(h => h.DiaDaSemana)
            .ToListAsync();
    }

    public async Task ReplaceHorariosAsync(int barberId, List<HorarioTrabalho> novosHorarios)
    {
        var existentes = await _appDbContext.HorariosTrabalho
            .Where(h => h.BarberId == barberId)
            .ToListAsync();

        _appDbContext.HorariosTrabalho.RemoveRange(existentes);
        await _appDbContext.HorariosTrabalho.AddRangeAsync(novosHorarios);
    }

    public async Task<List<Folga>> ListFolgasAsync(int barberId)
    {
        return await _appDbContext.Folgas
            .Where(f => f.BarberId == barberId)
            .OrderBy(f => f.Data)
            .ToListAsync();
    }

    public async Task AddFolgaAsync(Folga folga)
    {
        await _appDbContext.Folgas.AddAsync(folga);
    }

    public async Task<Folga?> GetFolgaByIdAsync(int id)
    {
        return await _appDbContext.Folgas.FindAsync(id);
    }

    public void RemoveFolga(Folga folga)
    {
        _appDbContext.Folgas.Remove(folga);
    }

    public async Task SaveChangesAsync()
    {
        await _appDbContext.SaveChangesAsync();
    }
}
