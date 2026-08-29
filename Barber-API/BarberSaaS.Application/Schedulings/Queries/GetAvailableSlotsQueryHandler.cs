using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Disponibilidade;
using BarberSaaS.Application.Interfaces.Scheduling;
using BarberSaaS.Application.Interfaces.ServiceOffer;
using BarberSaaS.Application.Interfaces.User;

namespace BarberSaaS.Application.Schedulings.Queries;

public class GetAvailableSlotsQueryHandler : IRequestHandler<GetAvailableSlotsQuery, List<string>>
{
    private const int GranularidadeMinutos = 15;

    private readonly IUserRepository _userRepository;
    private readonly IServiceOfferRepository _serviceOfferRepository;
    private readonly IWorkScheduleRepository _workScheduleRepository;
    private readonly ISchedulingRepository _schedulingRepository;

    public GetAvailableSlotsQueryHandler(
        IUserRepository userRepository,
        IServiceOfferRepository serviceOfferRepository,
        IWorkScheduleRepository workScheduleRepository,
        ISchedulingRepository schedulingRepository)
    {
        _userRepository = userRepository;
        _serviceOfferRepository = serviceOfferRepository;
        _workScheduleRepository = workScheduleRepository;
        _schedulingRepository = schedulingRepository;
    }

    public async Task<List<string>> Handle(GetAvailableSlotsQuery query, CancellationToken cancellationToken)
    {
        var barber = await _userRepository.GetByIdAsync(query.BarberId);
        if (barber == null || barber.Role != "Barber")
        {
            throw new BusinessException("Profissional inválido.");
        }

        var service = await _serviceOfferRepository.GetByIdAsync(query.ServiceOfferId);
        if (service == null || !service.IsActive)
        {
            throw new BusinessException("Serviço inválido ou inativo.");
        }

        if (service.FilialId != barber.FilialId)
        {
            throw new BusinessException("Este serviço não pertence à filial deste profissional.");
        }

        var data = query.Date.Date;

        if (await _workScheduleRepository.TemFolgaAsync(barber.Id, data))
        {
            return new List<string>();
        }

        var horario = await _workScheduleRepository.GetHorarioAsync(barber.Id, data.DayOfWeek);
        if (horario == null)
        {
            return new List<string>();
        }

        var duracao = TimeSpan.FromMinutes(service.DurationInMinutes);
        var inicioExpediente = data.Add(horario.HoraInicio);
        var fimExpediente = data.Add(horario.HoraFim);

        var agendamentosDoDia = (await _schedulingRepository.GetInRangeAsync(data, data.AddDays(1), barber.Id))
            .Where(s => s.Status != "Cancelled")
            .ToList();

        var agora = DateTime.Now;
        var slots = new List<string>();

        for (var inicioSlot = inicioExpediente; inicioSlot.Add(duracao) <= fimExpediente; inicioSlot = inicioSlot.AddMinutes(GranularidadeMinutos))
        {
            if (inicioSlot < agora)
            {
                continue;
            }

            var fimSlot = inicioSlot.Add(duracao);
            var conflita = agendamentosDoDia.Any(s => inicioSlot < s.EndTime && s.StartTime < fimSlot);

            if (!conflita)
            {
                slots.Add(inicioSlot.ToString("HH:mm"));
            }
        }

        return slots;
    }
}
