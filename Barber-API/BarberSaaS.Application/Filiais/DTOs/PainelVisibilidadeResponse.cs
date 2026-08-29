using System;
using System.Collections.Generic;

namespace BarberSaaS.Application.Filiais.DTOs;

public record SeriePontoResponse(DateTime Dia, int Quantidade);

// Painel de visibilidade — "quanta gente o marketplace trouxe pra você". É o que o
// Plano Básico (Externa) enxerga em vez de agenda/dashboard completo. Filiais Internas
// também recebem esse dado (como bônus), mas com foco na agenda de verdade.
public record PainelVisibilidadeResponse(
    string IntegrationType,
    int Visualizacoes30d,
    int CliquesAgendarExterno30d,
    int AgendamentosGerados30d,
    List<SeriePontoResponse> SerieVisualizacoes,
    double MediaVisualizacoesRegiao,
    int FiliaisComPlanoCompleto,
    int? AgendamentosPerdidosEstimados
);
