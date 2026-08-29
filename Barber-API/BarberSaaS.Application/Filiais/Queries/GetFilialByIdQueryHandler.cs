using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.Application.Interfaces.Filial;

namespace BarberSaaS.Application.Filiais.Queries;

public class GetFilialByIdQueryHandler : IRequestHandler<GetFilialByIdQuery, FilialDetailResponse>
{
    private readonly IFilialRepository _filialRepository;

    public GetFilialByIdQueryHandler(IFilialRepository filialRepository)
    {
        _filialRepository = filialRepository;
    }

    public async Task<FilialDetailResponse> Handle(GetFilialByIdQuery query, CancellationToken cancellationToken)
    {
        var filial = await _filialRepository.GetByIdWithDetailsAsync(query.Id);

        if (filial == null || !filial.IsActive)
        {
            throw new BusinessException("Barbearia não encontrada.");
        }

        var services = filial.ServiceOffers
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new FilialServiceSummaryResponse(s.Id, s.Name, s.Description, s.Price, s.DurationInMinutes))
            .ToList();

        // Barbers também guarda o Admin dono da filial (mesmo FK) — filtrar por Role.
        var barbers = filial.Barbers
            .Where(u => u.Role == "Barber")
            .OrderBy(u => u.Name)
            .Select(u => new BarberSummaryResponse(u.Id, u.Name))
            .ToList();

        var produtos = filial.Produtos
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new ProdutoSummaryResponse(p.Id, p.Name, p.Description, p.Price, p.ImageUrl))
            .ToList();

        return new FilialDetailResponse(
            filial.Id, filial.Name, filial.Address, filial.Phone,
            filial.Latitude, filial.Longitude, filial.IntegrationType, filial.ExternalBookingUrl,
            services, barbers, produtos);
    }
}
