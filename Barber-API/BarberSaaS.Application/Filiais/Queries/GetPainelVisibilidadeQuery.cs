using MediatR;
using BarberSaaS.Application.Filiais.DTOs;

namespace BarberSaaS.Application.Filiais.Queries;

public record GetPainelVisibilidadeQuery(int FilialId) : IRequest<PainelVisibilidadeResponse>;
