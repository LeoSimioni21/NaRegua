using MediatR;
using BarberSaaS.Application.ServiceOffers.DTOs;

namespace BarberSaaS.Application.ServiceOffers.Commands;

public record UpdateServiceOfferCommand(int Id, int FilialId, ServiceOfferRequest Request) : IRequest<ServiceOfferResponse>;
