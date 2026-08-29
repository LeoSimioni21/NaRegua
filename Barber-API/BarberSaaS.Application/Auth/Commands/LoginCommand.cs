using MediatR;
using BarberSaaS.Application.Auth.DTOs;

namespace BarberSaaS.Application.Auth.Commands;

public record LoginCommand(LoginRequest Request) : IRequest<LoginResponse>;
