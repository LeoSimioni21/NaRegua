using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Plano;

// Plano de corte que o Cliente final assina (ex: "Corte Ilimitado Mensal") — não confundir
// com PlanoSaas (Filial → SasBarber). Hoje é um catálogo GLOBAL, compartilhado por todas as
// barbearias (o schema não tem FilialId aqui) — qualquer Admin autenticado pode gerenciar,
// refletindo o desenho de dados já existente. Se isso um dia precisar ser um catálogo por
// barbearia, é uma migration nova pra adicionar FilialId, não algo decidido por esta API.
public interface IPlanoRepository
{
    Task<List<BarberSaaS.Domain.Planos.Plano>> GetAllAsync();
    Task<BarberSaaS.Domain.Planos.Plano?> GetByIdAsync(int id);
    Task AddAsync(BarberSaaS.Domain.Planos.Plano plano);
    void DeleteByIdAsync(int id);

    Task SaveChangesAsync();
}
