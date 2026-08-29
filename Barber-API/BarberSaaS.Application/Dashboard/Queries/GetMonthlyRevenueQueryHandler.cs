using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Dashboard.DTOs;
using BarberSaaS.Application.Interfaces.Dashboard;

namespace BarberSaaS.Application.Dashboard.Queries;

public class GetMonthlyRevenueQueryHandler : IRequestHandler<GetMonthlyRevenueQuery, List<MonthlyRevenuePoint>>
{
    // 12 meses pra bater com o gráfico de tendência do dashboard (mesmo recorte da
    // referência visual: "Last 12 Months").
    private const int QuantidadeMeses = 12;

    private static readonly string[] MesesAbreviados =
        { "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez" };

    private readonly IDashboardRepository _dashboardRepository;

    public GetMonthlyRevenueQueryHandler(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<List<MonthlyRevenuePoint>> Handle(GetMonthlyRevenueQuery query, CancellationToken cancellationToken)
    {
        var hoje = DateTime.Today;
        var primeiroMesDaJanela = new DateTime(hoje.Year, hoje.Month, 1).AddMonths(-(QuantidadeMeses - 1));

        var dados = await _dashboardRepository.SumRevenueByMonthAsync(primeiroMesDaJanela, query.FilialId);

        // Preenche os meses sem nenhum pagamento com zero — o front sempre recebe os 12
        // pontos em ordem, sem precisar adivinhar mês "faltando" no meio da série.
        var pontos = new List<MonthlyRevenuePoint>(QuantidadeMeses);
        for (var i = 0; i < QuantidadeMeses; i++)
        {
            var mes = primeiroMesDaJanela.AddMonths(i);
            var total = dados.FirstOrDefault(d => d.Year == mes.Year && d.Month == mes.Month).Total;
            pontos.Add(new MonthlyRevenuePoint(mes.Year, mes.Month, $"{MesesAbreviados[mes.Month - 1]}/{mes:yy}", total));
        }

        return pontos;
    }
}
