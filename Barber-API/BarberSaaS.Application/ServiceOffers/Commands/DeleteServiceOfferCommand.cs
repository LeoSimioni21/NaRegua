using MediatR;

namespace BarberSaaS.Application.ServiceOffers.Commands;

public record DeleteServiceOfferCommand(int Id, int FilialId) : IRequest;
