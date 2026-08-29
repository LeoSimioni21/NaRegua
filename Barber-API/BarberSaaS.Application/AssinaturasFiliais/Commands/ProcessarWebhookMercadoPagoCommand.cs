using MediatR;

namespace BarberSaaS.Application.AssinaturasFiliais.Commands;

// `Type`/`ResourceId` vêm da notificação do Mercado Pago (`type`/`data.id` no corpo do
// webhook) — nunca confiamos em mais nada do payload além disso; o handler relê o recurso
// de verdade direto na API do Mercado Pago antes de decidir qualquer coisa.
public record ProcessarWebhookMercadoPagoCommand(string Type, string ResourceId) : IRequest;
