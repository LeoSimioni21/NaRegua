using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MediatR;
using BarberSaaS.Application.AssinaturasFiliais.Commands;

namespace BarberSaaS.API.Controllers.Webhook
{
    public record MercadoPagoWebhookData([property: JsonPropertyName("id")] string? Id);

    public record MercadoPagoWebhookPayload(
        [property: JsonPropertyName("type")] string? Type,
        [property: JsonPropertyName("action")] string? Action,
        [property: JsonPropertyName("data")] MercadoPagoWebhookData? Data);

    // Recebe as notificações do Mercado Pago sobre assinaturas/pagamentos. Precisa ficar
    // público (o MP chama de fora, sem token nosso) — a autenticidade é validada pela
    // assinatura HMAC no header `x-signature`, não por [Authorize].
    [Route("api/webhooks/mercadopago")]
    [ApiController]
    [AllowAnonymous]
    public class WebhookController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public WebhookController(IMediator mediator, IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> MercadoPago(
            [FromBody] MercadoPagoWebhookPayload? payload,
            [FromQuery] string? topic,
            [FromQuery(Name = "id")] string? legacyId)
        {
            if (!AssinaturaValida(Request, payload?.Data?.Id ?? legacyId))
            {
                return Unauthorized();
            }

            // O MP manda tanto no formato novo (corpo JSON com type/data.id) quanto no
            // formato legado (query string ?topic=...&id=...) dependendo de como o
            // webhook foi configurado no painel — aceita os dois.
            var type = payload?.Type ?? topic;
            var resourceId = payload?.Data?.Id ?? legacyId;

            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(resourceId))
            {
                // Ping de teste do painel do MP, sem recurso de verdade — nada a processar.
                return Ok();
            }

            try
            {
                await _mediator.Send(new ProcessarWebhookMercadoPagoCommand(type, resourceId));
            }
            catch (Exception ex)
            {
                // Nunca devolve erro pro Mercado Pago por causa de um problema nosso — ele
                // reenviaria a notificação em loop. Loga e responde 200 do mesmo jeito;
                // o estado fica desatualizado até a próxima notificação/consulta manual.
                Console.WriteLine($"[Webhook MercadoPago] Falha ao processar notificação {type}/{resourceId}: {ex.Message}");
            }

            return Ok();
        }

        // Valida o header `x-signature` (ts=...,v1=...) contra o segredo do webhook
        // configurado no painel do Mercado Pago. Documentação:
        // https://www.mercadopago.com.br/developers/pt/docs/your-integrations/notifications/webhooks
        // Sem `MercadoPago:WebhookSecret` configurado, pula a validação (só pra permitir
        // testar localmente antes de configurar um webhook de verdade) — logando um aviso.
        private bool AssinaturaValida(HttpRequest request, string? resourceId)
        {
            var secret = _configuration["MercadoPago:WebhookSecret"];
            if (string.IsNullOrWhiteSpace(secret))
            {
                Console.WriteLine("[Webhook MercadoPago] MercadoPago:WebhookSecret não configurado — pulando validação de assinatura (ok em dev, nunca em produção).");
                return true;
            }

            if (!request.Headers.TryGetValue("x-signature", out var signatureHeader) ||
                !request.Headers.TryGetValue("x-request-id", out var requestIdHeader))
            {
                return false;
            }

            string? ts = null, v1 = null;
            foreach (var parte in signatureHeader.ToString().Split(','))
            {
                var kv = parte.Split('=', 2);
                if (kv.Length != 2) continue;
                if (kv[0].Trim() == "ts") ts = kv[1].Trim();
                if (kv[0].Trim() == "v1") v1 = kv[1].Trim();
            }

            if (ts == null || v1 == null)
            {
                return false;
            }

            var manifest = $"id:{resourceId};request-id:{requestIdHeader};ts:{ts};";
            var hash = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(manifest)));

            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(hash), Encoding.UTF8.GetBytes(v1));
        }
    }
}
