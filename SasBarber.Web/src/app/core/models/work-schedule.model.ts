// diaDaSemana usa o mesmo valor de Date.getDay() (0 = Domingo ... 6 = Sábado) — é como o
// backend serializa o enum DayOfWeek do .NET, então não precisa de nenhuma tradução.
export interface HorarioSemanalItem {
  diaDaSemana: number;
  horaInicio: string; // "HH:mm:ss"
  horaFim: string;
}

export interface Folga {
  id: number;
  data: string; // ISO (yyyy-MM-dd ou com horário)
  motivo?: string;
}

export interface WorkSchedule {
  barberId: number;
  barberName: string;
  horarios: HorarioSemanalItem[];
  folgas: Folga[];
}

export interface UpdateWorkScheduleRequest {
  horarios: HorarioSemanalItem[];
}

export interface AddFolgaRequest {
  data: string;
  motivo?: string;
}
