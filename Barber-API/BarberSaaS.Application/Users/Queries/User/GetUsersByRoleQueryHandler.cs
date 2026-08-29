using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Users.DTOs.User;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Users;

namespace BarberSaaS.Application.Users.Queries.User;

public class GetUsersByRoleQueryHandler : IRequestHandler<GetUsersByRoleQuery, List<UserResponse>>
{
    private readonly IUserRepository _userRepository;

    public GetUsersByRoleQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserResponse>> Handle(GetUsersByRoleQuery query, CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync(query.Role, query.FilialId);

        return users
            .Select(u => new UserResponse(u.Id, u.Name, u.Email, RoleNormalizer.Normalize(u.Role), u.CreatedAt, u.Cpf, u.Celular, u.Cep))
            .ToList();
    }
}
