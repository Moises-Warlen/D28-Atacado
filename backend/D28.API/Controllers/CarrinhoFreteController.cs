using D28.API.Configuracoes;
using D28.Aplicacao.CasosDeUso.Compras;
using D28.Aplicacao.DTOs.Compras;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace D28.API.Controllers;

[ApiController]
[Route("api/carrinho")]
[AllowAnonymous]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitGeral)]
public sealed class CarrinhoController(ServicoCarrinho servico) : ControllerBase
{
    private string ObterChaveSessao() =>
        Request.Headers["X-Sessao-Carrinho"].FirstOrDefault() ?? string.Empty;

    [HttpGet]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CarrinhoDto>> Obter(CancellationToken cancellationToken) =>
        Ok(await servico.ObterCarrinhoAsync(ObterChaveSessao(), cancellationToken));

    [HttpPost("itens")]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CarrinhoDto>> AdicionarItem(
        [FromBody] AdicionarItemCarrinhoEntradaDto entrada,
        CancellationToken cancellationToken) =>
        Ok(await servico.AdicionarItemAsync(ObterChaveSessao(), entrada, cancellationToken));

    [HttpPut("itens/{itemId:guid}")]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CarrinhoDto>> AtualizarQuantidade(
        Guid itemId,
        [FromBody] AtualizarQuantidadeItemCarrinhoEntradaDto entrada,
        CancellationToken cancellationToken) =>
        Ok(await servico.AtualizarQuantidadeItemAsync(ObterChaveSessao(), itemId, entrada.Quantidade, cancellationToken));

    [HttpDelete("itens/{itemId:guid}")]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CarrinhoDto>> RemoverItem(Guid itemId, CancellationToken cancellationToken) =>
        Ok(await servico.RemoverItemAsync(ObterChaveSessao(), itemId, cancellationToken));

    [HttpPost("cupom")]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CarrinhoDto>> AplicarCupom(
        [FromBody] AplicarCupomEntradaDto entrada,
        CancellationToken cancellationToken) =>
        Ok(await servico.AplicarCupomAsync(ObterChaveSessao(), entrada.Codigo, cancellationToken));

    [HttpDelete("cupom")]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CarrinhoDto>> RemoverCupom(CancellationToken cancellationToken) =>
        Ok(await servico.RemoverCupomAsync(ObterChaveSessao(), cancellationToken));
}

[ApiController]
[Route("api/frete")]
[AllowAnonymous]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitGeral)]
public sealed class FreteController(ServicoFrete servico) : ControllerBase
{
    [HttpGet("cep/{cep}")]
    public async Task<IActionResult> ConsultarCep(string cep, CancellationToken cancellationToken) =>
        Ok(await servico.ConsultarCepAsync(cep, cancellationToken));

    [HttpPost("cotar")]
    [ProducesResponseType(typeof(RespostaCotacaoFreteDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RespostaCotacaoFreteDto>> Cotar(
        [FromBody] CotacaoFreteEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var chaveSessao = Request.Headers["X-Sessao-Carrinho"].FirstOrDefault();
        return Ok(await servico.CotarFreteAsync(entrada, chaveSessao, cancellationToken));
    }
}
