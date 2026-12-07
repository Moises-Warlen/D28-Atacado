using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using D28.Aplicacao.Contratos;
using D28.Dominio.Enumeradores;
using D28.Dominio.ObjetosDeValor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace D28.Infraestrutura.Integracoes;

public sealed class ServicoConsultaCepViaCep(HttpClient httpClient, ILogger<ServicoConsultaCepViaCep> logger) : IServicoConsultaCep
{
    private sealed record ViaCepResposta(
        string? Cep,
        string? Logradouro,
        string? Complemento,
        string? Bairro,
        string? Localidade,
        string? Uf,
        bool? Erro);

    public async Task<EnderecoCepDto?> ConsultarAsync(string cep, CancellationToken cancellationToken = default)
    {
        var cepLimpo = new Cep(cep).Valor;
        try
        {
            var resp = await httpClient.GetFromJsonAsync<ViaCepResposta>(
                $"https://viacep.com.br/ws/{cepLimpo}/json/", cancellationToken);

            if (resp is null || resp.Erro == true || string.IsNullOrWhiteSpace(resp.Localidade))
                return null;

            return new EnderecoCepDto(
                cepLimpo,
                resp.Logradouro ?? string.Empty,
                resp.Complemento ?? string.Empty,
                resp.Bairro ?? string.Empty,
                resp.Localidade,
                resp.Uf ?? string.Empty);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Falha ao consultar CEP {Cep} no serviço ViaCEP.", cepLimpo);
            return null;
        }
    }
}

/// <summary>
/// Adaptador de gateway de pagamento compatível com Mercado Pago / provedor REST configurado por variáveis de ambiente.
/// Nunca simula aprovação automática de pagamentos.
/// </summary>
public sealed class AdaptadorGatewayPagamentoMercadoPago(
    HttpClient httpClient,
    IConfiguration configuracao,
    ILogger<AdaptadorGatewayPagamentoMercadoPago> logger) : IGatewayPagamento
{
    public string NomeProvedor => configuracao["Pagamento:Provedor"] ?? "MercadoPago";

    private string? AccessToken => configuracao["Pagamento:AccessToken"] ?? Environment.GetEnvironmentVariable("PAGAMENTO_ACCESS_TOKEN");
    private string? WebhookSecret => configuracao["Pagamento:WebhookSecret"] ?? Environment.GetEnvironmentVariable("PAGAMENTO_WEBHOOK_SECRET");

    public bool CredenciaisConfiguradas => !string.IsNullOrWhiteSpace(AccessToken);

    public async Task<ResultadoCobrancaGateway> CriarCobrancaAsync(
        SolicitacaoCobrancaGateway solicitacao,
        CancellationToken cancellationToken = default)
    {
        if (!CredenciaisConfiguradas)
        {
            // Regra de integridade: não aprova pagamento fictício. Mantém cobrança pendente aguardando configuração real.
            logger.LogWarning("Credenciais do gateway {Provedor} não configuradas. Cobrança do pedido {NumeroPedido} mantida como Pendente.",
                NomeProvedor, solicitacao.NumeroPedido);

            return new ResultadoCobrancaGateway(
                IntegracaoConfigurada: false,
                Provedor: NomeProvedor,
                ReferenciaExterna: $"PENDENTE-CONFIG-{solicitacao.PedidoId:N}",
                StatusInicial: StatusPagamento.Pendente,
                ExpiraEmUtc: DateTime.UtcNow.AddHours(24),
                Mensagem: "Gateway de pagamento sem credenciais configuradas no servidor. Configure Pagamento__AccessToken para emissão real.");
        }

        var idempotencia = solicitacao.PedidoId.ToString("N");
        var paymentMethodId = solicitacao.Metodo switch
        {
            MetodoPagamento.Pix => "pix",
            MetodoPagamento.CartaoDebito => "debvisa",
            _ => "credit_card"
        };

        var payload = new Dictionary<string, object?>
        {
            ["transaction_amount"] = solicitacao.Valor,
            ["description"] = $"D28 Atacado — Pedido {solicitacao.NumeroPedido}",
            ["payment_method_id"] = paymentMethodId,
            ["external_reference"] = solicitacao.PedidoId.ToString(),
            ["installments"] = solicitacao.Parcelas,
            ["payer"] = new
            {
                email = solicitacao.EmailPagador,
                first_name = solicitacao.NomePagador
            }
        };

        if (!string.IsNullOrWhiteSpace(solicitacao.TokenCartao))
            payload["token"] = solicitacao.TokenCartao;

        using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.mercadopago.com/v1/payments");
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AccessToken);
        req.Headers.Add("X-Idempotency-Key", idempotencia);
        req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var resp = await httpClient.SendAsync(req, cancellationToken);
        var corpo = await resp.Content.ReadAsStringAsync(cancellationToken);

        if (!resp.IsSuccessStatusCode)
        {
            logger.LogError("Erro ao criar cobrança no gateway {Provedor} (HTTP {Status}): {Corpo}",
                NomeProvedor, (int)resp.StatusCode, corpo);

            return new ResultadoCobrancaGateway(
                IntegracaoConfigurada: true,
                Provedor: NomeProvedor,
                ReferenciaExterna: $"ERRO-{solicitacao.PedidoId:N}",
                StatusInicial: StatusPagamento.Recusado,
                Mensagem: $"Falha ao gerar cobrança no provedor ({(int)resp.StatusCode}).");
        }

        using var doc = JsonDocument.Parse(corpo);
        var raiz = doc.RootElement;
        var referencia = raiz.TryGetProperty("id", out var idEl) ? idEl.ToString() : idempotencia;
        var statusTexto = raiz.TryGetProperty("status", out var stEl) ? stEl.GetString() : "pending";

        string? pixCopiaCola = null;
        string? pixQrBase64 = null;
        if (raiz.TryGetProperty("point_of_interaction", out var poi) &&
            poi.TryGetProperty("transaction_data", out var td))
        {
            if (td.TryGetProperty("qr_code", out var qr)) pixCopiaCola = qr.GetString();
            if (td.TryGetProperty("qr_code_base64", out var qr64)) pixQrBase64 = qr64.GetString();
        }

        var statusMapeado = statusTexto?.ToLowerInvariant() switch
        {
            "approved" => StatusPagamento.Aprovado,
            "authorized" => StatusPagamento.Autorizado,
            "rejected" => StatusPagamento.Recusado,
            "cancelled" => StatusPagamento.Cancelado,
            _ => StatusPagamento.Pendente
        };

        return new ResultadoCobrancaGateway(
            IntegracaoConfigurada: true,
            Provedor: NomeProvedor,
            ReferenciaExterna: referencia,
            StatusInicial: statusMapeado,
            CodigoPixCopiaCola: pixCopiaCola,
            QrCodePixBase64: pixQrBase64,
            ExpiraEmUtc: DateTime.UtcNow.AddMinutes(30));
    }

    public bool ValidarAssinaturaWebhook(string payloadBruto, string? assinaturaRecebida)
    {
        if (string.IsNullOrWhiteSpace(WebhookSecret))
            return false; // Nunca aceita webhook sem segredo configurado

        if (string.IsNullOrWhiteSpace(assinaturaRecebida))
            return false;

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(WebhookSecret));
        var hashCalculado = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payloadBruto)));
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(hashCalculado.ToLowerInvariant()),
            Encoding.UTF8.GetBytes(assinaturaRecebida.Trim().ToLowerInvariant()));
    }
}
