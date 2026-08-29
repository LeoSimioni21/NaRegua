using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Users.DTOs.User;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Users;

namespace BarberSaaS.Application.Users.Queries.User;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserResponse>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {

        var user = await _userRepository.GetByIdAsync(query.Request.Id);

        if (user == null)
        {
            throw new BusinessException("Usuário não encontrado na base de dados");
        }

        // Alvo é Admin/Barber de outra filial e quem chama não é o dono do próprio registro —
        // trata como "não encontrado" pra não vazar nem a existência do usuário de outro tenant.
        if (user.Id != query.CallerUserId && user.FilialId.HasValue && user.FilialId != query.CallerFilialId)
        {
            throw new BusinessException("Usuário não encontrado na base de dados");
        }

        return new UserResponse(user.Id, user.Name, user.Email, RoleNormalizer.Normalize(user.Role), user.CreatedAt, user.Cpf, user.Celular, user.Cep);
    }
}