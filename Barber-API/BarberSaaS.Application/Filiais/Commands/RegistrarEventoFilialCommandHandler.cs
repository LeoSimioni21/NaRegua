using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Interfaces.Filial;

namespace BarberSaaS.Application.Filiais.Commands;

public class RegistrarEventoFilialCommandHandler : IRequestHandler<RegistrarEventoFilialCommand>
{
    private static readonly HashSet<string> TiposValidos = new() { "Visualizacao", "CliqueAgendarExterno" };

    private readonly IFilialEventoRepository _filialEventoRepository;
    private readonly IFilialRepository _filialRepository;

    public RegistrarEventoFilialCommandHandler(IFilialEventoRepository filialEventoRepository, IFilialRepository filialRepository)
    {
        _filialEventoRepository = filialEventoRepository;
        _filialRepository = filialRepository;
    }

    public async Task Handle(RegistrarEventoFilialCommand command, CancellationToken cancellationToken)
    {
        if (!TiposValidos.Contains(command.TipoEvento))
        {
            throw new BusinessException("Tipo de evento inválido.");
        }

        var filial = await _filialRepository.GetByIdAsync(command.FilialId);
        if (filial == null)
        {
            throw new BusinessException("Barbearia não encontrada.");
        }

        await _filialEventoRepository.AddAsync(new BarberSaaS.Domain.Filiais.FilialEvento
        {
            FilialId = command.FilialId,
            TipoEvento = command.TipoEvento,
        });

        await _filialEventoRepository.SaveChangesAsync();
    }
}
