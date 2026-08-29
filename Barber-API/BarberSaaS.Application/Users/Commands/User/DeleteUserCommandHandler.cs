using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.User;

namespace BarberSaaS.Application.Users.Commands.User;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand>
{
    private readonly IUserRepository _userRepository;

    public DeleteUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Handle(DeleteUserCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(command.Id);

        if (user == null)
        {
            throw new BusinessException("Usuário não encontrado na base de dados");
        }

        // Admin (o único papel que chega até aqui, via [Authorize(Roles = "Admin")] no
        // controller) só pode apagar Admin/Barber da própria filial. Clients (sem FilialId)
        // continuam apagáveis por qualquer Admin, como já era.
        if (user.FilialId.HasValue && user.FilialId != command.CallerFilialId)
        {
            throw new BusinessException("Usuário não encontrado na base de dados");
        }

        _userRepository.DeleteByIdAsync(command.Id);
        await _userRepository.SaveChangesAsync();
    }
}
