using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Pagamento;

// Status possíveis vindos do Mercado Pago pra uma assinatura recorrente (Preapproval):
// "pending" (aguardando 1ª cobrança), "authorized" (ativa), "paused", "cancelled".
public record PreapprovalResult(string PreapprovalId, string Status);

// Status possíveis de um pagamento avulso: "approved", "pending", "in_process", "rejected".
public record PagamentoResult(string PaymentId, string Status, string? PreapprovalId);

// Abstrai a API de Assinaturas Recorrentes (Preapproval) do Mercado Pago. Implementado via
// HttpClient puro (não o SDK oficial) em BarberSaaS.Infrastructure/Pagamentos — ver o
// comentário lá para o motivo. Toda lógica de negócio programa contra esta interface, nunca
// contra o gateway concreto, pra poder ser 100% testada com um fake/mock (nunca bate na
// rede de verdade em teste automatizado).
public interface IMercadoPagoGateway
{
    // `cardToken` vem do MP.js (tokenização no navegador) — o backend nunca recebe o
    // número do cartão. `externalReference` é usado pra correlacionar a notificação do
    // webhook de volta com a nossa AssinaturaFilial (ex: "filial-12").
    Task<PreapprovalResult> CriarAssinaturaAsync(
        string cardToken,
        string payerEmail,
        decimal valorMensal,
        string motivo,
        string externalReference);

    Task CancelarAssinaturaAsync(string preapprovalId);

    // Releitura de verdade do recurso no Mercado Pago — usado pelo webhook, que nunca deve
    // confiar no payload da notificação em si (só no `id` que ela carrega).
    Task<PreapprovalResult> BuscarAssinaturaAsync(string preapprovalId);

    Task<PagamentoResult> BuscarPagamentoAsync(string paymentId);
}
