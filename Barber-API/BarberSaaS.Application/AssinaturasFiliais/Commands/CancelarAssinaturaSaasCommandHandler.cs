using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Pagamento;

namespace BarberSaaS.Application.AssinaturasFiliais.Commands;

public class CancelarAssinaturaSaasCommandHandler : IRequestHandler<CancelarAssinaturaSaasCommand>
{
    private readonly IAssinaturaFilialRepository _repository;
    private readonly IMercadoPagoGateway _gateway;

    public CancelarAssinaturaSaasCommandHandler(IAssinaturaFilialRepository repository, IMercadoPagoGateway gateway)
    {
        _repository = repository;
        _gateway = gateway;
    }

    public async Task Handle(CancelarAssinaturaSaasCommand command, CancellationToken cancellationToken)
    {
        var assinatura = await _repository.GetByFilialIdAsync(command.FilialId);
        if (assinatura == null || assinatura.Status == "Cancelled")
        {
            throw new BusinessException("Nenhuma assinatura ativa para cancelar.");
        }

        if (assinatura.MercadoPagoPreapprovalId != null)
        {
            await _gateway.CancelarAssinaturaAsync(assinatura.MercadoPagoPreapprovalId);
        }

        assinatura.Status = "Cancelled";
        assinatura.CancelledAt = DateTime.Now;

        // Cancelamento é imediato — perde o acesso ao que o plano liberava na hora, sem
        // manter até o fim do ciclo já pago (decisão de produto pra v1, mais simples de
        // implementar e testar agora).
        assinatura.Filial.IntegrationType = "Externa";

        await _repository.SaveChangesAsync();
    }
}
