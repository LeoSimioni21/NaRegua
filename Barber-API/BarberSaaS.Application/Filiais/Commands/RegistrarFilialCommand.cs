using MediatR;
using BarberSaaS.Application.Filiais.DTOs;

namespace BarberSaaS.Application.Filiais.Commands;

public record RegistrarFilialCommand(RegistrarFilialRequest Request) : IRequest<RegistrarFilialResponse>;
