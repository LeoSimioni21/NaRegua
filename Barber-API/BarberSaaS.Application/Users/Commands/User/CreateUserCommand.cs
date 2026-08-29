using MediatR;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.Application.Users.Commands.User;

public record CreateUserCommand(CreateUserRequest Request) : IRequest<UserResponse>;
