using MediatR;
using BarberSaaS.Application.Auth.DTOs;

namespace BarberSaaS.Application.Filiais.Commands;

// Reemite o token do Admin com a claim "filialId" apontando pra outra das barbearias dele —
// nunca troca a filial de quem não é dono (ver TrocarFilialAtivaCommandHandler).
public record TrocarFilialAtivaCommand(int OwnerId, int FilialId) : IRequest<LoginResponse>;
