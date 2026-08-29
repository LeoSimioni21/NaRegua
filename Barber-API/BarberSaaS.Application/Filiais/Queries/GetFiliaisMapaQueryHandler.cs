using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.Application.Interfaces.Filial;

namespace BarberSaaS.Application.Filiais.Queries;

public class GetFiliaisMapaQueryHandler : IRequestHandler<GetFiliaisMapaQuery, List<FilialMapaResponse>>
{
    private readonly IFilialRepository _filialRepository;

    public GetFiliaisMapaQueryHandler(IFilialRepository filialRepository)
    {
        _filialRepository = filialRepository;
    }

    public async Task<List<FilialMapaResponse>> Handle(GetFiliaisMapaQuery query, CancellationToken cancellationToken)
    {
        var filiais = await _filialRepository.GetAllActiveAsync();

        return filiais
            .Select(f => new FilialMapaResponse(f.Id, f.Name, f.Address, f.Latitude, f.Longitude, f.IntegrationType))
            .ToList();
    }
}
