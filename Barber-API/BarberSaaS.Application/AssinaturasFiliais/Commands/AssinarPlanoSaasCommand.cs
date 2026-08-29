using MediatR;
using BarberSaaS.Application.AssinaturasFiliais.DTOs;

namespace BarberSaaS.Application.AssinaturasFiliais.Commands;

// Cobre tanto a primeira assinatura quanto upgrade/downgrade — do ponto de vista do
// domínio é sempre "quero que minha filial fique no plano X agora", então os dois casos
// caem no mesmo comando (evita duplicar a lógica de cancelar-o-antigo-e-criar-o-novo).
public record AssinarPlanoSaasCommand(int FilialId, int PayerUserId, string PayerEmail, AssinarPlanoRequest Request)
    : IRequest<AssinaturaFilialResponse>;
