using D28.API.Configuracoes;
using D28.Aplicacao.CasosDeUso.Administracao;
using D28.Aplicacao.Comum;
using D28.Aplicacao.DTOs.Administracao;
using D28.Dominio.Enumeradores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace D28.API.Controllers;

[ApiController]
[Route("api/admin")]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitGeral)]
public sealed class AdminController(ServicoAdministracao servico) : ControllerBase
{
    [HttpGet("dashboard")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminOperador)]
    public async Task<IActionResult> ObterDashboard(
        [FromQuery] DateTime? deUtc = null,
        [FromQuery] DateTime? ateUtc = null,
        CancellationToken cancellationToken = default) =>
        Ok(await servico.ObterDashboardAsync(deUtc, ateUtc, cancellationToken));

    // Categorias
    [HttpGet("categorias")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminOperador)]
    public async Task<IActionResult> ListarCategorias(CancellationToken cancellationToken) =>
        Ok(await servico.ListarCategoriasAsync(cancellationToken));

    [HttpPost("categorias")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> CriarCategoria([FromBody] SalvarCategoriaEntradaDto entrada, CancellationToken cancellationToken)
    {
        var cat = await servico.CriarCategoriaAsync(entrada, cancellationToken);
        return Created($"/api/admin/categorias/{cat.Id}", cat);
    }

    [HttpPut("categorias/{id:guid}")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> AtualizarCategoria(Guid id, [FromBody] SalvarCategoriaEntradaDto entrada, CancellationToken cancellationToken) =>
        Ok(await servico.AtualizarCategoriaAsync(id, entrada, cancellationToken));

    [HttpDelete("categorias/{id:guid}")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> ExcluirCategoria(Guid id, CancellationToken cancellationToken)
    {
        await servico.ExcluirCategoriaAsync(id, cancellationToken);
        return NoContent();
    }

    // Produtos
    [HttpGet("produtos")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminOperador)]
    public async Task<IActionResult> ListarProdutos(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        [FromQuery] string? busca = null,
        CancellationToken cancellationToken = default) =>
        Ok(await servico.ListarProdutosAdminAsync(new FiltroPaginacao(pagina, tamanhoPagina), busca, cancellationToken));

    [HttpPost("produtos")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> CriarProduto([FromBody] SalvarProdutoEntradaDto entrada, CancellationToken cancellationToken)
    {
        var id = await servico.CriarProdutoAsync(entrada, cancellationToken);
        return Created($"/api/admin/produtos/{id}", new { id });
    }

    [HttpPut("produtos/{id:guid}")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> AtualizarProduto(Guid id, [FromBody] SalvarProdutoEntradaDto entrada, CancellationToken cancellationToken)
    {
        await servico.AtualizarProdutoAsync(id, entrada, cancellationToken);
        return NoContent();
    }

    [HttpPatch("produtos/{id:guid}/ativar")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> AtivarProduto(Guid id, CancellationToken cancellationToken)
    {
        await servico.AlterarAtivoProdutoAsync(id, true, cancellationToken);
        return NoContent();
    }

    [HttpPatch("produtos/{id:guid}/desativar")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> DesativarProduto(Guid id, CancellationToken cancellationToken)
    {
        await servico.AlterarAtivoProdutoAsync(id, false, cancellationToken);
        return NoContent();
    }

    [HttpPost("produtos/{id:guid}/variacoes")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> AdicionarVariacao(Guid id, [FromBody] AdicionarVariacaoEntradaDto entrada, CancellationToken cancellationToken) =>
        Ok(await servico.AdicionarVariacaoAsync(id, entrada, cancellationToken));

    [HttpPut("produtos/{id:guid}/variacoes/{variacaoId:guid}/estoque")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminOperador)]
    public async Task<IActionResult> AtualizarEstoqueVariacao(
        Guid id,
        Guid variacaoId,
        [FromBody] AtualizarEstoqueVariacaoEntradaDto entrada,
        CancellationToken cancellationToken)
    {
        await servico.AtualizarEstoqueVariacaoAsync(id, variacaoId, entrada.NovoEstoque, cancellationToken);
        return NoContent();
    }

    [HttpPost("produtos/{id:guid}/imagens")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> AdicionarImagem(Guid id, [FromBody] AdicionarImagemProdutoEntradaDto entrada, CancellationToken cancellationToken) =>
        Ok(await servico.AdicionarImagemProdutoAsync(id, entrada, cancellationToken));

    [HttpPatch("produtos/{id:guid}/promocao")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> AtualizarPromocao(Guid id, [FromBody] AtualizarPromocaoProdutoEntradaDto entrada, CancellationToken cancellationToken)
    {
        await servico.AtualizarPromocaoProdutoAsync(id, entrada, cancellationToken);
        return NoContent();
    }

    // Pedidos e Rastreamento
    [HttpGet("pedidos")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminOperador)]
    public async Task<IActionResult> ListarPedidos(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        [FromQuery] StatusPedido? status = null,
        [FromQuery] string? busca = null,
        CancellationToken cancellationToken = default) =>
        Ok(await servico.ListarPedidosAdminAsync(new FiltroPaginacao(pagina, tamanhoPagina), status, busca, cancellationToken));

    [HttpPatch("pedidos/{id:guid}/status")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminOperador)]
    public async Task<IActionResult> AlterarStatusPedido(Guid id, [FromBody] AlterarStatusPedidoEntradaDto entrada, CancellationToken cancellationToken) =>
        Ok(await servico.AlterarStatusPedidoAsync(id, entrada, cancellationToken));

    [HttpPost("pedidos/{id:guid}/rastreamento")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminOperador)]
    public async Task<IActionResult> RegistrarRastreamento(Guid id, [FromBody] RegistrarRastreamentoEntradaDto entrada, CancellationToken cancellationToken) =>
        Ok(await servico.RegistrarRastreamentoAsync(id, entrada, cancellationToken));

    // Configurações, Cupons, Frete, Banners e Usuários
    [HttpGet("configuracoes")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminOperador)]
    public async Task<IActionResult> ObterConfiguracoes(CancellationToken cancellationToken) =>
        Ok(await servico.ObterConfiguracaoLojaAsync(cancellationToken));

    [HttpPut("configuracoes")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminTotal)]
    public async Task<IActionResult> AtualizarConfiguracoes([FromBody] ConfiguracaoLojaDto entrada, CancellationToken cancellationToken) =>
        Ok(await servico.AtualizarConfiguracaoLojaAsync(entrada, cancellationToken));

    [HttpGet("cupons")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> ListarCupons(CancellationToken cancellationToken) =>
        Ok(await servico.ListarCuponsAsync(cancellationToken));

    [HttpPost("cupons")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> CriarCupom([FromBody] CriarCupomEntradaDto entrada, CancellationToken cancellationToken)
    {
        var id = await servico.CriarCupomAsync(entrada, cancellationToken);
        return Created($"/api/admin/cupons/{id}", new { id });
    }

    [HttpPatch("cupons/{id:guid}/desativar")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> DesativarCupom(Guid id, CancellationToken cancellationToken)
    {
        await servico.DesativarCupomAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("fretes")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> ListarFretes(CancellationToken cancellationToken) =>
        Ok(await servico.ListarRegrasFreteAsync(cancellationToken));

    [HttpPost("fretes")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> CriarFrete([FromBody] CriarRegraFreteEntradaDto entrada, CancellationToken cancellationToken)
    {
        var id = await servico.CriarRegraFreteAsync(entrada, cancellationToken);
        return Created($"/api/admin/fretes/{id}", new { id });
    }

    [HttpPost("banners")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminGerente)]
    public async Task<IActionResult> CriarBanner([FromBody] CriarBannerEntradaDto entrada, CancellationToken cancellationToken)
    {
        var id = await servico.CriarBannerAsync(entrada, cancellationToken);
        return Created($"/api/admin/banners/{id}", new { id });
    }

    [HttpPost("usuarios")]
    [Authorize(Policy = ConfiguracaoApi.PoliticaAdminTotal)]
    public async Task<IActionResult> CriarUsuarioAdmin([FromBody] CriarUsuarioAdminEntradaDto entrada, CancellationToken cancellationToken)
    {
        var criado = await servico.CriarUsuarioAdminAsync(entrada, cancellationToken);
        return Created($"/api/admin/usuarios/{criado.Id}", criado);
    }
}
