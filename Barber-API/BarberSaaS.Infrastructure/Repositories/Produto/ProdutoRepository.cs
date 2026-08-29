using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.Produto;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _appDbContext;

    public ProdutoRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<List<BarberSaaS.Domain.Produtos.Produto>> GetAllAsync(int filialId)
    {
        return await _appDbContext.Produtos
            .Where(p => p.FilialId == filialId)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<BarberSaaS.Domain.Produtos.Produto?> GetByIdAsync(int id)
    {
        return await _appDbContext.Produtos.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(BarberSaaS.Domain.Produtos.Produto produto)
    {
        await _appDbContext.Produtos.AddAsync(produto);
    }

    public void DeleteByIdAsync(int id)
    {
        var produto = _appDbContext.Produtos.Find(id);
        if (produto != null)
        {
            _appDbContext.Produtos.Remove(produto);
        }
    }

    public Task SaveChangesAsync() => _appDbContext.SaveChangesAsync();
}
