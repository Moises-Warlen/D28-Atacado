using D28.API.Configuracoes;
using D28.Aplicacao.CasosDeUso.Clientes;
using D28.Aplicacao.Comum;
using D28.Aplicacao.DTOs.Clientes;
using D28.Dominio.Enumeradores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace D28.API.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize(Policy = ConfiguracaoApi.PoliticaCliente)]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitGeral)]
public sealed class ClientesController(ServicoClientesAutenticacao servico) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType(typeof(ClienteResumoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ClienteResumoDto>> ObterMeuPerfil(CancellationToken cancellationToken)
    {
        return Ok(await servico.ObterMeuPerfilAsync(cancellationToken));
    }

    [HttpPut("me")]
    [ProducesResponseType(typeof(ClienteResumoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ClienteResumoDto>> AtualizarMeusDados(
        [FromBody] AtualizarDadosClienteEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        return Ok(await servico.AtualizarMeusDadosAsync(entrada, cancellationToken));
    }

    [HttpPost("me/enderecos")]
    [ProducesResponseType(typeof(EnderecoSaidaDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<EnderecoSaidaDto>> AdicionarEndereco(
        [FromBody] EnderecoEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var criado = await servico.AdicionarEnderecoAsync(entrada, cancellationToken);
        return Created($"/api/clientes/me/enderecos/{criado.Id}", criado);
    }
}

[ApiController]
[Route("api/admin/clientes")]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitGeral)]
public sealed class AdminClientesController(ServicoClientesAutenticacao servico) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminOperador)]
    [ProducesResponseType(typeof(PaginaResultado<ClienteResumoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginaResultado<ClienteResumoDto>>> Listar(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        [FromQuery] StatusCliente? status = null,
        [FromQuery] string? busca = null,
        CancellationToken cancellationToken = default)
    {
        var resultado = await servico.ListarClientesAdminAsync(
            new FiltroPaginacao(pagina, tamanhoPagina), status, busca, cancellationToken);
        return Ok(resultado);
    }

    [HttpPost("{id:guid}/aprovar")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    [ProducesResponseType(typeof(ClienteResumoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ClienteResumoDto>> Aprovar(
        Guid id,
        [FromBody] DecisaoAprovacaoClienteEntradaDto? entrada,
        CancellationToken cancellationToken)
    {
        var cliente = await servico.AlterarStatusClienteAsync(id, StatusCliente.Aprovado, entrada?.Motivo, cancellationToken);
        return Ok(cliente);
    }

    [HttpPost("{id:guid}/reprovar")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    [ProducesResponseType(typeof(ClienteResumoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ClienteResumoDto>> Reprovar(
        Guid id,
        [FromBody] DecisaoAprovacaoClienteEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var cliente = await servico.AlterarStatusClienteAsync(id, StatusCliente.Reprovado, entrada.Motivo, cancellationToken);
        return Ok(cliente);
    }

    [HttpPost("{id:guid}/bloquear")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    [ProducesResponseType(typeof(ClienteResumoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ClienteResumoDto>> Bloquear(
        Guid id,
        [FromBody] DecisaoAprovacaoClienteEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        var cliente = await servico.AlterarStatusClienteAsync(id, StatusCliente.Bloqueado, entrada.Motivo, cancellationToken);
        return Ok(cliente);
    }
}
