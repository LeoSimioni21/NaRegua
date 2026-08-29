using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _appDbContext;

    public UserRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<BarberSaaS.Domain.User.User?> GetByEmailAsync(string email)
    {
        // Include(Filial): usado no login pra saber de cara se o Admin é do Plano
        // Completo (Interna) ou Básico (Externa), sem precisar de outra chamada.
        return await _appDbContext.Users
            .Include(u => u.Filial)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<BarberSaaS.Domain.User.User?> GetByIdAsync(int id)
    {
        return await _appDbContext.Users
            .Include(u => u.Filial)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<BarberSaaS.Domain.User.User>> GetAllAsync(string? role, int? filialId = null)
    {
        var query = _appDbContext.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(u => u.Role == role);
        }

        if (filialId.HasValue)
        {
            query = query.Where(u => u.FilialId == filialId.Value);
        }

        return await query.OrderBy(u => u.Name).ToListAsync();
    }

    public async Task AddAsync(BarberSaaS.Domain.User.User user)
    {
        await _appDbContext.Users.AddAsync(user);
    }

    public void DeleteByIdAsync(int id)
    {
        var user = _appDbContext.Users.Find(id);
        if (user != null)
        {
            _appDbContext.Users.Remove(user);
        }
    }
    public async Task SaveChangesAsync()
    {
        await _appDbContext.SaveChangesAsync();
    }
}