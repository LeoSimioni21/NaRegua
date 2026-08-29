using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BarberSaaS.Application.Dashboard.DTOs;
using BarberSaaS.Application.Interfaces.Scheduling;
using BarberSaaS.Application.Interfaces.User;

namespace BarberSaaS.Application.Dashboard.Queries;

public class GetDashboardAnalyticsQueryHandler : IRequestHandler<GetDashboardAnalyticsQuery, DashboardAnalyticsResponse>
{
    private const int MaxPontosCriticos = 10;

    private readonly ISchedulingRepository _schedulingRepository;
    private readonly IUserRepository _userRepository;

    public GetDashboardAnalyticsQueryHandler(ISchedulingRepository schedulingRepository, IUserRepository userRepository)
    {
        _schedulingRepository = schedulingRepository;
        _userRepository = userRepository;
    }

    public async Task<DashboardAnalyticsResponse> Handle(GetDashboardAnalyticsQuery query, CancellationToken cancellationToken)
    {
        var from = query.From.Date;
        var to = query.To.Date.AddDays(1); // limite superior exclusivo (fim do dia "To")

        var schedulings = await _schedulingRepository.GetInRangeAsync(from, to, query.BarberId, query.FilialId);
        var total = schedulings.Count;

        var statusBreakdown = MontarStatusBreakdown(schedulings, total);
        var paymentBreakdown = MontarPaymentBreakdown(schedulings);
        var profissionais = await MontarDesempenhoProfissionaisAsync(schedulings, query.BarberId, query.FilialId);
        var pontosCriticos = MontarPontosCriticos(schedulings, profissionais);
        var curvaAbc = MontarCurvaAbc(schedulings);

        return new DashboardAnalyticsResponse(
            from,
            query.To.Date,
            total,
            statusBreakdown,
            paymentBreakdown,
            profissionais,
            pontosCriticos,
            curvaAbc
        );
    }

    private static List<StatusBreakdownItem> MontarStatusBreakdown(
        List<BarberSaaS.Domain.scheduling.scheduling> schedulings, int total)
    {
        return schedulings
            .GroupBy(s => s.Status)
            .Select(g => new StatusBreakdownItem(g.Key, g.Count(), Percentual(g.Count(), total)))
            .OrderByDescending(s => s.Count)
            .ToList();
    }

    private static List<PaymentBreakdownItem> MontarPaymentBreakdown(
        List<BarberSaaS.Domain.scheduling.scheduling> schedulings)
    {
        var considerados = schedulings.Where(s => s.Status != "Cancelled").ToList();
        var totalConsiderado = considerados.Sum(s => s.PriceCharged);

        var itens = considerados
            .Where(s => s.PaymentStatus == "Paid")
            .GroupBy(s => s.PaymentMethod ?? "Outro")
            .Select(g => new PaymentBreakdownItem(
                TraduzMetodoPagamento(g.Key),
                g.Count(),
                g.Sum(s => s.PriceCharged),
                Percentual(g.Sum(s => s.PriceCharged), totalConsiderado)))
            .ToList();

        var pendentes = considerados.Where(s => s.PaymentStatus == "Unpaid").ToList();
        if (pendentes.Count > 0)
        {
            var valorPendente = pendentes.Sum(s => s.PriceCharged);
            itens.Add(new PaymentBreakdownItem("Pendente", pendentes.Count, valorPendente, Percentual(valorPendente, totalConsiderado)));
        }

        return itens.OrderByDescending(i => i.Amount).ToList();
    }

