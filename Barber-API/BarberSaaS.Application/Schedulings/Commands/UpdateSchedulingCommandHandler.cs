using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;
using BarberSaaS.Application.Interfaces.Scheduling;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Interfaces.ServiceOffer;
using BarberSaaS.Application.Interfaces.Disponibilidade;

namespace BarberSaaS.Application.Schedulings.Commands;

public class UpdateSchedulingCommandHandler : IRequestHandler<UpdateSchedulingCommand, SchedulingResponse>
{
    private readonly ISchedulingRepository _schedulingRepository;
    private readonly IUserRepository _userRepository;
    private readonly IServiceOfferRepository _serviceOfferRepository;
    private readonly IWorkScheduleRepository _workScheduleRepository;

    public UpdateSchedulingCommandHandler(
        ISchedulingRepository schedulingRepository,
        IUserRepository userRepository,
        IServiceOfferRepository serviceOfferRepository,
        IWorkScheduleRepository workScheduleRepository)
    {
        _schedulingRepository = schedulingRepository;
        _userRepository = userRepository;
        _serviceOfferRepository = serviceOfferRepository;
        _workScheduleRepository = workScheduleRepository;
    }

    public async Task<SchedulingResponse> Handle(UpdateSchedulingCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var scheduling = await _schedulingRepository.GetByIdAsync(command.Id);
        if (scheduling == null)
        {
            throw new BusinessException("Agendamento não encontrado na base de dados");
        }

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

        if (await _workScheduleRepository.TemFolgaAsync(barber.Id, request.StartTime.Date))
        {
            throw new BusinessException($"{barber.Name} está de folga nesse dia.");
        }

        var horario = await _workScheduleRepository.GetHorarioAsync(barber.Id, request.StartTime.DayOfWeek);
        if (horario == null || request.StartTime.TimeOfDay < horario.HoraInicio || endTime.TimeOfDay > horario.HoraFim)
        {
            throw new BusinessException($"{barber.Name} não atende nesse horário.");
        }

        if (await _schedulingRepository.HasBarberConflictAsync(barber.Id, request.StartTime, endTime, scheduling.Id))
        {
            throw new BusinessException($"{barber.Name} já possui um agendamento nesse horário.");
        }

        if (await _schedulingRepository.HasClientConflictAsync(client.Id, request.StartTime, endTime, scheduling.Id))
        {
            throw new BusinessException("Este cliente já possui um agendamento nesse horário.");
        }

        scheduling.ClientId = client.Id;
        scheduling.BarberId = barber.Id;
        scheduling.ServiceOfferId = service.Id;
        scheduling.FilialId = request.FilialId;
        scheduling.StartTime = request.StartTime;
        scheduling.EndTime = endTime;
        // Agendamento coberto por assinatura (AssinaturaId setado na criação, nunca editável
        // por aqui) continua com preço zero — sobrescrever com o preço cheio do serviço
        // deixava o registro contraditório: "pago pelo plano" mas com um valor cobrado.
        scheduling.PriceCharged = scheduling.AssinaturaId.HasValue ? 0m : service.Price;
        scheduling.Notes = request.Notes;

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
