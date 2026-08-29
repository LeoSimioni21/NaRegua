using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Assinaturas;
using BarberSaaS.Application.Schedulings.DTOs;
using BarberSaaS.Application.Interfaces.Scheduling;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Interfaces.ServiceOffer;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Disponibilidade;

namespace BarberSaaS.Application.Schedulings.Commands;

public class CreateSchedulingCommandHandler : IRequestHandler<CreateSchedulingCommand, SchedulingResponse>
{
    private readonly ISchedulingRepository _schedulingRepository;
    private readonly IUserRepository _userRepository;
    private readonly IServiceOfferRepository _serviceOfferRepository;
    private readonly IAssinaturaRepository _assinaturaRepository;
    private readonly IWorkScheduleRepository _workScheduleRepository;

    public CreateSchedulingCommandHandler(
        ISchedulingRepository schedulingRepository,
        IUserRepository userRepository,
        IServiceOfferRepository serviceOfferRepository,
        IAssinaturaRepository assinaturaRepository,
        IWorkScheduleRepository workScheduleRepository)
    {
        _schedulingRepository = schedulingRepository;
        _userRepository = userRepository;
        _serviceOfferRepository = serviceOfferRepository;
        _assinaturaRepository = assinaturaRepository;
        _workScheduleRepository = workScheduleRepository;
    }

    public async Task<SchedulingResponse> Handle(CreateSchedulingCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var client = await _userRepository.GetByIdAsync(request.ClientId);
        if (client == null || client.Role != "Client")
        {
            throw new BusinessException("Cliente inválido.");
        }

        var barber = await _userRepository.GetByIdAsync(request.BarberId);
        if (barber == null || barber.Role != "Barber")
        {
            throw new BusinessException("Profissional inválido.");
        }

        var service = await _serviceOfferRepository.GetByIdAsync(request.ServiceOfferId);
        if (service == null || !service.IsActive)
        {
            throw new BusinessException("Serviço inválido ou inativo.");
        }

        // Isolamento entre barbearias: barbeiro e serviço precisam pertencer à filial informada.
        if (request.FilialId == null || barber.FilialId != request.FilialId)
        {
            throw new BusinessException($"{barber.Name} não pertence a esta filial.");
        }

        if (service.FilialId != request.FilialId.Value)
        {
            throw new BusinessException("Este serviço não pertence a esta filial.");
        }

        if (request.StartTime < DateTime.Now)
        {
            throw new BusinessException("Não é possível agendar num horário que já passou.");
        }

        var endTime = request.StartTime.AddMinutes(service.DurationInMinutes);

        // Mesma validação de expediente/folga que /availability já aplica pra sugerir
        // horários — sem isso, quem chama POST /api/schedulings direto (sem passar pelo
        // endpoint de sugestão) conseguia marcar fora do expediente ou num dia de folga.
        if (await _workScheduleRepository.TemFolgaAsync(barber.Id, request.StartTime.Date))
        {
            throw new BusinessException($"{barber.Name} está de folga nesse dia.");
        }

        var horario = await _workScheduleRepository.GetHorarioAsync(barber.Id, request.StartTime.DayOfWeek);
        if (horario == null || request.StartTime.TimeOfDay < horario.HoraInicio || endTime.TimeOfDay > horario.HoraFim)
        {
            throw new BusinessException($"{barber.Name} não atende nesse horário.");
        }

        if (await _schedulingRepository.HasBarberConflictAsync(barber.Id, request.StartTime, endTime, null))
        {
            throw new BusinessException($"{barber.Name} já possui um agendamento nesse horário.");
        }

        if (await _schedulingRepository.HasClientConflictAsync(client.Id, request.StartTime, endTime, null))
        {
            throw new BusinessException("Este cliente já possui um agendamento nesse horário.");
        }

        // Se o cliente pediu pra usar o plano, revalida tudo no servidor — nunca confia
        // que o front calculou certo quantos serviços restam no ciclo.
        int? assinaturaAplicadaId = null;
        var precoFinal = service.Price;
        var statusPagamento = "Unpaid";
        string? metodoPagamento = null;
        DateTime? pagoEm = null;

        if (request.AssinaturaId.HasValue)
        {
            var assinatura = await _assinaturaRepository.GetByIdAsync(request.AssinaturaId.Value);
            if (assinatura == null || assinatura.ClientId != client.Id || assinatura.Status != "Active")
            {
                throw new BusinessException("Assinatura inválida.");
            }

            var (inicio, fim) = CicloAssinatura.CalcularLimites(assinatura);
            var usados = await _assinaturaRepository.CountSchedulingsNoCicloAsync(assinatura.Id, inicio, fim);

            if (assinatura.Plano.ServicesIncludedPerCycle.HasValue && usados >= assinatura.Plano.ServicesIncludedPerCycle.Value)
            {
                throw new BusinessException("Seu plano não tem mais serviços disponíveis neste ciclo.");
            }

            assinaturaAplicadaId = assinatura.Id;
            precoFinal = 0m;
            statusPagamento = "Paid";
            metodoPagamento = "Plano";
            pagoEm = DateTime.Now;
        }

        var scheduling = new BarberSaaS.Domain.scheduling.scheduling
        {
            ClientId = client.Id,
            BarberId = barber.Id,
            ServiceOfferId = service.Id,
            FilialId = request.FilialId,
            StartTime = request.StartTime,
            EndTime = endTime,
            PriceCharged = precoFinal,
            Status = "Pending",
            Notes = request.Notes,
            AssinaturaId = assinaturaAplicadaId,
            PaymentStatus = statusPagamento,
            PaymentMethod = metodoPagamento,
            PaidAt = pagoEm,
        };

        await _schedulingRepository.AddAsync(scheduling);
        await _schedulingRepository.SaveChangesAsync();

        return new SchedulingResponse(
            scheduling.Id,
            scheduling.StartTime,
            scheduling.EndTime,
            client.Id,
            client.Name,
            barber.Id,
            barber.Name,
            service.Id,
            service.Name,
            scheduling.PriceCharged,
            scheduling.Status,
            scheduling.Notes,
            scheduling.PaymentStatus,
            scheduling.PaymentMethod,
            scheduling.PaidAt,
            scheduling.FilialId,
            null
        );
    }
}
