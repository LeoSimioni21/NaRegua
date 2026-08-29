using System;
using System.Collections.Generic;

namespace BarberSaaS.Application.Dashboard.DTOs;

public record DashboardAnalyticsResponse
(
    DateTime From,
    DateTime To,
    int TotalAgendamentos,
    List<StatusBreakdownItem> StatusBreakdown,
    List<PaymentBreakdownItem> PaymentBreakdown,
    List<ProfessionalPerformanceItem> Profissionais,
    List<CriticalPointItem> PontosCriticos,
    List<ServiceAbcItem> CurvaAbc
);
