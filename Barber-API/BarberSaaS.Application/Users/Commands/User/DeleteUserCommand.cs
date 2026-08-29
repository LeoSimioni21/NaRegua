using MediatR;

namespace BarberSaaS.Application.Users.Commands.User;

public record DeleteUserCommand(int Id, int? CallerFilialId) : IRequest;
