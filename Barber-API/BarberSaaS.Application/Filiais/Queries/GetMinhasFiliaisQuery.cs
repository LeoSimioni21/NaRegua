using System.Collections.Generic;
using MediatR;
using BarberSaaS.Application.Filiais.DTOs;

namespace BarberSaaS.Application.Filiais.Queries;

public record GetMinhasFiliaisQuery(int OwnerId) : IRequest<List<MinhaFilialResponse>>;
