using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Auth.DTOs;
using BarberSaaS.Application.Interfaces.Auth;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Users;
using BarberSaaS.Application.Users.DTOs.User;

namespace BarberSaaS.Application.Filiais.Commands;

public class TrocarFilialAtivaCommandHandler : IRequestHandler<TrocarFilialAtivaCommand, LoginResponse>
{
    private readonly IFilialRepository _filialRepository;
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public TrocarFilialAtivaCommandHandler(
        IFilialRepository filialRepository,
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _filialRepository = filialRepository;
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<LoginResponse> Handle(TrocarFilialAtivaCommand command, CancellationToken cancellationToken)
    {
        var filial = await _filialRepository.GetByIdAsync(command.FilialId);

        // Não revela se a filial existe (pertencendo a outro dono) — mesma mensagem de
        // "não encontrada" pros dois casos, igual ao padrão já usado no resto da API.
        if (filial == null || filial.OwnerId != command.OwnerId)
        {
            throw new BusinessException("Barbearia não encontrada.");
        }

        var admin = await _userRepository.GetByIdAsync(command.OwnerId);
        if (admin == null)
        {
            throw new BusinessException("Usuário não encontrado.");
        }

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(admin, overrideFilialId: filial.Id);

        var userResponse = new UserResponse(
            admin.Id, admin.Name, admin.Email, RoleNormalizer.Normalize(admin.Role), admin.CreatedAt,
            admin.Cpf, admin.Celular, admin.Cep, filial.Id, filial.IntegrationType);

        return new LoginResponse(token, expiresAt, userResponse);
    }
}
