using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Dashboard.DTOs;
using BarberSaaS.Application.Interfaces.Dashboard;
using BarberSaaS.Application.Interfaces.Scheduling;

namespace BarberSaaS.Application.Dashboard.Queries;

public class GetDashboardHojeQueryHandler : IRequestHandler<GetDashboardHojeQuery, DashboardHojeResponse>
{
    private readonly IDashboardRepository _dashboardRepository;
    private readonly ISchedulingRepository _schedulingRepository;

    public GetDashboardHojeQueryHandler(IDashboardRepository dashboardRepository, ISchedulingRepository schedulingRepository)
    {
        _dashboardRepository = dashboardRepository;
        _schedulingRepository = schedulingRepository;
    }

    public async Task<DashboardHojeResponse> Handle(GetDashboardHojeQuery query, CancellationToken cancellationToken)
    {
        var hoje = DateTime.Today;
        var amanha = hoje.AddDays(1);

        var agendamentosHoje = await _schedulingRepository.CountInRangeAsync(hoje, amanha, null, query.BarberId, query.FilialId);
        var atendidosHoje = await _schedulingRepository.CountInRangeAsync(hoje, amanha, "Completed", query.BarberId, query.FilialId);
        var recebidoHoje = await _dashboardRepository.SumRevenueTodayAsync(query.BarberId, query.FilialId);
        var aReceberHoje = await _dashboardRepository.SumPendingRevenueTodayAsync(query.BarberId, query.FilialId);
        // Total histórico, não escopado a hoje/período — "quantos clientes essa filial já
        // atendeu, no total" (Client não tem FilialId, então conta por quem já agendou aqui).
        var totalClientes = await _dashboardRepository.CountDistinctClientsAsync(query.FilialId);

        var schedulingsHoje = await _schedulingRepository.GetInRangeAsync(hoje, amanha, query.BarberId, query.FilialId);
        var agendaHoje = schedulingsHoje.OrderBy(s => s.StartTime).Select(ParaItem).ToList();

        // O "próximo atendimento" em destaque: o primeiro (por horário) que ainda não
        // terminou e não foi cancelado — é o que está rolando agora, ou o próximo a começar.
        var agora = DateTime.Now;
        var proximo = schedulingsHoje
            .Where(s => s.Status != "Cancelled" && s.Status != "Completed" && s.EndTime > agora)
            .OrderBy(s => s.StartTime)
            .Select(ParaItem)
            .FirstOrDefault();

        var (inicio, fim, inicioAnterior, fimAnterior) = JanelasDoPeriodo(query.Periodo, hoje);

        var faturamentoAtual = await _dashboardRepository.SumRevenueInRangeAsync(inicio, fim, query.BarberId, query.FilialId);
        var faturamentoAnterior = await _dashboardRepository.SumRevenueInRangeAsync(inicioAnterior, fimAnterior, query.BarberId, query.FilialId);

        var atendimentosAtual = await _schedulingRepository.CountInRangeAsync(inicio, fim, null, query.BarberId, query.FilialId);
        var atendimentosAnterior = await _schedulingRepository.CountInRangeAsync(inicioAnterior, fimAnterior, null, query.BarberId, query.FilialId);

        var clientesNovosAtual = await _dashboardRepository.CountNewClientsInRangeAsync(inicio, fim, query.FilialId);
        var clientesNovosAnterior = await _dashboardRepository.CountNewClientsInRangeAsync(inicioAnterior, fimAnterior, query.FilialId);

        var cancelamentosAtual = await _schedulingRepository.CountInRangeAsync(inicio, fim, "Cancelled", query.BarberId, query.FilialId);
        var cancelamentosAnterior = await _schedulingRepository.CountInRangeAsync(inicioAnterior, fimAnterior, "Cancelled", query.BarberId, query.FilialId);

        var (nomeServico, qtdServico) = await _dashboardRepository.GetServicoMaisVendidoAsync(inicio, fim, query.BarberId, query.FilialId);

        return new DashboardHojeResponse(
            agendamentosHoje,
            atendidosHoje,
            recebidoHoje,
            aReceberHoje,
            totalClientes,
            agendaHoje,
            proximo,
            query.Periodo,
            Comparar(faturamentoAtual, faturamentoAnterior),
            Comparar(atendimentosAtual, atendimentosAnterior),
            Comparar(clientesNovosAtual, clientesNovosAnterior),
            Comparar(cancelamentosAtual, cancelamentosAnterior),
            nomeServico == null ? null : new ServicoMaisVendidoItem(nomeServico, qtdServico)
        );
    }

    private static AgendaHojeItem ParaItem(BarberSaaS.Domain.scheduling.scheduling s) =>
        new(s.Id, s.StartTime, s.EndTime, s.Client.Name, s.Barber.Name, s.ServiceOffer.Name, s.Status, s.PriceCharged);

    private static ComparativoPeriodo Comparar(decimal atual, decimal anterior)
    {
        decimal? percentual = anterior == 0 ? null : Math.Round((atual - anterior) / anterior * 100, 1);
        return new ComparativoPeriodo(atual, percentual);
    }

    private static ComparativoPeriodo Comparar(int atual, int anterior) => Comparar((decimal)atual, (decimal)anterior);

    // Hoje: hoje vs ontem. Semana: últimos 7 dias vs os 7 anteriores. Mês: últimos 30 dias vs
    // os 30 anteriores — mesma janela "rolante" que /dashboard/analytics já usa por padrão,
    // pra não introduzir uma segunda noção de "mês" no mesmo painel.
    private static (DateTime Inicio, DateTime Fim, DateTime InicioAnterior, DateTime FimAnterior) JanelasDoPeriodo(string periodo, DateTime hoje) =>
        periodo switch
        {
            "Semana" => (hoje.AddDays(-6), hoje.AddDays(1), hoje.AddDays(-13), hoje.AddDays(-6)),
            "Mes" => (hoje.AddDays(-29), hoje.AddDays(1), hoje.AddDays(-59), hoje.AddDays(-29)),
            _ => (hoje, hoje.AddDays(1), hoje.AddDays(-1), hoje),
        };
}
