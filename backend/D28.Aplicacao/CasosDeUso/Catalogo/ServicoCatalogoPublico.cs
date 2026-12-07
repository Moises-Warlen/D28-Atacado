using D28.Aplicacao.Comum;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.DTOs.Catalogo;
using D28.Dominio.Comum;
using D28.Dominio.Contratos;
using D28.Dominio.Entidades;

namespace D28.Aplicacao.CasosDeUso.Catalogo;

public sealed class ServicoCatalogoPublico(
    IRepositorioCategoria repositorioCategoria,
    IRepositorioProduto repositorioProduto,
    IRepositorioCliente repositorioCliente,
    IRepositorioLoja repositorioLoja,
    IContextoUsuarioAtual usuarioAtual)
{
    public async Task<VitrineLojaDto> ObterVitrineAsync(CancellationToken cancellationToken = default)
    {
        var config = await repositorioLoja.ObterOuCriarConfiguracaoAsync(cancellationToken);
        var podeVerPrecos = await PodeVisualizarPrecosAsync(config, cancellationToken);

        var categorias = await repositorioCategoria.ListarAtivasAsync(cancellationToken);
        var mapaCategorias = categorias.ToDictionary(c => c.Id, c => c.Nome);
        var banners = await repositorioLoja.ListarBannersAtivosAsync(cancellationToken);

        var (destaques, _) = await repositorioProduto.ListarPaginadoAsync(1, 8, apenasAtivos: true, apenasDestaque: true, cancellationToken: cancellationToken);
        var (lancamentos, _) = await repositorioProduto.ListarPaginadoAsync(1, 8, apenasAtivos: true, apenasLancamento: true, cancellationToken: cancellationToken);
        var (maisVendidos, _) = await repositorioProduto.ListarPaginadoAsync(1, 8, apenasAtivos: true, apenasMaisVendido: true, cancellationToken: cancellationToken);
        var (ofertas, _) = await repositorioProduto.ListarPaginadoAsync(1, 8, apenasAtivos: true, apenasOferta: true, cancellationToken: cancellationToken);

        return new VitrineLojaDto(
            PedidoMinimoAtacado: config.PedidoMinimoAtacado,
            ExigirAprovacaoClienteParaPrecos: config.ExigirAprovacaoClienteParaPrecos,
            ClientePodeVerPrecos: podeVerPrecos,
            Banners: banners.Select(b => new BannerDto(b.Id, b.Titulo, b.Subtitulo, b.TextoBotao, b.LinkDestino, b.ImagemDesktopUrl, b.ImagemMobileUrl, b.Ordem)).ToList(),
            Categorias: categorias.Select(MapearCategoria).ToList(),
            Destaques: destaques.Select(p => MapearCard(p, mapaCategorias, podeVerPrecos)).ToList(),
            Lancamentos: lancamentos.Select(p => MapearCard(p, mapaCategorias, podeVerPrecos)).ToList(),
            MaisVendidos: maisVendidos.Select(p => MapearCard(p, mapaCategorias, podeVerPrecos)).ToList(),
            Ofertas: ofertas.Select(p => MapearCard(p, mapaCategorias, podeVerPrecos)).ToList());
    }

    public async Task<IReadOnlyList<CategoriaDto>> ListarCategoriasAtivasAsync(CancellationToken cancellationToken = default)
    {
        var categorias = await repositorioCategoria.ListarAtivasAsync(cancellationToken);
        return categorias.Select(MapearCategoria).ToList();
    }

    public async Task<PaginaResultado<ProdutoCardDto>> ListarProdutosAsync(
        FiltroPaginacao paginacao,
        string? busca = null,
        string? categoriaSlug = null,
        bool? destaque = null,
        bool? lancamento = null,
        bool? maisVendido = null,
        bool? oferta = null,
        CancellationToken cancellationToken = default)
    {
        var config = await repositorioLoja.ObterOuCriarConfiguracaoAsync(cancellationToken);
        var podeVerPrecos = await PodeVisualizarPrecosAsync(config, cancellationToken);

        Guid? categoriaId = null;
        if (!string.IsNullOrWhiteSpace(categoriaSlug))
        {
            if (categoriaSlug.Equals("lancamentos", StringComparison.OrdinalIgnoreCase))
            {
                lancamento = true;
            }
            else if (categoriaSlug.Equals("ofertas", StringComparison.OrdinalIgnoreCase))
            {
                oferta = true;
            }
            else
            {
                var cat = await repositorioCategoria.ObterPorSlugAsync(categoriaSlug, cancellationToken);
                if (cat is null)
                    return new PaginaResultado<ProdutoCardDto>([], paginacao.PaginaNormalizada, paginacao.TamanhoNormalizado, 0);

                categoriaId = cat.Id;
            }
        }

        var categorias = await repositorioCategoria.ListarAtivasAsync(cancellationToken);
        var mapaCategorias = categorias.ToDictionary(c => c.Id, c => c.Nome);

        var (itens, total) = await repositorioProduto.ListarPaginadoAsync(
            paginacao.PaginaNormalizada,
            paginacao.TamanhoNormalizado,
            busca,
            categoriaId,
            apenasAtivos: true,
            apenasDestaque: destaque,
            apenasLancamento: lancamento,
            apenasMaisVendido: maisVendido,
            apenasOferta: oferta,
            cancellationToken: cancellationToken);

        return new PaginaResultado<ProdutoCardDto>(
            itens.Select(p => MapearCard(p, mapaCategorias, podeVerPrecos)).ToList(),
            paginacao.PaginaNormalizada,
            paginacao.TamanhoNormalizado,
            total);
    }

    public async Task<ProdutoDetalheDto> ObterProdutoPorSlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var produto = await repositorioProduto.ObterPorSlugAsync(slug, cancellationToken);
        if (produto is null || !produto.Ativo)
            throw new ExcecaoNaoEncontrado("Produto não encontrado no catálogo.");

        var config = await repositorioLoja.ObterOuCriarConfiguracaoAsync(cancellationToken);
        var podeVerPrecos = await PodeVisualizarPrecosAsync(config, cancellationToken);

        var categorias = await repositorioCategoria.ListarAtivasAsync(cancellationToken);
        var mapaCategorias = categorias.ToDictionary(c => c.Id, c => c.Nome);

        var (relacionadosRaw, _) = await repositorioProduto.ListarPaginadoAsync(
            1, 5, categoriaId: produto.CategoriaId, apenasAtivos: true, cancellationToken: cancellationToken);

        var relacionados = relacionadosRaw
            .Where(r => r.Id != produto.Id)
            .Take(4)
            .Select(r => MapearCard(r, mapaCategorias, podeVerPrecos))
            .ToList();

        var categoriaNome = produto.CategoriaId.HasValue && mapaCategorias.TryGetValue(produto.CategoriaId.Value, out var nomeCat)
            ? nomeCat
            : null;

        return new ProdutoDetalheDto(
            produto.Id,
            produto.Nome,
            produto.Slug,
            produto.Descricao,
            produto.CodigoSku,
            produto.CategoriaId,
            categoriaNome,
            podeVerPrecos ? produto.PrecoAtacado : null,
            podeVerPrecos ? produto.PrecoPromocional : null,
            podeVerPrecos ? produto.ObterPrecoVigente() : null,
            PrecoOcultoPorAprovacao: !podeVerPrecos,
            EstoqueDisponivel: produto.ObterEstoqueDisponivelTotal(),
            produto.Destaque,
            produto.Lancamento,
            produto.MaisVendido,
            produto.EmOferta,
            produto.EhDemonstrativo,
            produto.Imagens.OrderBy(i => i.Ordem).Select(i => new ImagemProdutoDto(i.Id, i.Url, i.TextoAlternativo, i.Ordem, i.Principal)).ToList(),
            produto.Variacoes.Where(v => v.Ativa).Select(v => new VariacaoProdutoDto(
                v.Id, v.CodigoSkuVariacao, v.Cor, v.CodigoCorHex, v.Tamanho,
                podeVerPrecos ? produto.ObterPrecoVigente(v) : null,
                v.Estoque, v.Ativa)).ToList(),
            relacionados);
    }

    private async Task<bool> PodeVisualizarPrecosAsync(ConfiguracaoLoja config, CancellationToken cancellationToken)
    {
        if (!config.ExigirAprovacaoClienteParaPrecos)
            return true;

        if (!usuarioAtual.EstaAutenticado)
            return false;

        if (usuarioAtual.EhAdministrador)
            return true;

        if (usuarioAtual.UsuarioId.HasValue && usuarioAtual.TipoUsuario == "Cliente")
        {
            // Consulta status atualizado no banco para evitar que cliente bloqueado/reprovado continue vendo preços com token antigo
            var cliente = await repositorioCliente.ObterPorIdAsync(usuarioAtual.UsuarioId.Value, incluirEnderecos: false, cancellationToken);
            return cliente?.PodeVisualizarPrecosAtacado() == true;
        }

        return false;
    }

    private static CategoriaDto MapearCategoria(Categoria c) =>
        new(c.Id, c.Nome, c.Slug, c.Descricao, c.CategoriaPaiId, c.OrdemExibicao, c.Ativa);

    private static ProdutoCardDto MapearCard(Produto p, IReadOnlyDictionary<Guid, string> categorias, bool podeVerPrecos)
    {
        var imagemPrincipal = p.Imagens.FirstOrDefault(i => i.Principal)?.Url ?? p.Imagens.FirstOrDefault()?.Url;
        var categoriaNome = p.CategoriaId.HasValue && categorias.TryGetValue(p.CategoriaId.Value, out var nome) ? nome : null;

        return new ProdutoCardDto(
            p.Id,
            p.Nome,
            p.Slug,
            p.CodigoSku,
            p.CategoriaId,
            categoriaNome,
            podeVerPrecos ? p.PrecoAtacado : null,
            podeVerPrecos ? p.PrecoPromocional : null,
            podeVerPrecos ? p.ObterPrecoVigente() : null,
            PrecoOcultoPorAprovacao: !podeVerPrecos,
            EstoqueDisponivel: p.ObterEstoqueDisponivelTotal(),
            p.Destaque,
            p.Lancamento,
            p.MaisVendido,
            p.EmOferta,
            p.EhDemonstrativo,
            imagemPrincipal,
            p.Variacoes.Where(v => v.Ativa).Select(v => v.Cor).Distinct().ToList(),
            p.Variacoes.Where(v => v.Ativa).Select(v => v.Tamanho).Distinct().ToList());
    }
}
