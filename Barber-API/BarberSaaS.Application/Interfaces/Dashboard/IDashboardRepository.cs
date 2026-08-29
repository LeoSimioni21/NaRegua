using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Dashboard;

public interface IDashboardRepository
{
    Task<int> CountAppointmentsTodayAsync(int? barberId = null, int? filialId = null);
    Task<decimal> SumRevenueTodayAsync(int? barberId = null, int? filialId = null);
    Task<decimal> SumRevenueMonthAsync(int? barberId = null, int? filialId = null);
    Task<decimal> SumPendingRevenueTodayAsync(int? barberId = null, int? filialId = null);

    // Client não tem FilialId (é agnóstico de filial) — "clientes" de uma barbearia só
    // fazem sentido como "quem já teve pelo menos um agendamento nela".
    Task<int> CountDistinctClientsAsync(int? filialId = null);

    // Faturamento pago, agrupado por ano/mês — usado pelo gráfico de tendência do
    // dashboard. Só devolve os meses que têm pelo menos um pagamento; quem chama preenche
    // os meses "buracos" com zero (ver GetMonthlyRevenueQueryHandler).
    Task<List<(int Year, int Month, decimal Total)>> SumRevenueByMonthAsync(DateTime desde, int? filialId = null);

    // Generaliza SumRevenueTodayAsync/SumRevenueMonthAsync pra uma janela qualquer — usado
    // pelos comparativos período-sobre-período do painel "Hoje" (Faturamento atual vs anterior).
    Task<decimal> SumRevenueInRangeAsync(DateTime from, DateTime toExclusivo, int? barberId = null, int? filialId = null);

    // "Novo" = a PRIMEIRA vez que esse cliente agendou nesta filial (em toda a história, não
    // só no período) caiu dentro da janela informada — não é só "agendou no período".
    Task<int> CountNewClientsInRangeAsync(DateTime from, DateTime toExclusivo, int? filialId = null);

    // Serviço com mais agendamentos (excluindo cancelados) na janela — null se não houve
    // nenhum. Usado no card "Outros indicadores".
    Task<(string? Nome, int Quantidade)> GetServicoMaisVendidoAsync(DateTime from, DateTime toExclusivo, int? barberId = null, int? filialId = null);
}
