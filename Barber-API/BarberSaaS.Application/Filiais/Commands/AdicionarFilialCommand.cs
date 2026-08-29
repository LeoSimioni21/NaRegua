using MediatR;
using BarberSaaS.Application.Filiais.DTOs;

namespace BarberSaaS.Application.Filiais.Commands;

public record AdicionarFilialCommand(int OwnerId, string OwnerEmail, AdicionarFilialRequest Request) : IRequest<AdicionarFilialResponse>;
