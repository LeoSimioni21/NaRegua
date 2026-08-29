using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class AssinaturaRepository : IAssinaturaRepository
{
    private readonly AppDbContext _appDbContext;

    public AssinaturaRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<BarberSaaS.Domain.Assinaturas.Assinatura?> GetAtivaByClientIdAsync(int clientId)
    {
        return await _appDbContext.Assinaturas
            .Include(a => a.Plano)
            .Where(a => a.ClientId == clientId && a.Status == "Active")
            .OrderByDescending(a => a.StartDate)
            .FirstOrDefaultAsync();
    }

    public async Task<BarberSaaS.Domain.Assinaturas.Assinatura?> GetByIdAsync(int id)
    {
        return await _appDbContext.Assinaturas
            .Include(a => a.Plano)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<int> CountSchedulingsNoCicloAsync(int assinaturaId, DateTime inicio, DateTime fim)
    {
        return await _appDbContext.Schedulings
            .Where(s => s.AssinaturaId == assinaturaId
                && s.Status != "Cancelled"
                && s.StartTime >= inicio
                && s.StartTime < fim)
            .CountAsync();
    }
}
