using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.ServiceOffer;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class ServiceOfferRepository : IServiceOfferRepository
{
    private readonly AppDbContext _appDbContext;

    public ServiceOfferRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<List<BarberSaaS.Domain.Court.ServiceOffer>> GetAllAsync(int filialId)
    {
        return await _appDbContext.ServiceOffers
            .Where(s => s.FilialId == filialId)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<BarberSaaS.Domain.Court.ServiceOffer?> GetByIdAsync(int id)
    {
        return await _appDbContext.ServiceOffers
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddAsync(BarberSaaS.Domain.Court.ServiceOffer service)
    {
        await _appDbContext.ServiceOffers.AddAsync(service);
    }

    public void DeleteByIdAsync(int id)
    {
        var service = _appDbContext.ServiceOffers.Find(id);
        if (service != null)
        {
            _appDbContext.ServiceOffers.Remove(service);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _appDbContext.SaveChangesAsync();
    }
}
