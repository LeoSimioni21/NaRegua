using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Users.DTOs.User;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Users;

namespace BarberSaaS.Application.Users.Commands.User;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(command.Id);

        if (user == null)
        {
            throw new BusinessException("Usuário não encontrado na base de dados");
        }

        // Mesma regra de isolamento do GetById: Admin não edita Admin/Barber de outra filial.
        if (user.Id != command.CallerUserId && user.FilialId.HasValue && user.FilialId != command.CallerFilialId)
        {
            throw new BusinessException("Usuário não encontrado na base de dados");
        }

        var emailEmUsoPorOutro = await _userRepository.GetByEmailAsync(command.Request.Email);
        if (emailEmUsoPorOutro != null && emailEmUsoPorOutro.Id != user.Id)
        {
            throw new BusinessException("Email já cadastrado no sistema, verifique na base de dados");
        }

        user.Name = command.Request.Name;
        user.Email = command.Request.Email;
        user.Cpf = DigitsOnly.Normalize(command.Request.Cpf);
        user.Celular = DigitsOnly.Normalize(command.Request.Celular);
        user.Cep = DigitsOnly.Normalize(command.Request.Cep);
        // Aproveita qualquer edição para corrigir a grafia da Role, caso o
        // registro tenha sido criado antes da normalização existir.
        user.Role = RoleNormalizer.Normalize(user.Role);

        await _userRepository.SaveChangesAsync();

        return new UserResponse(user.Id, user.Name, user.Email, user.Role, user.CreatedAt, user.Cpf, user.Celular, user.Cep);
    }
}
