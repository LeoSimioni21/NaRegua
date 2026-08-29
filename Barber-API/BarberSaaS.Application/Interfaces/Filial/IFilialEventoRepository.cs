using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarberSaaS.Application.Interfaces.Filial;

public interface IFilialEventoRepository
{
    Task AddAsync(BarberSaaS.Domain.Filiais.FilialEvento evento);
    Task SaveChangesAsync();

    Task<int> CountAsync(int filialId, string tipoEvento, DateTime desde);

    // Contagem por dia (últimos N dias) — base do gráfico de tendência.
    Task<Dictionary<DateTime, int>> SerieDiariaAsync(int filialId, string tipoEvento, DateTime desde);

    // Média de visualizações por filial, entre todas as outras filiais ativas, no período.
    Task<double> MediaVisualizacoesOutrasFiliaisAsync(int filialIdExcluir, DateTime desde);

    Task<int> ContarFiliaisInternasAtivasAsync(int filialIdExcluir);

    // Agendamentos criados nessa filial no período — só faz sentido pra Interna.
    Task<int> ContarAgendamentosCriadosAsync(int filialId, DateTime desde);

    // Agendamentos criados / visualizações, observado nas filiais do Plano Completo —
    // usado como taxa de conversão de referência. Null se não há dados suficientes.
    Task<double?> TaxaConversaoInternaAsync(DateTime desde);
}
