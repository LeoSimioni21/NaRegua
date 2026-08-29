using MediatR;

namespace BarberSaaS.Application.WorkSchedules.Commands;

public record RemoveFolgaCommand(int FolgaId, int FilialId) : IRequest;
