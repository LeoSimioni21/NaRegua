using MediatR;
using BarberSaaS.Domain.User;
using BCrypt.Net;
using BarberSaaS.Application.Users;
using BarberSaaS.Application.Users.DTOs.User;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Validacao;

namespace BarberSaaS.Application.Users.Commands.User;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;

    public CreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        CampoValidator.ValidarEmail(command.Request.Email);
        CampoValidator.ValidarSenha(command.Request.Password);
        CampoValidator.ValidarObrigatorio(command.Request.Name, "Nome");

        var emailExistente = await _userRepository.GetByEmailAsync(command.Request.Email);
        if (emailExistente != null)
        {
            throw new BusinessException("Email já cadastrado no sistema, verifique na base de dados");
        }

        var senhaComHash = BCrypt.Net.BCrypt.HashPassword(command.Request.Password);

        var user = new BarberSaaS.Domain.User.User
        {
            Name = command.Request.Name,
            Email = command.Request.Email,
            PasswordHash = senhaComHash,
            Role = RoleNormalizer.Normalize(command.Request.Role),
            CreatedAt = DateTime.Now,
            Cpf = DigitsOnly.Normalize(command.Request.Cpf),
            Celular = DigitsOnly.Normalize(command.Request.Celular),
            Cep = DigitsOnly.Normalize(command.Request.Cep),
            FilialId = command.Request.FilialId,
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return new UserResponse(user.Id, user.Name, user.Email, user.Role, user.CreatedAt, user.Cpf, user.Celular, user.Cep);
    }
}
