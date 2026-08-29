using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Auth.DTOs;
using BarberSaaS.Application.Interfaces.Auth;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Users;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.Application.Auth.Commands;

public class LoginComGoogleCommandHandler : IRequestHandler<LoginComGoogleCommand, LoginResponse>
{
    private readonly IGoogleAuthService _googleAuthService;
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginComGoogleCommandHandler(
        IGoogleAuthService googleAuthService,
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _googleAuthService = googleAuthService;
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<LoginResponse> Handle(LoginComGoogleCommand command, CancellationToken cancellationToken)
    {
        var googleUser = await _googleAuthService.ValidateTokenAsync(command.IdToken);
        if (googleUser == null)
        {
            throw new BusinessException("Token do Google inválido ou expirado.");
        }

        var user = await _userRepository.GetByEmailAsync(googleUser.Email);

        if (user == null)
        {
            // Primeiro login com essa conta Google — cria um Client novo. Sem CPF (o
            // Google não manda); o frontend pede em seguida, num passo separado.
            user = new BarberSaaS.Domain.User.User
            {
                Name = googleUser.Name,
                Email = googleUser.Email,
                PasswordHash = null,
                Role = "Client",
                CreatedAt = DateTime.Now,
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
        }

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(user);

        return new LoginResponse(
            token,
            expiresAt,
            new UserResponse(
                user.Id, user.Name, user.Email, RoleNormalizer.Normalize(user.Role), user.CreatedAt,
                user.Cpf, user.Celular, user.Cep, user.FilialId, user.Filial?.IntegrationType));
    }
}
