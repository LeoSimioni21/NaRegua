using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BarberSaaS.API.Extensions;
using BarberSaaS.Application.Dashboard.DTOs;
using BarberSaaS.Application.Dashboard.Queries;

namespace BarberSaaS.API.Controllers.Dashboard
{
    [Route("api/dashboard")]
    [ApiController]
    [Authorize(Roles = "Admin,Barber")]
    public class DashboardController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            try
            {
                var barberId = User.IsInRole("Barber") ? this.GetCurrentUserId() : (int?)null;
                var filialId = this.GetCurrentFilialId();
                var result = await _mediator.Send(new GetDashboardSummaryQuery(barberId, filialId));
                return Ok(User.IsInRole("Barber") ? OcultarFaturamento(result) : result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao carregar o painel.", detalhe = ex.Message });
            }
        }

        [HttpGet("analytics")]
        public async Task<IActionResult> GetAnalytics([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            try
            {
                var barberId = User.IsInRole("Barber") ? this.GetCurrentUserId() : (int?)null;
                var filialId = this.GetCurrentFilialId();

                var dataFinal = (to ?? DateTime.Today).Date;
                var dataInicial = (from ?? dataFinal.AddDays(-29)).Date;

                var result = await _mediator.Send(new GetDashboardAnalyticsQuery(dataInicial, dataFinal, barberId, filialId));
                return Ok(User.IsInRole("Barber") ? OcultarFaturamento(result) : result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao carregar os indicadores.", detalhe = ex.Message });
            }
        }

        // Painel "Hoje": agenda do dia, próximo atendimento e comparativos período-sobre-
        // período (Hoje/Semana/Mês) — alimenta a home do Admin/Barber.
        [HttpGet("hoje")]
        public async Task<IActionResult> GetHoje([FromQuery] string periodo = "Hoje")
        {
            try
            {
                var periodoValido = periodo is "Hoje" or "Semana" or "Mes" ? periodo : "Hoje";
                var barberId = User.IsInRole("Barber") ? this.GetCurrentUserId() : (int?)null;
                var filialId = this.GetCurrentFilialId();

                var result = await _mediator.Send(new GetDashboardHojeQuery(periodoValido, barberId, filialId));
                return Ok(User.IsInRole("Barber") ? OcultarFaturamento(result) : result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao carregar o painel de hoje.", detalhe = ex.Message });
            }
        }

        // Faturamento é dado sensível de dono — diferente de /summary e /analytics (que o
        // Barber também acessa, só com o dinheiro zerado), aqui nem devolve o endpoint.
        [Authorize(Roles = "Admin")]
        [HttpGet("monthly-revenue")]
        public async Task<IActionResult> GetMonthlyRevenue()
        {
            try
            {
                var filialId = this.GetCurrentFilialId();
                var result = await _mediator.Send(new GetMonthlyRevenueQuery(filialId));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao carregar o faturamento mensal.", detalhe = ex.Message });
            }
        }

        // Barbeiro vê agenda/organização, nunca quanto o dono fatura — zera/remove todo
        // campo de dinheiro antes de devolver pra esse papel (o resto do endpoint, com o
        // isolamento por filial/barbeiro, continua igual pros dois papéis).
        private static DashboardSummaryResponse OcultarFaturamento(DashboardSummaryResponse r) =>
            r with { RevenueToday = 0, RevenueMonth = 0, PendingRevenueToday = 0 };

        private static DashboardAnalyticsResponse OcultarFaturamento(DashboardAnalyticsResponse r) =>
            r with
            {
                PaymentBreakdown = new(),
                CurvaAbc = new(),
                Profissionais = r.Profissionais.Select(p => p with { Faturamento = 0 }).ToList(),
            };

        private static DashboardHojeResponse OcultarFaturamento(DashboardHojeResponse r) =>
            r with
            {
                RecebidoHoje = 0,
                AReceberHoje = 0,
                Faturamento = r.Faturamento with { Valor = 0, PercentualVsAnterior = null },
                AgendaHoje = r.AgendaHoje.Select(i => i with { PriceCharged = 0 }).ToList(),
                ProximoAtendimento = r.ProximoAtendimento is null ? null : r.ProximoAtendimento with { PriceCharged = 0 },
            };
    }
}
