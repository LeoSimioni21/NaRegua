using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Domain.Assinaturas;
using BarberSaaS.Domain.Pagamentos;
using BarberSaaS.Infrastructure.Data;

namespace BarberSaaS.Infrastructure.Repositories;

public class AssinaturaFilialRepository : IAssinaturaFilialRepository
{
    private readonly AppDbContext _context;

    public AssinaturaFilialRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<BarberSaaS.Domain.Planos.PlanoSaas>> GetPlanosAtivosAsync()
    {
        return await _context.PlanosSaas
            .Where(p => p.IsActive)
            .OrderBy(p => p.Price)
            .ToListAsync();
    }

    public async Task<BarberSaaS.Domain.Planos.PlanoSaas?> GetPlanoByIdAsync(int id)
    {
        return await _context.PlanosSaas.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<AssinaturaFilial?> GetByFilialIdAsync(int filialId)
    {
        return await _context.AssinaturasFiliais
            .Include(a => a.PlanoSaas)
            .Include(a => a.CartaoCredito)
            .Include(a => a.Filial)
            .FirstOrDefaultAsync(a => a.FilialId == filialId);
    }

    public async Task<AssinaturaFilial?> GetByPreapprovalIdAsync(string preapprovalId)
    {
        return await _context.AssinaturasFiliais
            .Include(a => a.PlanoSaas)
            .Include(a => a.Filial)
            .FirstOrDefaultAsync(a => a.MercadoPagoPreapprovalId == preapprovalId);
    }

    public async Task AddAsync(AssinaturaFilial assinatura)
    {
        await _context.AssinaturasFiliais.AddAsync(assinatura);
    }

    public async Task<CartaoCredito> SalvarCartaoAsync(int userId, string mercadoPagoCardId, string bandeira, string ultimosDigitos)
    {
        var cartao = new CartaoCredito
        {
            UserId = userId,
            MercadoPagoCardId = mercadoPagoCardId,
            Bandeira = bandeira,
            UltimosDigitos = ultimosDigitos,
            IsDefault = true,
        };

        await _context.CartoesCredito.AddAsync(cartao);
        return cartao;
    }

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
