using MediatR;
using BarberSaaS.Application.Auth.DTOs;

namespace BarberSaaS.Application.Auth.Commands;

public record LoginComGoogleCommand(string IdToken) : IRequest<LoginResponse>;
