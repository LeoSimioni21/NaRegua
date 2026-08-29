using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Produto;

public interface IProdutoRepository
{
    Task<List<BarberSaaS.Domain.Produtos.Produto>> GetAllAsync(int filialId);
    Task<BarberSaaS.Domain.Produtos.Produto?> GetByIdAsync(int id);
    Task AddAsync(BarberSaaS.Domain.Produtos.Produto produto);
    void DeleteByIdAsync(int id);

    Task SaveChangesAsync();
}
