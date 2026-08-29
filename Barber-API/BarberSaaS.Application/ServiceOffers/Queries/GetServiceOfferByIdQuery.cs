using MediatR;
using BarberSaaS.Application.ServiceOffers.DTOs;

namespace BarberSaaS.Application.ServiceOffers.Queries;

public record GetServiceOfferByIdQuery(int Id) : IRequest<ServiceOfferResponse>;
