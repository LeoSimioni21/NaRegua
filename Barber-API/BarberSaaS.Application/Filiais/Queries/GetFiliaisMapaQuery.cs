using System.Collections.Generic;
using MediatR;
using BarberSaaS.Application.Filiais.DTOs;

namespace BarberSaaS.Application.Filiais.Queries;

public record GetFiliaisMapaQuery : IRequest<List<FilialMapaResponse>>;
