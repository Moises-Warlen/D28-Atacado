using D28.Dominio.Comum;
using D28.Dominio.ObjetosDeValor;

namespace D28.Dominio.Entidades;

public sealed class Produto : RaizAgregado
{
    private readonly List<ImagemProduto> _imagens = [];
    private readonly List<VariacaoProduto> _variacoes = [];

    public string Nome { get; private set; }
    public string Slug { get; private set; }
    public string Descricao { get; private set; }
    public string CodigoSku { get; private set; }
    public Guid? CategoriaId { get; private set; }
    public decimal PrecoAtacado { get; private set; }
    public decimal? PrecoPromocional { get; private set; }
    public int Estoque { get; private set; }
    public int EstoqueMinimoAlerta { get; private set; }
    public bool Ativo { get; private set; }
    public bool Destaque { get; private set; }
    public bool Lancamento { get; private set; }
    public bool MaisVendido { get; private set; }
    public bool EmOferta { get; private set; }
    public bool EhDemonstrativo { get; private set; }
    public int PesoGramas { get; private set; }
    public int AlturaCm { get; private set; }
    public int LarguraCm { get; private set; }
    public int ComprimentoCm { get; private set; }

    public IReadOnlyCollection<ImagemProduto> Imagens => _imagens.AsReadOnly();
    public IReadOnlyCollection<VariacaoProduto> Variacoes => _variacoes.AsReadOnly();

    private Produto()
    {
        Nome = string.Empty;
        Slug = string.Empty;
        Descricao = string.Empty;
        CodigoSku = string.Empty;
    }

    public Produto(
        string nome,
        string descricao,
        decimal precoAtacado,
        int estoque,
        string? codigoSku = null,
        Guid? categoriaId = null,
        bool ehDemonstrativo = false)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoValidacaoDominio("Informe o nome do produto.");

        if (precoAtacado <= 0)
            throw new ExcecaoValidacaoDominio("O preço de atacado deve ser maior que zero.");

        if (estoque < 0)
            throw new ExcecaoValidacaoDominio("O estoque não pode ser negativo.");

