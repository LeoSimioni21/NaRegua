using MediatR;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.Application.Users.Queries.User;

// CallerUserId/CallerFilialId identificam quem está chamando — usados pra impedir que um
// Admin de uma barbearia leia dados (CPF, celular etc) de usuários de outra barbearia.
public record GetUserByIdQuery(GetUserByIdRequest Request, int CallerUserId, int? CallerFilialId) : IRequest<UserResponse>;