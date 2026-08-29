using MediatR;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.Application.Users.Commands.User;

public record UpdateUserCommand(int Id, UpdateUserRequest Request, int CallerUserId, int? CallerFilialId) : IRequest<UserResponse>;
