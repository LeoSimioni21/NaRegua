using System;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Assinatura;

public interface IAssinaturaRepository
{
    // Assinatura ativa do cliente, com o Plano já carregado. Assume no máximo uma
    // assinatura ativa por cliente por vez.
    Task<BarberSaaS.Domain.Assinaturas.Assinatura?> GetAtivaByClientIdAsync(int clientId);

    Task<BarberSaaS.Domain.Assinaturas.Assinatura?> GetByIdAsync(int id);

    // Quantos agendamentos não cancelados já consumiram essa assinatura dentro do
    // intervalo [inicio, fim) — usado pra saber quanto do ciclo atual já foi usado.
    Task<int> CountSchedulingsNoCicloAsync(int assinaturaId, DateTime inicio, DateTime fim);
}
