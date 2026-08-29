using MediatR;

namespace BarberSaaS.Application.Filiais.Commands;

public record RegistrarEventoFilialCommand(int FilialId, string TipoEvento) : IRequest;
