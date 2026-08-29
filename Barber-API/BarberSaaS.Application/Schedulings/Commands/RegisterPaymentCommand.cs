using MediatR;
using BarberSaaS.Application.Schedulings.DTOs;

namespace BarberSaaS.Application.Schedulings.Commands;

public record RegisterPaymentCommand(int Id, string PaymentMethod) : IRequest<SchedulingResponse>;
