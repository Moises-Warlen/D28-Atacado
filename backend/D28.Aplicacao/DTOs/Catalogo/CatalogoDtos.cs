namespace D28.Aplicacao.DTOs.Catalogo;

public sealed record CategoriaDto(
    Guid Id,
    string Nome,
    string Slug,
    string Descricao,
    Guid? CategoriaPaiId,
    int OrdemExibicao,
    bool Ativa);

public sealed record ImagemProdutoDto(
    Guid Id,
    string Url,
    string TextoAlternativo,
    int Ordem,
    bool Principal);

public sealed record VariacaoProdutoDto(
    Guid Id,
    string CodigoSkuVariacao,
    string Cor,
    string? CodigoCorHex,
    string Tamanho,
    decimal? PrecoFinalAtacado,
    int Estoque,
    bool Ativa);

public sealed record ProdutoCardDto(
    Guid Id,
    string Nome,
    string Slug,
    string CodigoSku,
    Guid? CategoriaId,
    string? CategoriaNome,
    decimal? PrecoAtacado,
    decimal? PrecoPromocional,
    decimal? PrecoVigente,
    bool PrecoOcultoPorAprovacao,
    int EstoqueDisponivel,
    bool Destaque,
    bool Lancamento,
    bool MaisVendido,
    bool EmOferta,
    bool EhDemonstrativo,
    string? ImagemPrincipalUrl,
    IReadOnlyList<string> CoresDisponiveis,
    IReadOnlyList<string> TamanhosDisponiveis);

public sealed record ProdutoDetalheDto(
    Guid Id,
    string Nome,
    string Slug,
    string Descricao,
    string CodigoSku,
    Guid? CategoriaId,
    string? CategoriaNome,
    decimal? PrecoAtacado,
    decimal? PrecoPromocional,
    decimal? PrecoVigente,
    bool PrecoOcultoPorAprovacao,
    int EstoqueDisponivel,
    bool Destaque,
    bool Lancamento,
    bool MaisVendido,
    bool EmOferta,
    bool EhDemonstrativo,
    IReadOnlyList<ImagemProdutoDto> Imagens,
    IReadOnlyList<VariacaoProdutoDto> Variacoes,
    IReadOnlyList<ProdutoCardDto> Relacionados);

public sealed record BannerDto(
    Guid Id,
    string Titulo,
    string? Subtitulo,
    string? TextoBotao,
    string? LinkDestino,
    string ImagemDesktopUrl,
    string? ImagemMobileUrl,
    int Ordem);

public sealed record VitrineLojaDto(
    decimal PedidoMinimoAtacado,
    bool ExigirAprovacaoClienteParaPrecos,
    bool ClientePodeVerPrecos,
    IReadOnlyList<BannerDto> Banners,
    IReadOnlyList<CategoriaDto> Categorias,
    IReadOnlyList<ProdutoCardDto> Destaques,
    IReadOnlyList<ProdutoCardDto> Lancamentos,
    IReadOnlyList<ProdutoCardDto> MaisVendidos,
    IReadOnlyList<ProdutoCardDto> Ofertas);
