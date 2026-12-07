using System.Text;
using D28.API.Configuracoes;
using D28.Aplicacao.CasosDeUso.Catalogo;
using D28.Aplicacao.Comum;
using D28.Aplicacao.DTOs.Catalogo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace D28.API.Controllers;

[ApiController]
[Route("api/catalogo")]
[AllowAnonymous]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitGeral)]
public sealed class CatalogoController(ServicoCatalogoPublico servico) : ControllerBase
{
    [HttpGet("vitrine")]
    [ProducesResponseType(typeof(VitrineLojaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<VitrineLojaDto>> ObterVitrine(CancellationToken cancellationToken)
    {
        return Ok(await servico.ObterVitrineAsync(cancellationToken));
    }

    [HttpGet("categorias")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoriaDto>>> ListarCategorias(CancellationToken cancellationToken)
    {
        return Ok(await servico.ListarCategoriasAtivasAsync(cancellationToken));
    }

    [HttpGet("produtos")]
    [ProducesResponseType(typeof(PaginaResultado<ProdutoCardDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginaResultado<ProdutoCardDto>>> ListarProdutos(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 16,
        [FromQuery] string? busca = null,
        [FromQuery] string? categoria = null,
        [FromQuery] bool? destaque = null,
        [FromQuery] bool? lancamento = null,
        [FromQuery] bool? maisVendido = null,
        [FromQuery] bool? oferta = null,
        CancellationToken cancellationToken = default)
    {
        var resultado = await servico.ListarProdutosAsync(
            new FiltroPaginacao(pagina, tamanhoPagina),
            busca,
            categoria,
            destaque,
            lancamento,
            maisVendido,
            oferta,
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("produtos/{slug}")]
    [ProducesResponseType(typeof(ProdutoDetalheDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProdutoDetalheDto>> ObterProdutoPorSlug(string slug, CancellationToken cancellationToken)
    {
        return Ok(await servico.ObterProdutoPorSlugAsync(slug, cancellationToken));
    }

    [HttpGet("/sitemap.xml")]
    [Produces("application/xml")]
    public async Task<IActionResult> GerarSitemap(CancellationToken cancellationToken)
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var categorias = await servico.ListarCategoriasAtivasAsync(cancellationToken);
        var produtos = await servico.ListarProdutosAsync(new FiltroPaginacao(1, 100), cancellationToken: cancellationToken);

        var xml = new StringBuilder();
        xml.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        xml.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
        xml.AppendLine($"  <url><loc>{baseUrl}/</loc></url>");
        xml.AppendLine($"  <url><loc>{baseUrl}/catalogo</loc></url>");

        foreach (var cat in categorias)
            xml.AppendLine($"  <url><loc>{baseUrl}/catalogo?categoria={cat.Slug}</loc></url>");

        foreach (var prod in produtos.Itens)
            xml.AppendLine($"  <url><loc>{baseUrl}/produto/{prod.Slug}</loc></url>");

        xml.AppendLine("</urlset>");
        return Content(xml.ToString(), "application/xml", Encoding.UTF8);
    }
}
