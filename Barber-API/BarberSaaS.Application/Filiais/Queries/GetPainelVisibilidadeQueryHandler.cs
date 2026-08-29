using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Filiais.DTOs;
using BarberSaaS.Application.Interfaces.Filial;

namespace BarberSaaS.Application.Filiais.Queries;

public class GetPainelVisibilidadeQueryHandler : IRequestHandler<GetPainelVisibilidadeQuery, PainelVisibilidadeResponse>
{
    private const int DiasJanela = 30;

    private readonly IFilialRepository _filialRepository;
    private readonly IFilialEventoRepository _filialEventoRepository;

    public GetPainelVisibilidadeQueryHandler(IFilialRepository filialRepository, IFilialEventoRepository filialEventoRepository)
    {
        _filialRepository = filialRepository;
        _filialEventoRepository = filialEventoRepository;
    }

    public async Task<PainelVisibilidadeResponse> Handle(GetPainelVisibilidadeQuery query, CancellationToken cancellationToken)
    {
        var filial = await _filialRepository.GetByIdAsync(query.FilialId);
        if (filial == null)
        {
            throw new BusinessException("Barbearia não encontrada.");
        }

        var desde = DateTime.Today.AddDays(-DiasJanela);

        // As consultas abaixo são independentes entre si, mas continuam sequenciais de
        // propósito: todas passam pelo mesmo AppDbContext (scoped por request) via
        // _filialEventoRepository, e o EF Core não suporta múltiplas operações concorrentes
        // na mesma instância de DbContext — um Task.WhenAll aqui derrubaria com
        // "A second operation was started on this context before a previous operation
        // completed" em vez de ganhar latência. Paralelizar de verdade exigiria trocar pra
        // IDbContextFactory<AppDbContext> (um DbContext por consulta), que é uma mudança
        // maior que vale a pena avaliar separadamente se esse endpoint virar gargalo real.
        var visualizacoes = await _filialEventoRepository.CountAsync(query.FilialId, "Visualizacao", desde);
        var cliques = await _filialEventoRepository.CountAsync(query.FilialId, "CliqueAgendarExterno", desde);
        var agendamentosGerados = await _filialEventoRepository.ContarAgendamentosCriadosAsync(query.FilialId, desde);

        var serieBruta = await _filialEventoRepository.SerieDiariaAsync(query.FilialId, "Visualizacao", desde);
        var serie = Enumerable.Range(0, DiasJanela)
            .Select(offset => desde.AddDays(offset))
            .Select(dia => new SeriePontoResponse(dia, serieBruta.GetValueOrDefault(dia, 0)))
            .ToList();

        var mediaRegiao = await _filialEventoRepository.MediaVisualizacoesOutrasFiliaisAsync(query.FilialId, desde);
        var filiaisCompletas = await _filialEventoRepository.ContarFiliaisInternasAtivasAsync(query.FilialId);

        // A estimativa de "agendamentos perdidos" só faz sentido pra quem NÃO agenda
        // aqui (Externa) e só quando já existe uma taxa de conversão de referência
        // observada nas filiais do Plano Completo.
        int? agendamentosPerdidosEstimados = null;
        if (filial.IntegrationType == "Externa" && cliques > 0)
        {
            var taxaConversao = await _filialEventoRepository.TaxaConversaoInternaAsync(desde);
            if (taxaConversao.HasValue)
            {
                agendamentosPerdidosEstimados = (int)Math.Round(cliques * taxaConversao.Value);
            }
        }

        return new PainelVisibilidadeResponse(
            filial.IntegrationType,
            visualizacoes,
            cliques,
            agendamentosGerados,
            serie,
            Math.Round(mediaRegiao, 1),
            filiaisCompletas,
            agendamentosPerdidosEstimados
        );
    }
}
