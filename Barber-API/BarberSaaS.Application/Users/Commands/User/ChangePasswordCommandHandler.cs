using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.User;

namespace BarberSaaS.Application.Users.Commands.User;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand>
{
    private readonly IUserRepository _userRepository;

    public ChangePasswordCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(command.Id);

        if (user == null)
        {
            throw new BusinessException("Usuário não encontrado na base de dados");
        }

        // Mesma regra de isolamento do GetById/Update: Admin não troca senha de Admin/Barber
        // de outra filial.
        if (user.Id != command.CallerUserId && user.FilialId.HasValue && user.FilialId != command.CallerFilialId)
        {
            throw new BusinessException("Usuário não encontrado na base de dados");
        }

        if (user.PasswordHash == null)
        {
            // Conta criada via login social (Google) nunca teve senha — não dá pra "verificar
            // a atual" porque ela não existe. BCrypt.Verify lançaria exceção nesse caso.
            throw new BusinessException("Esta conta usa login social (Google) e não possui senha definida.");
        }

        if (!BCrypt.Net.BCrypt.Verify(command.Request.SenhaAtual, user.PasswordHash))
        {
            throw new BusinessException("Senha atual incorreta.");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(command.Request.NovaSenha);
        await _userRepository.SaveChangesAsync();
    }
}
