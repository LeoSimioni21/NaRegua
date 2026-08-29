using MediatR;
using BarberSaaS.Application.ServiceOffers.DTOs;

namespace BarberSaaS.Application.ServiceOffers.Commands;

public record CreateServiceOfferCommand(int FilialId, ServiceOfferRequest Request) : IRequest<ServiceOfferResponse>;
