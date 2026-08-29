using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Assinatura;

// Assinatura da FILIAL com o SasBarber (Plano Completo/Básico) — não confundir com
// IAssinaturaRepository, que é a assinatura de corte do Cliente numa barbearia.
public interface IAssinaturaFilialRepository
{
    Task<List<BarberSaaS.Domain.Planos.PlanoSaas>> GetPlanosAtivosAsync();

    Task<BarberSaaS.Domain.Planos.PlanoSaas?> GetPlanoByIdAsync(int id);

    // Uma Filial tem no máximo uma assinatura SaaS (índice único em FilialId).
    Task<BarberSaaS.Domain.Assinaturas.AssinaturaFilial?> GetByFilialIdAsync(int filialId);

    Task<BarberSaaS.Domain.Assinaturas.AssinaturaFilial?> GetByPreapprovalIdAsync(string preapprovalId);

    Task AddAsync(BarberSaaS.Domain.Assinaturas.AssinaturaFilial assinatura);

    // Cartão tokenizado (nunca o número em si) do dono da Filial — reaproveita a mesma
    // tabela CartaoCredito já usada pela assinatura de corte do Cliente.
    Task<BarberSaaS.Domain.Pagamentos.CartaoCredito> SalvarCartaoAsync(int userId, string mercadoPagoCardId, string bandeira, string ultimosDigitos);

    Task SaveChangesAsync();
}
