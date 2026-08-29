using System;
using System.Collections.Generic;

namespace BarberSaaS.Application.Dashboard.DTOs;

public record AgendaHojeItem(
    int Id,
    DateTime StartTime,
    DateTime EndTime,
    string ClientName,
    string BarberName,
    string ServiceName,
    string Status,
    decimal PriceCharged
);

// PercentualVsAnterior é null quando o período anterior foi zero — "cresceu de 0 pra X" não
// é uma porcentagem que signifique nada; o front mostra "novo"/sem selo em vez de "∞%".
public record ComparativoPeriodo(decimal Valor, decimal? PercentualVsAnterior);

public record ServicoMaisVendidoItem(string Nome, int Quantidade);

public record DashboardHojeResponse(
    int AgendamentosHoje,
    int AtendidosHoje,
    decimal RecebidoHoje,
    decimal AReceberHoje,
    int TotalClientes,
    List<AgendaHojeItem> AgendaHoje,
    AgendaHojeItem? ProximoAtendimento,
    string Periodo,
    ComparativoPeriodo Faturamento,
    ComparativoPeriodo Atendimentos,
    ComparativoPeriodo ClientesNovos,
    ComparativoPeriodo Cancelamentos,
    ServicoMaisVendidoItem? ServicoMaisVendido
);
