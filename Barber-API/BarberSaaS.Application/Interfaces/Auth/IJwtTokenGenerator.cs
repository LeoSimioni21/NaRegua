using System;

namespace BarberSaaS.Application.Interfaces.Auth;

public interface IJwtTokenGenerator
{
    // overrideFilialId emite a claim "filialId" com esse valor em vez de user.FilialId — usado
    // pra trocar a filial ATIVA de um Admin dono de várias barbearias sem alterar o
    // FilialId de verdade gravado no banco (ver TrocarFilialAtivaCommandHandler).
    (string Token, DateTime ExpiresAt) GenerateToken(BarberSaaS.Domain.User.User user, int? overrideFilialId = null);
}
