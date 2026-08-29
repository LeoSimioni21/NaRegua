using MediatR;
using BarberSaaS.Application.Filiais.DTOs;

namespace BarberSaaS.Application.Filiais.Queries;

public record GetFilialByIdQuery(int Id) : IRequest<FilialDetailResponse>;
