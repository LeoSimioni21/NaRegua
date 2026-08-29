using MediatR;
using BarberSaaS.Application.Auth.DTOs;
using BarberSaaS.Application.Interfaces.Auth;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Users;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.Application.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginCommandHandler(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<LoginResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(command.Request.Email);

        // user.PasswordHash é null em contas criadas via Google — nunca tiveram senha
        // própria, então login por senha sempre falha (mesma mensagem genérica, não
        // revela se a conta existe nem como ela foi criada).
        if (user == null || user.PasswordHash == null || !BCrypt.Net.BCrypt.Verify(command.Request.Password, user.PasswordHash))
        {
            throw new BusinessException("E-mail ou senha inválidos.");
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