        Nome = nome.Trim();
        Slug = new Slug(nome).Valor;
        Descricao = descricao?.Trim() ?? string.Empty;
        CodigoSku = string.IsNullOrWhiteSpace(codigoSku)
            ? $"D28-{Id.ToString("N")[..8].ToUpperInvariant()}"
            : codigoSku.Trim().ToUpperInvariant();
        CategoriaId = categoriaId;
        PrecoAtacado = decimal.Round(precoAtacado, 2, MidpointRounding.AwayFromZero);
        Estoque = estoque;
        EstoqueMinimoAlerta = 5;
        Ativo = true;
        EhDemonstrativo = ehDemonstrativo;
        PesoGramas = 300;
        AlturaCm = 5;
        LarguraCm = 25;
        ComprimentoCm = 30;
    }

    public decimal ObterPrecoVigente(VariacaoProduto? variacao = null)
    {
        var precoBase = PrecoPromocional is > 0 and var promo && promo < PrecoAtacado
            ? promo
            : PrecoAtacado;

        var adicional = variacao?.PrecoAdicional ?? 0m;
        return decimal.Round(precoBase + adicional, 2, MidpointRounding.AwayFromZero);
    }

    public int ObterEstoqueDisponivelTotal() =>
        _variacoes.Count > 0 ? _variacoes.Where(v => v.Ativa).Sum(v => v.Estoque) : Estoque;

    public bool PossuiEstoqueBaixo() =>
        _variacoes.Count > 0
            ? _variacoes.Any(v => v.Ativa && v.PossuiEstoqueBaixo())
            : Estoque <= EstoqueMinimoAlerta;

    public void AtualizarDados(
        string nome,
        string descricao,
        string codigoSku,
        Guid? categoriaId,
        decimal precoAtacado,
        decimal? precoPromocional,
        bool destaque,
        bool lancamento,
        bool maisVendido,
        bool emOferta)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoValidacaoDominio("Informe o nome do produto.");
        if (string.IsNullOrWhiteSpace(codigoSku))
            throw new ExcecaoValidacaoDominio("Informe o código SKU do produto.");
        if (precoAtacado <= 0)
            throw new ExcecaoValidacaoDominio("O preço de atacado deve ser maior que zero.");
        if (precoPromocional.HasValue && (precoPromocional.Value <= 0 || precoPromocional.Value >= precoAtacado))
            throw new ExcecaoValidacaoDominio("O preço promocional deve ser maior que zero e menor que o preço de atacado.");

        Nome = nome.Trim();
        Slug = new Slug(nome).Valor;
        Descricao = descricao?.Trim() ?? string.Empty;
        CodigoSku = codigoSku.Trim().ToUpperInvariant();
        CategoriaId = categoriaId;
        PrecoAtacado = decimal.Round(precoAtacado, 2, MidpointRounding.AwayFromZero);
        PrecoPromocional = precoPromocional.HasValue
            ? decimal.Round(precoPromocional.Value, 2, MidpointRounding.AwayFromZero)
            : null;
        Destaque = destaque;
        Lancamento = lancamento;
        MaisVendido = maisVendido;
        EmOferta = emOferta;
        MarcarComoAtualizado();
    }

    public void DefinirDimensoesFrete(int pesoGramas, int alturaCm, int larguraCm, int comprimentoCm)
    {
        if (pesoGramas <= 0 || alturaCm <= 0 || larguraCm <= 0 || comprimentoCm <= 0)
            throw new ExcecaoValidacaoDominio("Dimensões e peso para frete devem ser maiores que zero.");

        PesoGramas = pesoGramas;
        AlturaCm = alturaCm;
        LarguraCm = larguraCm;
        ComprimentoCm = comprimentoCm;
        MarcarComoAtualizado();
    }

    public void AtualizarEstoque(int quantidade)
    {
        if (quantidade < 0)
            throw new ExcecaoValidacaoDominio("O estoque não pode ser negativo.");

        Estoque = quantidade;
        MarcarComoAtualizado();
    }

    public ImagemProduto AdicionarImagem(string url, string? textoAlternativo = null, int ordem = 0, bool principal = false)
    {
        var seraPrincipal = principal || _imagens.Count == 0;
        if (seraPrincipal)
        {
            foreach (var img in _imagens)
                img.DefinirComoPrincipal(false);
        }

        var imagem = new ImagemProduto(Id, url, textoAlternativo ?? Nome, ordem, seraPrincipal);
        _imagens.Add(imagem);
        MarcarComoAtualizado();
        return imagem;
    }

    public VariacaoProduto AdicionarVariacao(
        string cor,
        string tamanho,
        int estoque,
        string? codigoSkuVariacao = null,
        decimal precoAdicional = 0m,
        string? codigoCorHex = null,
        int estoqueMinimoAlerta = 5)
    {
        var corNormalizada = cor.Trim();
        var tamanhoNormalizado = tamanho.Trim().ToUpperInvariant();

        if (_variacoes.Any(v =>
            v.Cor.Equals(corNormalizada, StringComparison.OrdinalIgnoreCase) &&
            v.Tamanho.Equals(tamanhoNormalizado, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ExcecaoConflito($"Já existe uma variação cadastrada para {corNormalizada} / {tamanhoNormalizado}.");
        }

        var sku = string.IsNullOrWhiteSpace(codigoSkuVariacao)
            ? $"{CodigoSku}-{ObjetosDeValor.Slug.Gerar(corNormalizada).ToUpperInvariant()}-{tamanhoNormalizado}"
            : codigoSkuVariacao.Trim().ToUpperInvariant();

        var variacao = new VariacaoProduto(Id, sku, corNormalizada, tamanhoNormalizado, estoque, precoAdicional, codigoCorHex, estoqueMinimoAlerta);
        _variacoes.Add(variacao);
        Estoque = ObterEstoqueDisponivelTotal();
        MarcarComoAtualizado();
        return variacao;
    }

    public void BaixarEstoque(int quantidade, Guid? variacaoId = null)
    {
        if (quantidade <= 0)
            throw new ExcecaoValidacaoDominio("A quantidade para baixa de estoque deve ser maior que zero.");

        if (variacaoId.HasValue)
        {
            var variacao = _variacoes.FirstOrDefault(v => v.Id == variacaoId.Value)
                ?? throw new ExcecaoNaoEncontrado("Variação do produto não encontrada.");

            variacao.BaixarEstoque(quantidade);
            Estoque = ObterEstoqueDisponivelTotal();
            MarcarComoAtualizado();
            return;
        }

        if (_variacoes.Count > 0)
            throw new ExcecaoRegraNegocio("Selecione cor e tamanho (variação) para baixar o estoque deste produto.", "VARIACAO_OBRIGATORIA");

        if (quantidade > Estoque)
            throw new ExcecaoRegraNegocio($"Estoque insuficiente para o produto '{Nome}'. Disponível: {Estoque}.", "ESTOQUE_INSUFICIENTE");

        Estoque -= quantidade;
        MarcarComoAtualizado();
    }

    public void EstornarEstoque(int quantidade, Guid? variacaoId = null)
    {
        if (quantidade <= 0)
            throw new ExcecaoValidacaoDominio("A quantidade para estorno de estoque deve ser maior que zero.");

        if (variacaoId.HasValue)
        {
            var variacao = _variacoes.FirstOrDefault(v => v.Id == variacaoId.Value)
                ?? throw new ExcecaoNaoEncontrado("Variação do produto não encontrada.");

            variacao.ReporEstoque(quantidade);
            Estoque = ObterEstoqueDisponivelTotal();
            MarcarComoAtualizado();
            return;
        }

        Estoque += quantidade;
        MarcarComoAtualizado();
    }

    public void Ativar()
    {
        Ativo = true;
        MarcarComoAtualizado();
    }

    public void Desativar()
    {
        Ativo = false;
        MarcarComoAtualizado();
    }
}

public sealed class ImagemProduto : EntidadeBase
{
    public Guid ProdutoId { get; private set; }
    public string Url { get; private set; }
    public string TextoAlternativo { get; private set; }
    public int Ordem { get; private set; }
    public bool Principal { get; private set; }

    private ImagemProduto()
    {
        Url = string.Empty;
        TextoAlternativo = string.Empty;
    }

    public ImagemProduto(Guid produtoId, string url, string textoAlternativo, int ordem, bool principal)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ExcecaoValidacaoDominio("URL da imagem do produto é obrigatória.");

        ProdutoId = produtoId;
        Url = url.Trim();
        TextoAlternativo = textoAlternativo?.Trim() ?? string.Empty;
        Ordem = ordem;
        Principal = principal;
    }

    public void DefinirComoPrincipal(bool principal)
    {
        Principal = principal;
        MarcarComoAtualizado();
    }
}

