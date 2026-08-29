using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.Application.Interfaces.Filial;

namespace BarberSaaS.Application.Filiais.Queries;

public class GetMinhasFiliaisQueryHandler : IRequestHandler<GetMinhasFiliaisQuery, List<MinhaFilialResponse>>
{
    private readonly IFilialRepository _filialRepository;

    public GetMinhasFiliaisQueryHandler(IFilialRepository filialRepository)
    {
        _filialRepository = filialRepository;
    }

    public async Task<List<MinhaFilialResponse>> Handle(GetMinhasFiliaisQuery query, CancellationToken cancellationToken)
    {
        var filiais = await _filialRepository.GetOwnedByAdminAsync(query.OwnerId);
        return filiais.Select(f => new MinhaFilialResponse(f.Id, f.Name, f.IntegrationType)).ToList();
    }
}
