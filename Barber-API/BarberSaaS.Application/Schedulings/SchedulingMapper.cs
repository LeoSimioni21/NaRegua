using BarberSaaS.Application.Schedulings.DTOs;

namespace BarberSaaS.Application.Schedulings;

// Espera que Client, Barber e ServiceOffer já estejam carregados (Include) na entidade.
public static class SchedulingMapper
{
    public static SchedulingResponse ToResponse(BarberSaaS.Domain.scheduling.scheduling scheduling)
    {
        return new SchedulingResponse(
            scheduling.Id,
            scheduling.StartTime,
            scheduling.EndTime,
            scheduling.ClientId,
            scheduling.Client.Name,
            scheduling.BarberId,
            scheduling.Barber.Name,
            scheduling.ServiceOfferId,
            scheduling.ServiceOffer.Name,
            scheduling.PriceCharged,
            scheduling.Status,
            scheduling.Notes,
            scheduling.PaymentStatus,
            scheduling.PaymentMethod,
            scheduling.PaidAt,
            scheduling.FilialId,
            scheduling.Filial?.Name
        );
    }
}