    private async Task<List<ProfessionalPerformanceItem>> MontarDesempenhoProfissionaisAsync(
        List<BarberSaaS.Domain.scheduling.scheduling> schedulings, int? barberId, int? filialId)
    {
        var barbeiros = await _userRepository.GetAllAsync("Barber", filialId);
        if (barberId.HasValue)
        {
            barbeiros = barbeiros.Where(b => b.Id == barberId.Value).ToList();
        }

        return barbeiros
            .Select(b =>
            {
                var doBarbeiro = schedulings.Where(s => s.BarberId == b.Id).ToList();
                var demanda = doBarbeiro.Count;
                var entrega = doBarbeiro.Count(s => s.Status == "Completed");
                var cancelados = doBarbeiro.Count(s => s.Status == "Cancelled");
                var capacidadeHoras = Math.Round(
                    doBarbeiro.Where(s => s.Status == "Completed")
                        .Sum(s => (decimal)(s.EndTime - s.StartTime).TotalMinutes) / 60m, 1);
                var faturamento = doBarbeiro.Where(s => s.PaymentStatus == "Paid").Sum(s => s.PriceCharged);

                return new ProfessionalPerformanceItem(
                    b.Id, b.Name, demanda, entrega, cancelados, Percentual(entrega, demanda), capacidadeHoras, faturamento);
            })
            .OrderByDescending(p => p.Faturamento)
            .ToList();
    }

    private static List<CriticalPointItem> MontarPontosCriticos(
        List<BarberSaaS.Domain.scheduling.scheduling> schedulings,
        List<ProfessionalPerformanceItem> profissionais)
    {
        var agora = DateTime.Now;
        var pontos = new List<CriticalPointItem>();

        pontos.AddRange(schedulings
            .Where(s => s.Status == "Pending" && s.CreatedAt < agora.AddHours(-24))
            .Select(s => new CriticalPointItem(
                "SemConfirmacao",
                "Pendente há mais de 24h",
                $"{s.Client.Name} com {s.Barber.Name} em {s.StartTime:dd/MM HH:mm} ainda não foi confirmado.",
                s.Id)));

        pontos.AddRange(schedulings
            .Where(s => s.Status == "Completed" && s.PaymentStatus == "Unpaid" && s.StartTime < agora.AddDays(-2))
            .Select(s => new CriticalPointItem(
                "PagamentoAtrasado",
                "Pagamento pendente há mais de 2 dias",
                $"{s.Client.Name} concluiu \"{s.ServiceOffer.Name}\" em {s.StartTime:dd/MM} e ainda não pagou.",
                s.Id)));

        foreach (var p in profissionais.Where(p => p.Demanda >= 3))
        {
            var taxaCancelamento = Percentual(p.Cancelados, p.Demanda);
            if (taxaCancelamento > 30m)
            {
                pontos.Add(new CriticalPointItem(
                    "CancelamentoAlto",
                    $"Alta taxa de cancelamento — {p.BarberName}",
                    $"{p.Cancelados} de {p.Demanda} agendamentos cancelados ({taxaCancelamento:0}%) no período.",
                    null));
            }
        }

        return pontos.Take(MaxPontosCriticos).ToList();
    }

    private static List<ServiceAbcItem> MontarCurvaAbc(List<BarberSaaS.Domain.scheduling.scheduling> schedulings)
    {
        var porServico = schedulings
            .Where(s => s.PaymentStatus == "Paid")
            .GroupBy(s => new { s.ServiceOfferId, s.ServiceOffer.Name })
            .Select(g => new { g.Key.ServiceOfferId, g.Key.Name, Revenue = g.Sum(s => s.PriceCharged) })
            .OrderByDescending(x => x.Revenue)
            .ToList();

        var totalReceita = porServico.Sum(x => x.Revenue);
        var acumulado = 0m;
        var curva = new List<ServiceAbcItem>();

        foreach (var item in porServico)
        {
            var percentual = Percentual(item.Revenue, totalReceita);
            acumulado = Math.Round(acumulado + percentual, 1);
            var classe = acumulado <= 80m ? "A" : acumulado <= 95m ? "B" : "C";
            curva.Add(new ServiceAbcItem(item.ServiceOfferId, item.Name, item.Revenue, percentual, acumulado, classe));
        }

        return curva;
    }

    private static decimal Percentual(decimal parte, decimal total) => total == 0 ? 0 : Math.Round(parte * 100m / total, 1);
    private static decimal Percentual(int parte, int total) => total == 0 ? 0 : Math.Round(parte * 100m / total, 1);

    private static string TraduzMetodoPagamento(string metodo) => metodo switch
    {
        "Cartao" => "Cartão",
        _ => metodo,
    };
}
