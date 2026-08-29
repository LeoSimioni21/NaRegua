using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Pagamento;

namespace BarberSaaS.Application.AssinaturasFiliais.Commands;

public class ProcessarWebhookMercadoPagoCommandHandler : IRequestHandler<ProcessarWebhookMercadoPagoCommand>
{
    private readonly IAssinaturaFilialRepository _repository;
    private readonly IMercadoPagoGateway _gateway;

    public ProcessarWebhookMercadoPagoCommandHandler(IAssinaturaFilialRepository repository, IMercadoPagoGateway gateway)
    {
        _repository = repository;
        _gateway = gateway;
    }

    public async Task Handle(ProcessarWebhookMercadoPagoCommand command, CancellationToken cancellationToken)
    {
        // "preapproval" (algumas contas recebem como "subscription_preapproval") é o tópico
        // da própria assinatura recorrente; qualquer outro tipo (ex: "payment") é tratado
        // como uma cobrança avulsa dentro dela.
        if (command.Type.Contains("preapproval", StringComparison.OrdinalIgnoreCase))
        {
            var resultado = await _gateway.BuscarAssinaturaAsync(command.ResourceId);
            await AtualizarPorPreapprovalAsync(resultado.PreapprovalId, resultado.Status);
            return;
        }

        var pagamento = await _gateway.BuscarPagamentoAsync(command.ResourceId);
        if (pagamento.PreapprovalId == null)
        {
            // Pagamento sem vínculo com nenhuma assinatura recorrente nossa — nada a fazer.
            return;
        }

        var statusAssinatura = pagamento.Status == "approved" ? "authorized" : "pending";
        await AtualizarPorPreapprovalAsync(pagamento.PreapprovalId, statusAssinatura);
    }

    private async Task AtualizarPorPreapprovalAsync(string preapprovalId, string statusMercadoPago)
    {
        var assinatura = await _repository.GetByPreapprovalIdAsync(preapprovalId);
        if (assinatura == null)
        {
            // Notificação de uma assinatura que não é nossa (ou já foi limpa) — ignora.
            return;
        }

        // Uma vez cancelada por nós (ver CancelarAssinaturaSaasCommandHandler), uma
        // notificação atrasada do Mercado Pago nunca deve reabrir a assinatura sozinha.
        if (assinatura.Status == "Cancelled")
        {
            return;
        }

        assinatura.Status = MapearStatus(statusMercadoPago);

        if (assinatura.Status == "Active")
        {
            assinatura.Filial.IntegrationType = assinatura.PlanoSaas.IntegrationType;
            assinatura.NextBillingDate = DateTime.Now.AddMonths(1);
        }

        await _repository.SaveChangesAsync();
    }

    private static string MapearStatus(string statusMercadoPago) => statusMercadoPago switch
    {
        "authorized" => "Active",
        "cancelled" => "Cancelled",
        "paused" => "PastDue",
        _ => "PendingPayment",
    };
}