public sealed class VariacaoProduto : EntidadeBase
{
    public Guid ProdutoId { get; private set; }
    public string CodigoSkuVariacao { get; private set; }
    public string Cor { get; private set; }
    public string? CodigoCorHex { get; private set; }
    public string Tamanho { get; private set; }
    public decimal PrecoAdicional { get; private set; }
    public int Estoque { get; private set; }
    public int EstoqueMinimoAlerta { get; private set; }
    public bool Ativa { get; private set; }

    private VariacaoProduto()
    {
        CodigoSkuVariacao = string.Empty;
        Cor = string.Empty;
        Tamanho = string.Empty;
    }

    public VariacaoProduto(
        Guid produtoId,
        string codigoSkuVariacao,
        string cor,
        string tamanho,
        int estoque,
        decimal precoAdicional = 0m,
        string? codigoCorHex = null,
        int estoqueMinimoAlerta = 5)
    {
        if (string.IsNullOrWhiteSpace(cor))
            throw new ExcecaoValidacaoDominio("Cor da variação é obrigatória.");
        if (string.IsNullOrWhiteSpace(tamanho))
            throw new ExcecaoValidacaoDominio("Tamanho da variação é obrigatório.");
        if (estoque < 0)
            throw new ExcecaoValidacaoDominio("Estoque da variação não pode ser negativo.");
        if (precoAdicional < 0)
            throw new ExcecaoValidacaoDominio("Preço adicional não pode ser negativo.");

        ProdutoId = produtoId;
        CodigoSkuVariacao = codigoSkuVariacao.Trim().ToUpperInvariant();
        Cor = cor.Trim();
        CodigoCorHex = codigoCorHex?.Trim();
        Tamanho = tamanho.Trim().ToUpperInvariant();
        PrecoAdicional = decimal.Round(precoAdicional, 2, MidpointRounding.AwayFromZero);
        Estoque = estoque;
        EstoqueMinimoAlerta = Math.Max(0, estoqueMinimoAlerta);
        Ativa = true;
    }

