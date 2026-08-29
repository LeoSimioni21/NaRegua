using System.Collections.Generic;
using System.Threading.Tasks;
using BarberSaaS.Application.Interfaces.Pagamento;

namespace BarberSaaS.Tests.AssinaturasFiliais;

// Test double do gateway — nenhum teste de handler bate na rede de verdade. Comportamento
// controlável por teste via as propriedades públicas.
public class FakeMercadoPagoGateway : IMercadoPagoGateway
{
    public int ChamadasCriarAssinatura { get; private set; }
    public int ChamadasCancelar { get; private set; }
    public List<string> PreapprovalsCancelados { get; } = new();

    public string PreapprovalIdRetornado { get; set; } = "preapproval-fake-1";
    public string StatusRetornadoAoCriar { get; set; } = "pending";
    public string StatusRetornadoAoBuscarAssinatura { get; set; } = "authorized";
    public PagamentoResult? PagamentoRetornado { get; set; }

    public Task<PreapprovalResult> CriarAssinaturaAsync(string cardToken, string payerEmail, decimal valorMensal, string motivo, string externalReference)
    {
        ChamadasCriarAssinatura++;
        return Task.FromResult(new PreapprovalResult(PreapprovalIdRetornado, StatusRetornadoAoCriar));
    }

    public Task CancelarAssinaturaAsync(string preapprovalId)
    {
        ChamadasCancelar++;
        PreapprovalsCancelados.Add(preapprovalId);
        return Task.CompletedTask;
    }

    public Task<PreapprovalResult> BuscarAssinaturaAsync(string preapprovalId) =>
        Task.FromResult(new PreapprovalResult(preapprovalId, StatusRetornadoAoBuscarAssinatura));

    public Task<PagamentoResult> BuscarPagamentoAsync(string paymentId) =>
        Task.FromResult(PagamentoRetornado ?? new PagamentoResult(paymentId, "approved", PreapprovalIdRetornado));
}
