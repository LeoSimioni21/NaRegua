using System.Collections.Generic;
using MediatR;
using BarberSaaS.Application.ServiceOffers.DTOs;

namespace BarberSaaS.Application.ServiceOffers.Queries;

public record GetServiceOffersQuery(int FilialId) : IRequest<List<ServiceOfferResponse>>;
