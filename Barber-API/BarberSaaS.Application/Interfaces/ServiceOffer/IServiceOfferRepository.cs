using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.ServiceOffer;

public interface IServiceOfferRepository
{
    Task<List<BarberSaaS.Domain.Court.ServiceOffer>> GetAllAsync(int filialId);
    Task<BarberSaaS.Domain.Court.ServiceOffer?> GetByIdAsync(int id);
    Task AddAsync(BarberSaaS.Domain.Court.ServiceOffer service);
    void DeleteByIdAsync(int id);

    Task SaveChangesAsync();
}
