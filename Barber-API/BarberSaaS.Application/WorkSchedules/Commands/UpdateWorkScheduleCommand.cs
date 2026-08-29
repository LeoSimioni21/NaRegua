using MediatR;
using BarberSaaS.Application.WorkSchedules.DTOs;

namespace BarberSaaS.Application.WorkSchedules.Commands;

public record UpdateWorkScheduleCommand(int BarberId, int FilialId, UpdateWorkScheduleRequest Request) : IRequest<WorkScheduleResponse>;
