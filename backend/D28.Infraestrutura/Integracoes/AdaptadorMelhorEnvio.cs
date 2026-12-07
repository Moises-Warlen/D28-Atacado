using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using D28.Aplicacao.Contratos;
using D28.Dominio.ObjetosDeValor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace D28.Infraestrutura.Integracoes;

/// <summary>
/// Adaptador oficial da API v2 do Melhor Envio — conecta Correios (PAC/SEDEX), J&amp;T Express, Jadlog, Loggi e outras transportadoras.
/// Exige Frete__MelhorEnvioToken e Frete__CepOrigem em variáveis de ambiente; nunca inventa valores ou prazos.
/// </summary>
public sealed class AdaptadorMelhorEnvio(
    HttpClient httpClient,
    IConfiguration configuracao,
    ILogger<AdaptadorMelhorEnvio> logger) : IServicoCotacaoTransportadora
{
    private string? Token => configuracao["Frete:MelhorEnvioToken"] ?? Environment.GetEnvironmentVariable("FRETE_MELHOR_ENVIO_TOKEN");
    private string? CepOrigem => configuracao["Frete:CepOrigem"] ?? Environment.GetEnvironmentVariable("FRETE_CEP_ORIGEM");
    private bool UsarSandbox => string.Equals(
        configuracao["Frete:MelhorEnvioSandbox"] ?? Environment.GetEnvironmentVariable("FRETE_MELHOR_ENVIO_SANDBOX"),
        "true",
        StringComparison.OrdinalIgnoreCase);

    private string UserAgent => configuracao["Frete:MelhorEnvioUserAgent"] ?? "D28 Atacado (contato@d28atacado.com.br)";

    public bool CredenciaisConfiguradas =>
        !string.IsNullOrWhiteSpace(Token) &&
        !string.IsNullOrWhiteSpace(CepOrigem) &&
        new string(CepOrigem.Where(char.IsDigit).ToArray()).Length == 8;

    public async Task<IReadOnlyList<OpcaoFreteTransportadoraDto>> CotarAsync(
        string cepDestino,
        IReadOnlyList<ItemCotacaoTransportadoraDto> itens,
        CancellationToken cancellationToken = default)
    {
        if (!CredenciaisConfiguradas)
            return [];

        var cepOrigemLimpo = new Cep(CepOrigem!).Valor;
        var cepDestinoLimpo = new Cep(cepDestino).Valor;

        var produtosPayload = (itens.Count > 0 ? itens : [new ItemCotacaoTransportadoraDto("pacote-padrao", 25, 10, 30, 0.5m, 150.00m, 1)])
            .Select(i => new
            {
                id = i.Id,
                width = Math.Max(11, i.LarguraCm),
                height = Math.Max(2, i.AlturaCm),
                length = Math.Max(16, i.ComprimentoCm),
                weight = Math.Max(0.1m, i.PesoKg),
                insurance_value = Math.Max(1m, i.ValorSeguro),
                quantity = Math.Max(1, i.Quantidade)
            })
            .ToArray();

        var corpo = new
        {
            from = new { postal_code = cepOrigemLimpo },
            to = new { postal_code = cepDestinoLimpo },
            products = produtosPayload,
            options = new { receipt = false, own_hand = false }
        };

        var url = UsarSandbox
            ? "https://sandbox.melhorenvio.com.br/api/v2/me/shipment/calculate"
            : "https://www.melhorenvio.com.br/api/v2/me/shipment/calculate";

        using var req = new HttpRequestMessage(HttpMethod.Post, url);
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        req.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
        req.Content = new StringContent(JsonSerializer.Serialize(corpo), Encoding.UTF8, "application/json");

        try
        {
            using var resp = await httpClient.SendAsync(req, cancellationToken);
            var json = await resp.Content.ReadAsStringAsync(cancellationToken);

            if (!resp.IsSuccessStatusCode)
            {
                logger.LogWarning("Melhor Envio retornou HTTP {Status} na cotação para CEP {Cep}: {Corpo}",
                    (int)resp.StatusCode, cepDestinoLimpo, json.Length > 400 ? json[..400] : json);
                return [];
            }

            return ParsearResposta(json);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Falha de comunicação ao cotar frete no Melhor Envio para CEP {Cep}.", cepDestinoLimpo);
            return [];
        }
    }

    public static IReadOnlyList<OpcaoFreteTransportadoraDto> ParsearResposta(string json)
    {
        var opcoes = new List<OpcaoFreteTransportadoraDto>();
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
            return opcoes;

        foreach (var item in doc.RootElement.EnumerateArray())
        {
            if (item.TryGetProperty("error", out var erroEl) && erroEl.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(erroEl.GetString()))
                continue;

            var precoTexto = ObterTexto(item, "custom_price") ?? ObterTexto(item, "price");
            if (!decimal.TryParse(precoTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out var preco) || preco <= 0)
                continue;

            var idServico = item.TryGetProperty("id", out var idEl) ? idEl.ToString() : string.Empty;
            var nomeServico = ObterTexto(item, "name") ?? "Entrega";
            var transportadora = item.TryGetProperty("company", out var compEl)
                ? ObterTexto(compEl, "name") ?? "Transportadora"
                : "Transportadora";

            var prazo = ObterInteiro(item, "custom_delivery_time") ?? ObterInteiro(item, "delivery_time") ?? 0;

            opcoes.Add(new OpcaoFreteTransportadoraDto(
                CodigoServicoExterno: $"melhorenvio:{idServico}",
                Transportadora: transportadora,
                NomeServico: nomeServico,
                Valor: decimal.Round(preco, 2, MidpointRounding.AwayFromZero),
                PrazoEstimadoDias: Math.Max(0, prazo)));
        }

        return opcoes.OrderBy(o => o.Valor).ToList();
    }

    private static string? ObterTexto(JsonElement el, string prop) =>
        el.TryGetProperty(prop, out var v) && v.ValueKind != JsonValueKind.Null
            ? (v.ValueKind == JsonValueKind.String ? v.GetString() : v.ToString())
            : null;

    private static int? ObterInteiro(JsonElement el, string prop) =>
        el.TryGetProperty(prop, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n)
            ? n
            : null;
}
