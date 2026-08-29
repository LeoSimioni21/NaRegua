using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class FilialEventoRepository : IFilialEventoRepository
{
    private readonly AppDbContext _appDbContext;

    public FilialEventoRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task AddAsync(BarberSaaS.Domain.Filiais.FilialEvento evento)
    {
        await _appDbContext.FilialEventos.AddAsync(evento);
    }

    public async Task SaveChangesAsync()
    {
        await _appDbContext.SaveChangesAsync();
    }

    public async Task<int> CountAsync(int filialId, string tipoEvento, DateTime desde)
    {
        return await _appDbContext.FilialEventos
            .CountAsync(e => e.FilialId == filialId && e.TipoEvento == tipoEvento && e.CreatedAt >= desde);
    }

    public async Task<Dictionary<DateTime, int>> SerieDiariaAsync(int filialId, string tipoEvento, DateTime desde)
    {
        var datas = await _appDbContext.FilialEventos
            .Where(e => e.FilialId == filialId && e.TipoEvento == tipoEvento && e.CreatedAt >= desde)
            .Select(e => e.CreatedAt.Date)
            .ToListAsync();

        return datas.GroupBy(d => d).ToDictionary(g => g.Key, g => g.Count());
    }

    public async Task<double> MediaVisualizacoesOutrasFiliaisAsync(int filialIdExcluir, DateTime desde)
    {
        var idsOutrasFiliais = await _appDbContext.Filiais
            .Where(f => f.IsActive && f.Id != filialIdExcluir)
            .Select(f => f.Id)
            .ToListAsync();

        if (idsOutrasFiliais.Count == 0)
        {
            return 0;
        }

        var totalVisualizacoes = await _appDbContext.FilialEventos
            .CountAsync(e => idsOutrasFiliais.Contains(e.FilialId) && e.TipoEvento == "Visualizacao" && e.CreatedAt >= desde);

        return (double)totalVisualizacoes / idsOutrasFiliais.Count;
    }

    public async Task<int> ContarAgendamentosCriadosAsync(int filialId, DateTime desde)
    {
        return await _appDbContext.Schedulings
            .CountAsync(s => s.FilialId == filialId && s.CreatedAt >= desde);
    }

    public async Task<int> ContarFiliaisInternasAtivasAsync(int filialIdExcluir)
    {
        return await _appDbContext.Filiais
            .CountAsync(f => f.IsActive && f.IntegrationType == "Interna" && f.Id != filialIdExcluir);
    }

    public async Task<double?> TaxaConversaoInternaAsync(DateTime desde)
    {
        var idsFiliaisInternas = await _appDbContext.Filiais
            .Where(f => f.IsActive && f.IntegrationType == "Interna")
            .Select(f => f.Id)
            .ToListAsync();

        if (idsFiliaisInternas.Count == 0)
        {
            return null;
        }

        var visualizacoes = await _appDbContext.FilialEventos
            .CountAsync(e => idsFiliaisInternas.Contains(e.FilialId) && e.TipoEvento == "Visualizacao" && e.CreatedAt >= desde);

        if (visualizacoes == 0)
        {
            return null;
        }

        var agendamentos = await _appDbContext.Schedulings
            .CountAsync(s => s.FilialId.HasValue && idsFiliaisInternas.Contains(s.FilialId.Value) && s.CreatedAt >= desde);

        return (double)agendamentos / visualizacoes;
    }
}
