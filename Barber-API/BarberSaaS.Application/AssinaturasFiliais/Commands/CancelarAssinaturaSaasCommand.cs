using MediatR;

namespace BarberSaaS.Application.AssinaturasFiliais.Commands;

public record CancelarAssinaturaSaasCommand(int FilialId) : IRequest;
