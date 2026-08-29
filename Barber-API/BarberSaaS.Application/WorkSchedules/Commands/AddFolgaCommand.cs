using MediatR;
using BarberSaaS.Application.WorkSchedules.DTOs;

namespace BarberSaaS.Application.WorkSchedules.Commands;

public record AddFolgaCommand(int BarberId, int FilialId, AddFolgaRequest Request) : IRequest<FolgaResponse>;
