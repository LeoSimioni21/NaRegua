using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.AssinaturasFiliais.DTOs;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Pagamento;
using BarberSaaS.Application.Validacao;
using BarberSaaS.Domain.Assinaturas;

namespace BarberSaaS.Application.AssinaturasFiliais.Commands;

public class AssinarPlanoSaasCommandHandler : IRequestHandler<AssinarPlanoSaasCommand, AssinaturaFilialResponse>
{
    private readonly IAssinaturaFilialRepository _repository;
    private readonly IMercadoPagoGateway _gateway;

    public AssinarPlanoSaasCommandHandler(IAssinaturaFilialRepository repository, IMercadoPagoGateway gateway)
    {
        _repository = repository;
        _gateway = gateway;
    }

    public async Task<AssinaturaFilialResponse> Handle(AssinarPlanoSaasCommand command, CancellationToken cancellationToken)
    {
        var plano = await _repository.GetPlanoByIdAsync(command.Request.PlanoSaasId);
        if (plano == null || !plano.IsActive)
        {
            throw new BusinessException("Plano não encontrado ou inativo.");
        }

        CampoValidator.ValidarIntegrationType(plano.IntegrationType);

        var existente = await _repository.GetByFilialIdAsync(command.FilialId);

        // Já tem uma assinatura recorrente rodando no Mercado Pago (ativa ou aguardando
        // 1ª cobrança) — cancela lá antes de criar a nova, senão o dono ficaria pagando
        // duas assinaturas em paralelo.
        if (existente != null
            && existente.MercadoPagoPreapprovalId != null
            && (existente.Status == "Active" || existente.Status == "PendingPayment"))
        {
            await _gateway.CancelarAssinaturaAsync(existente.MercadoPagoPreapprovalId);
        }

        var resultado = await _gateway.CriarAssinaturaAsync(
            command.Request.CardToken,
            command.PayerEmail,
            plano.Price,
            motivo: $"SasBarber - {plano.Nome}",
            externalReference: $"filial-{command.FilialId}");

        var cartao = await _repository.SalvarCartaoAsync(
            command.PayerUserId,
            resultado.PreapprovalId,
            command.Request.Bandeira,
            command.Request.UltimosDigitos);

        if (existente == null)
        {
            existente = new AssinaturaFilial { FilialId = command.FilialId };
            await _repository.AddAsync(existente);
        }

        existente.PlanoSaasId = plano.Id;
        existente.CartaoCredito = cartao; // navegação: EF resolve o FK ao salvar, mesmo com cartao.Id ainda 0 aqui.
        existente.MercadoPagoPreapprovalId = resultado.PreapprovalId;
        existente.StartDate = DateTime.Now;
        existente.NextBillingDate = DateTime.Now.AddMonths(1);
        existente.CancelledAt = null;

        // Nunca libera o plano antes do pagamento ser confirmado de verdade — só o
        // webhook (que releu o recurso direto na API do Mercado Pago) vira "Active".
        existente.Status = "PendingPayment";

        await _repository.SaveChangesAsync();

        var planoResponse = new PlanoSaasResponse(plano.Id, plano.Nome, plano.Descricao, plano.Price, plano.BillingCycle, plano.IntegrationType);
        return new AssinaturaFilialResponse(existente.Id, existente.Status, planoResponse, existente.StartDate, existente.NextBillingDate, existente.CancelledAt);
    }
}
