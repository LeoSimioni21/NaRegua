using System;
using System.Threading.Tasks;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Pagamento;
using BarberSaaS.Domain.Assinaturas;

namespace BarberSaaS.Application.AssinaturasFiliais;

public interface IAssinaturaFilialFactory
{
    // Registra o cartão e cria a AssinaturaFilial a partir de um resultado JÁ COBRADO no
    // Mercado Pago — quem chama é responsável por ter chamado IMercadoPagoGateway antes
    // (a cobrança precisa acontecer antes da Filial existir, pra nunca criar barbearia sem
    // pagamento pedido; ver RegistrarFilialCommandHandler/AdicionarFilialCommandHandler).
    Task<AssinaturaFilial> CriarAsync(int filialId, int planoSaasId, int payerUserId, string bandeira, string ultimosDigitos, PreapprovalResult resultado);
}

public class AssinaturaFilialFactory : IAssinaturaFilialFactory
{
    private readonly IAssinaturaFilialRepository _repository;

    public AssinaturaFilialFactory(IAssinaturaFilialRepository repository)
    {
        _repository = repository;
    }

    public async Task<AssinaturaFilial> CriarAsync(int filialId, int planoSaasId, int payerUserId, string bandeira, string ultimosDigitos, PreapprovalResult resultado)
    {
        var cartao = await _repository.SalvarCartaoAsync(payerUserId, resultado.PreapprovalId, bandeira, ultimosDigitos);

        var autorizada = resultado.Status == "authorized";
        var assinatura = new AssinaturaFilial
        {
            FilialId = filialId,
            PlanoSaasId = planoSaasId,
            CartaoCredito = cartao,
            Status = autorizada ? "Active" : "PendingPayment",
            StartDate = DateTime.Now,
            NextBillingDate = autorizada ? DateTime.Now.AddMonths(1) : null,
            MercadoPagoPreapprovalId = resultado.PreapprovalId,
        };

        await _repository.AddAsync(assinatura);
        await _repository.SaveChangesAsync();

        return assinatura;
    }
}
