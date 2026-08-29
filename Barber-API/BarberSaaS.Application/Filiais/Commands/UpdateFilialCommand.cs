using MediatR;
using BarberSaaS.Application.Filiais.DTOs;

namespace BarberSaaS.Application.Filiais.Commands;

public record UpdateFilialCommand(int Id, FilialRequest Request) : IRequest<FilialMapaResponse>;
