using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class FilialRepository : IFilialRepository
{
    private readonly AppDbContext _appDbContext;

    public FilialRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<List<BarberSaaS.Domain.Filiais.Filial>> GetAllActiveAsync()
    {
        return await _appDbContext.Filiais
            .Where(f => f.IsActive)
            .OrderBy(f => f.Name)
            .ToListAsync();
    }

    public async Task<BarberSaaS.Domain.Filiais.Filial?> GetByIdAsync(int id)
    {
        return await _appDbContext.Filiais
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<BarberSaaS.Domain.Filiais.Filial?> GetByIdWithDetailsAsync(int id)
    {
        return await _appDbContext.Filiais
            .Include(f => f.ServiceOffers)
            .Include(f => f.Barbers)
            .Include(f => f.Produtos)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task AddAsync(BarberSaaS.Domain.Filiais.Filial filial)
    {
        await _appDbContext.Filiais.AddAsync(filial);
    }

    public async Task<List<BarberSaaS.Domain.Filiais.Filial>> GetOwnedByAdminAsync(int ownerId)
    {
        return await _appDbContext.Filiais
            .Where(f => f.OwnerId == ownerId)
            .OrderBy(f => f.Name)
            .ToListAsync();
    }

    public async Task<(BarberSaaS.Domain.Filiais.Filial Filial, BarberSaaS.Domain.User.User Admin)> RegistrarComAdminAsync(
        BarberSaaS.Domain.Filiais.Filial filial, BarberSaaS.Domain.User.User admin)
    {
        await using var transaction = await _appDbContext.Database.BeginTransactionAsync();
        try
        {
            // Ordem importa: Filial.OwnerId é obrigatório (NOT NULL), então o Admin precisa
            // existir (com Id gerado) antes da Filial poder ser inserida. User.FilialId é
            // nullable, por isso pode ficar em aberto até a Filial nascer.
            await _appDbContext.Users.AddAsync(admin);
            await _appDbContext.SaveChangesAsync();

            filial.OwnerId = admin.Id;
            await _appDbContext.Filiais.AddAsync(filial);
            await _appDbContext.SaveChangesAsync();

            admin.FilialId = filial.Id;
            await _appDbContext.SaveChangesAsync();

            await transaction.CommitAsync();
            return (filial, admin);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task SaveChangesAsync()
    {
        await _appDbContext.SaveChangesAsync();
    }
}