    public void BaixarEstoque(int quantidade)
    {
        if (!Ativa)
            throw new ExcecaoRegraNegocio($"A variação {Cor} / {Tamanho} não está disponível.", "VARIACAO_INATIVA");

        if (quantidade <= 0)
            throw new ExcecaoValidacaoDominio("Quantidade inválida.");

        if (quantidade > Estoque)
            throw new ExcecaoRegraNegocio($"Estoque insuficiente para {Cor} / {Tamanho}. Disponível: {Estoque}.", "ESTOQUE_INSUFICIENTE");

        Estoque -= quantidade;
        MarcarComoAtualizado();
    }

    public void ReporEstoque(int quantidade)
    {
        if (quantidade <= 0)
            throw new ExcecaoValidacaoDominio("Quantidade de reposição inválida.");

        Estoque += quantidade;
        MarcarComoAtualizado();
    }

    public void AtualizarEstoque(int novoEstoque)
    {
        if (novoEstoque < 0)
            throw new ExcecaoValidacaoDominio("O estoque não pode ser negativo.");

        Estoque = novoEstoque;
        MarcarComoAtualizado();
    }

    public bool PossuiEstoqueBaixo() => Estoque <= EstoqueMinimoAlerta;
}

public sealed class MovimentacaoEstoque : EntidadeBase
{
    public Guid ProdutoId { get; private set; }
    public Guid? VariacaoProdutoId { get; private set; }
    public int QuantidadeDelta { get; private set; }
    public int EstoqueAnterior { get; private set; }
    public int EstoqueAtual { get; private set; }
    public string Motivo { get; private set; }
    public Guid? ReferenciaPedidoId { get; private set; }
    public Guid? UsuarioResponsavelId { get; private set; }

    private MovimentacaoEstoque() => Motivo = string.Empty;

    public MovimentacaoEstoque(
        Guid produtoId,
        Guid? variacaoProdutoId,
        int quantidadeDelta,
        int estoqueAnterior,
        int estoqueAtual,
        string motivo,
        Guid? referenciaPedidoId = null,
        Guid? usuarioResponsavelId = null)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ExcecaoValidacaoDominio("Informe o motivo da movimentação de estoque.");

        ProdutoId = produtoId;
        VariacaoProdutoId = variacaoProdutoId;
        QuantidadeDelta = quantidadeDelta;
        EstoqueAnterior = estoqueAnterior;
        EstoqueAtual = estoqueAtual;
        Motivo = motivo.Trim();
        ReferenciaPedidoId = referenciaPedidoId;
        UsuarioResponsavelId = usuarioResponsavelId;
    }
}
