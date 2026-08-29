using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.Plano;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class PlanoRepository : IPlanoRepository
{
    private readonly AppDbContext _appDbContext;

    public PlanoRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<List<BarberSaaS.Domain.Planos.Plano>> GetAllAsync()
    {
        return await _appDbContext.Planos
            .OrderBy(p => p.Price)
            .ToListAsync();
    }

    public async Task<BarberSaaS.Domain.Planos.Plano?> GetByIdAsync(int id)
    {
        return await _appDbContext.Planos.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(BarberSaaS.Domain.Planos.Plano plano)
    {
        await _appDbContext.Planos.AddAsync(plano);
    }

    public void DeleteByIdAsync(int id)
    {
        var plano = _appDbContext.Planos.Find(id);
        if (plano != null)
        {
            _appDbContext.Planos.Remove(plano);
        }
    }

    public Task SaveChangesAsync() => _appDbContext.SaveChangesAsync();
}
