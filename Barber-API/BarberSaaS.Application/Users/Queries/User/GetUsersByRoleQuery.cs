using System.Collections.Generic;
using MediatR;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.Application.Users.Queries.User;

public record GetUsersByRoleQuery(string? Role, int? FilialId = null) : IRequest<List<UserResponse>>;
