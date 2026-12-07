using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using D28.API.Configuracoes;
using D28.Aplicacao.CasosDeUso.Compras;
using D28.Aplicacao.DTOs.Compras;
using D28.Dominio.Comum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace D28.API.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitGeral)]
public sealed class PedidosController(ServicoPedidosPagamentos servico) : ControllerBase
{
    [HttpPost("checkout")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaCliente)]
    [ProducesResponseType(typeof(PedidoResumoDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<PedidoResumoDto>> FinalizarCheckout(
        [FromBody] CheckoutEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var chaveSessao = Request.Headers["X-Sessao-Carrinho"].FirstOrDefault() ?? string.Empty;
        var pedido = await servico.FinalizarCheckoutAsync(chaveSessao, entrada, cancellationToken);
        return Created($"/api/pedidos/{pedido.Id}", pedido);
    }

    [HttpGet("meus")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaCliente)]
    [ProducesResponseType(typeof(IReadOnlyList<PedidoResumoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PedidoResumoDto>>> ListarMeusPedidos(CancellationToken cancellationToken) =>
        Ok(await servico.ListarMeusPedidosAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PedidoResumoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PedidoResumoDto>> ObterPorId(Guid id, CancellationToken cancellationToken) =>
        Ok(await servico.ObterPedidoPorIdAsync(id, cancellationToken));
}

[ApiController]
[Route("api/pagamentos")]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitGeral)]
public sealed class PagamentosController(ServicoPedidosPagamentos servico) : ControllerBase
{
    private static readonly JsonSerializerOptions OpcoesJson = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [HttpPost("webhook/{provedor}")]
    [AllowAnonymous]
    public async Task<IActionResult> ReceberWebhook(string provedor, CancellationToken cancellationToken)
    {
        using var leitor = new StreamReader(Request.Body, Encoding.UTF8);
        var payloadBruto = await leitor.ReadToEndAsync(cancellationToken);

        var assinatura = Request.Headers["X-Assinatura-Webhook"].FirstOrDefault()
            ?? Request.Headers["x-signature"].FirstOrDefault();

        var entrada = JsonSerializer.Deserialize<WebhookPagamentoEntradaDto>(payloadBruto, OpcoesJson)
            ?? throw new ExcecaoValidacaoDominio("Payload do webhook de pagamento inválido.");

        var processado = await servico.ProcessarWebhookPagamentoAsync(
            payloadBruto, assinatura, entrada, cancellationToken);

        return Ok(new
        {
            provedor,
            processado,
            mensagem = processado
                ? "Notificação de pagamento processada com sucesso."
                : "Notificação já havia sido processada anteriormente (idempotente)."
        });
    }
}
