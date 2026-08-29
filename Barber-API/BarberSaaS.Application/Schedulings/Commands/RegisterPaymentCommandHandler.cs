using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;
using BarberSaaS.Application.Interfaces.Scheduling;

namespace BarberSaaS.Application.Schedulings.Commands;

public class RegisterPaymentCommandHandler : IRequestHandler<RegisterPaymentCommand, SchedulingResponse>
{
    private static readonly string[] MetodosValidos = ["Dinheiro", "Cartao", "Pix"];

    private readonly ISchedulingRepository _schedulingRepository;

    public RegisterPaymentCommandHandler(ISchedulingRepository schedulingRepository)
    {
        _schedulingRepository = schedulingRepository;
    }

    public async Task<SchedulingResponse> Handle(RegisterPaymentCommand command, CancellationToken cancellationToken)
    {
        if (!MetodosValidos.Contains(command.PaymentMethod))
        {
            throw new BusinessException("Forma de pagamento inválida.");
        }

        var scheduling = await _schedulingRepository.GetByIdAsync(command.Id);
        if (scheduling == null)
        {
            throw new BusinessException("Agendamento não encontrado na base de dados");
        }

        if (scheduling.Status == "Cancelled")
        {
            throw new BusinessException("Não é possível registrar pagamento de um agendamento cancelado.");
        }

        if (scheduling.PaymentStatus == "Paid")
        {
            throw new BusinessException("Este agendamento já está marcado como pago.");
        }

        scheduling.PaymentStatus = "Paid";
        scheduling.PaymentMethod = command.PaymentMethod;
        scheduling.PaidAt = DateTime.Now;

        await _schedulingRepository.SaveChangesAsync();

        return SchedulingMapper.ToResponse(scheduling);
    }
}
