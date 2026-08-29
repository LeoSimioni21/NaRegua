using MediatR;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.Application.Users.Commands.User;

public record ChangePasswordCommand(int Id, ChangePasswordRequest Request, int CallerUserId, int? CallerFilialId) : IRequest;
