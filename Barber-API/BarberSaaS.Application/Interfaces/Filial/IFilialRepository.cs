using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Filial;

public interface IFilialRepository
{
    Task<List<BarberSaaS.Domain.Filiais.Filial>> GetAllActiveAsync();
    Task<BarberSaaS.Domain.Filiais.Filial?> GetByIdAsync(int id);

    // Inclui ServiceOffers e Barbers (para montar o detalhe público da barbearia).
    Task<BarberSaaS.Domain.Filiais.Filial?> GetByIdWithDetailsAsync(int id);

    Task AddAsync(BarberSaaS.Domain.Filiais.Filial filial);

    // Todas as Filiais de que esse usuário é dono (um Admin pode ter várias).
    Task<List<BarberSaaS.Domain.Filiais.Filial>> GetOwnedByAdminAsync(int ownerId);

    // Cria a Filial e o Admin dono dela numa única transação — ou os dois persistem, ou nenhum.
    Task<(BarberSaaS.Domain.Filiais.Filial Filial, BarberSaaS.Domain.User.User Admin)> RegistrarComAdminAsync(
        BarberSaaS.Domain.Filiais.Filial filial, BarberSaaS.Domain.User.User admin);

    Task SaveChangesAsync();
}
