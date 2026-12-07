using D28.API.Configuracoes;
using D28.Aplicacao.CasosDeUso.Clientes;
using D28.Aplicacao.DTOs.Clientes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace D28.API.Controllers;

[ApiController]
[Route("api/autenticacao")]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitAutenticacao)]
public sealed class AutenticacaoController(
    ServicoClientesAutenticacao servico,
    IHostEnvironment ambiente) : ControllerBase
{
    [HttpPost("cadastro-cliente")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RespostaAutenticacaoClienteDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<RespostaAutenticacaoClienteDto>> CadastrarCliente(
        [FromBody] CadastroClienteEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var resposta = await servico.CadastrarClienteAsync(entrada, cancellationToken);
        return Created("/api/clientes/me", resposta);
    }

    [HttpPost("entrar-cliente")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RespostaAutenticacaoClienteDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RespostaAutenticacaoClienteDto>> EntrarCliente(
        [FromBody] LoginEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var resposta = await servico.EntrarClienteAsync(entrada, cancellationToken);
        return Ok(resposta);
    }

    [HttpPost("entrar-admin")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RespostaAutenticacaoAdminDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RespostaAutenticacaoAdminDto>> EntrarAdmin(
        [FromBody] LoginEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var resposta = await servico.EntrarAdminAsync(entrada, cancellationToken);
        return Ok(resposta);
    }

    [HttpPost("recuperar-senha")]
    [AllowAnonymous]
    public async Task<IActionResult> SolicitarRecuperacaoSenha(
        [FromBody] SolicitarRecuperacaoSenhaEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var token = await servico.SolicitarRecuperacaoSenhaAsync(entrada, cancellationToken);

        return Ok(new
        {
            mensagem = "Se o e-mail estiver cadastrado, enviaremos as instruções para redefinição de senha.",
            tokenDesenvolvimento = ambiente.IsDevelopment() ? token : null
        });
    }

    [HttpPost("redefinir-senha")]
    [AllowAnonymous]
    public async Task<IActionResult> RedefinirSenha(
        [FromBody] RedefinirSenhaEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        await servico.RedefinirSenhaAsync(entrada, cancellationToken);
        return Ok(new { mensagem = "Senha redefinida com sucesso." });
    }
}
