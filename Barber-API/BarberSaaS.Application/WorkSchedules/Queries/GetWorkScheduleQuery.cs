using MediatR;
using BarberSaaS.Application.WorkSchedules.DTOs;

namespace BarberSaaS.Application.WorkSchedules.Queries;

public record GetWorkScheduleQuery(int BarberId, int FilialId) : IRequest<WorkScheduleResponse>;
