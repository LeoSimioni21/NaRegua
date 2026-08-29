using System;
using System.Collections.Generic;

namespace BarberSaaS.Application.WorkSchedules.DTOs;

// Um item por dia da semana em que o profissional atende. Dia sem item = não atende
// (folga fixa semanal) — diferente de Folga, que é uma exceção pontual numa data específica.
public record HorarioSemanalItem(DayOfWeek DiaDaSemana, TimeSpan HoraInicio, TimeSpan HoraFim);

public record FolgaResponse(int Id, DateTime Data, string? Motivo);

public record WorkScheduleResponse(int BarberId, string BarberName, List<HorarioSemanalItem> Horarios, List<FolgaResponse> Folgas);

public record UpdateWorkScheduleRequest(List<HorarioSemanalItem> Horarios);

public record AddFolgaRequest(DateTime Data, string? Motivo);
