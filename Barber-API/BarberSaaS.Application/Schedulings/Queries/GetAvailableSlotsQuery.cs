using System;
using System.Collections.Generic;
using MediatR;

namespace BarberSaaS.Application.Schedulings.Queries;

public record GetAvailableSlotsQuery(int BarberId, DateTime Date, int ServiceOfferId) : IRequest<List<string>>;
