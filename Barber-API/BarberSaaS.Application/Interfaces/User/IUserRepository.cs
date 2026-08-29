using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.User;

public interface IUserRepository
{
    // usando o caminho completo do tipo para o C# saber que é a CLASSE do domínio, não o namespace da pasta:
    Task<BarberSaaS.Domain.User.User?> GetByEmailAsync(string email);
    Task<BarberSaaS.Domain.User.User?> GetByIdAsync(int id);
    Task<List<BarberSaaS.Domain.User.User>> GetAllAsync(string? role, int? filialId = null);
    Task AddAsync(BarberSaaS.Domain.User.User user);
    void DeleteByIdAsync(int id);

    Task SaveChangesAsync();
}