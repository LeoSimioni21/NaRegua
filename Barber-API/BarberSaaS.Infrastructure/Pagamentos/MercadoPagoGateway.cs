using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using BarberSaaS.Application.Interfaces.Pagamento;

namespace BarberSaaS.Infrastructure.Pagamentos;

// Implementação via HttpClient puro contra a REST API do Mercado Pago
// (https://api.mercadopago.com), em vez do SDK oficial — o SDK tem suporte incompleto/
// inconsistente entre versões pra Preapproval (assinatura recorrente), que é o recurso
// central desta feature. HttpClient dá controle total sobre o payload e é trivial de
// substituir por um fake nos testes (ver IMercadoPagoGateway).
//
// IMPORTANTE: os nomes de campo usados aqui refletem a documentação pública do Mercado
// Pago para Preapproval (https://www.mercadopago.com.br/developers/pt/reference/subscriptions).
// Antes de operar em produção, valide contra uma chamada real em sandbox — a API de
// terceiros pode ter mudado desde o treinamento deste código.
public class MercadoPagoGateway : IMercadoPagoGateway
{
    private const string BaseUrl = "https://api.mercadopago.com";

    private readonly HttpClient _httpClient;
    private readonly string _accessToken;

    public MercadoPagoGateway(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;

        var accessToken = configuration["MercadoPago:AccessToken"];
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new InvalidOperationException(
                "MercadoPago:AccessToken não configurado em appsettings. Crie uma aplicação de teste no Mercado Pago e cole o Access Token de sandbox.");
        }

        _accessToken = accessToken;
    }

    private void AplicarAutenticacao(HttpRequestMessage request)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
    }

    public async Task<PreapprovalResult> CriarAssinaturaAsync(
        string cardToken,
        string payerEmail,
        decimal valorMensal,
        string motivo,
        string externalReference)
    {
        var payload = new
        {
            reason = motivo,
            external_reference = externalReference,
            payer_email = payerEmail,
            card_token_id = cardToken,
            status = "authorized",
            auto_recurring = new
            {
                frequency = 1,
                frequency_type = "months",
                transaction_amount = valorMensal,
                currency_id = "BRL",
            },
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}/preapproval")
        {
            Content = JsonContent.Create(payload),
        };
        AplicarAutenticacao(request);

        using var response = await _httpClient.SendAsync(request);
        var corpo = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new MercadoPagoException($"Falha ao criar assinatura no Mercado Pago ({(int)response.StatusCode}): {corpo}");
        }

        var dto = JsonSerializer.Deserialize<PreapprovalDto>(corpo, JsonOpts)
            ?? throw new MercadoPagoException("Resposta inesperada do Mercado Pago ao criar assinatura.");

        return new PreapprovalResult(dto.Id, dto.Status);
    }

    public async Task CancelarAssinaturaAsync(string preapprovalId)
    {
        var payload = new { status = "cancelled" };

        using var request = new HttpRequestMessage(HttpMethod.Put, $"{BaseUrl}/preapproval/{preapprovalId}")
        {
            Content = JsonContent.Create(payload),
        };
        AplicarAutenticacao(request);

        using var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var corpo = await response.Content.ReadAsStringAsync();
            throw new MercadoPagoException($"Falha ao cancelar assinatura no Mercado Pago ({(int)response.StatusCode}): {corpo}");
        }
    }

    public async Task<PreapprovalResult> BuscarAssinaturaAsync(string preapprovalId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/preapproval/{preapprovalId}");
        AplicarAutenticacao(request);

        using var response = await _httpClient.SendAsync(request);
        var corpo = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new MercadoPagoException($"Falha ao buscar assinatura no Mercado Pago ({(int)response.StatusCode}): {corpo}");
        }

        var dto = JsonSerializer.Deserialize<PreapprovalDto>(corpo, JsonOpts)
            ?? throw new MercadoPagoException("Resposta inesperada do Mercado Pago ao buscar assinatura.");

        return new PreapprovalResult(dto.Id, dto.Status);
    }

    public async Task<PagamentoResult> BuscarPagamentoAsync(string paymentId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/v1/payments/{paymentId}");
        AplicarAutenticacao(request);

        using var response = await _httpClient.SendAsync(request);
        var corpo = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new MercadoPagoException($"Falha ao buscar pagamento no Mercado Pago ({(int)response.StatusCode}): {corpo}");
        }

        var dto = JsonSerializer.Deserialize<PagamentoDto>(corpo, JsonOpts)
            ?? throw new MercadoPagoException("Resposta inesperada do Mercado Pago ao buscar pagamento.");

        return new PagamentoResult(dto.Id, dto.Status, dto.PreapprovalId);
    }

    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    private record PreapprovalDto(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("status")] string Status);

    private record PagamentoDto(
        [property: JsonPropertyName("id"), JsonConverter(typeof(FlexivelParaStringConverter))] string Id,
        [property: JsonPropertyName("status")] string Status,
        [property: JsonPropertyName("preapproval_id")] string? PreapprovalId);

    // O `id` de pagamento no Mercado Pago vem como número no JSON (ex: 1317426147), mas
    // tratamos como string internamente (mesmo padrão do PreapprovalId, que já é string) —
    // evita quebrar a desserialização por causa do tipo do campo.
    private class FlexivelParaStringConverter : JsonConverter<string>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            reader.TokenType == JsonTokenType.Number ? reader.GetInt64().ToString() : reader.GetString();

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value);
    }
}

public class MercadoPagoException : Exception
{
    public MercadoPagoException(string message) : base(message)
    {
    }
}
