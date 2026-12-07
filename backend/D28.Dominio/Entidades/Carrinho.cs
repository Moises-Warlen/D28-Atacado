using D28.Dominio.Comum;

namespace D28.Dominio.Entidades;

public sealed class Carrinho : RaizAgregado
{
    private readonly List<ItemCarrinho> _itens = [];

    public Guid? ClienteId { get; private set; }
    public string ChaveSessao { get; private set; }
    public string? CupomCodigo { get; private set; }
    public IReadOnlyCollection<ItemCarrinho> Itens => _itens.AsReadOnly();

    public decimal SubtotalProdutos =>
        decimal.Round(_itens.Sum(i => i.Subtotal), 2, MidpointRounding.AwayFromZero);

    public int QuantidadeTotalPecas => _itens.Sum(i => i.Quantidade);

    private Carrinho() => ChaveSessao = string.Empty;

    public Carrinho(string chaveSessao, Guid? clienteId = null)
    {
        if (string.IsNullOrWhiteSpace(chaveSessao))
            throw new ExcecaoValidacaoDominio("Chave de sessão do carrinho é obrigatória.");

        ChaveSessao = chaveSessao.Trim();
        ClienteId = clienteId;
    }

    public void VincularCliente(Guid clienteId)
    {
        if (clienteId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Cliente inválido para vincular ao carrinho.");

        ClienteId = clienteId;
        MarcarComoAtualizado();
    }

    public void AdicionarOuSomarItem(
        Guid produtoId,
        Guid? variacaoProdutoId,
        string nomeProduto,
        string? cor,
        string? tamanho,
        string? imagemUrl,
        decimal precoUnitario,
        int quantidade,
        int estoqueDisponivel)
    {
        if (quantidade <= 0)
            throw new ExcecaoValidacaoDominio("Quantidade deve ser maior que zero.");

        var existente = _itens.FirstOrDefault(i =>
            i.ProdutoId == produtoId && i.VariacaoProdutoId == variacaoProdutoId);

        var quantidadeFinal = (existente?.Quantidade ?? 0) + quantidade;
        if (quantidadeFinal > estoqueDisponivel)
            throw new ExcecaoRegraNegocio(
                $"Quantidade solicitada ({quantidadeFinal}) supera o estoque disponível ({estoqueDisponivel}).",
                "ESTOQUE_INSUFICIENTE");

        if (existente is not null)
        {
            existente.AtualizarQuantidade(quantidadeFinal, precoUnitario);
        }
        else
        {
            _itens.Add(new ItemCarrinho(
                Id, produtoId, variacaoProdutoId, nomeProduto, cor, tamanho, imagemUrl, precoUnitario, quantidade));
        }

        MarcarComoAtualizado();
    }

    public void AlterarQuantidadeItem(Guid itemId, int novaQuantidade, int estoqueDisponivel)
    {
        var item = _itens.FirstOrDefault(i => i.Id == itemId)
            ?? throw new ExcecaoNaoEncontrado("Item não encontrado no carrinho.");

        if (novaQuantidade <= 0)
        {
            _itens.Remove(item);
            MarcarComoAtualizado();
            return;
        }

        if (novaQuantidade > estoqueDisponivel)
            throw new ExcecaoRegraNegocio(
                $"Quantidade solicitada ({novaQuantidade}) supera o estoque disponível ({estoqueDisponivel}).",
                "ESTOQUE_INSUFICIENTE");

        item.AtualizarQuantidade(novaQuantidade, item.PrecoUnitario);
        MarcarComoAtualizado();
    }

    public void RemoverItem(Guid itemId)
    {
        var item = _itens.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
            return;

        _itens.Remove(item);
        MarcarComoAtualizado();
    }

    public void AplicarCupom(string? codigoCupom)
    {
        CupomCodigo = string.IsNullOrWhiteSpace(codigoCupom) ? null : codigoCupom.Trim().ToUpperInvariant();
        MarcarComoAtualizado();
    }

    public void Limpar()
    {
        _itens.Clear();
        CupomCodigo = null;
        MarcarComoAtualizado();
    }

    public decimal CalcularFaltanteParaMinimo(decimal valorMinimoAtacado = Pedido.ValorMinimoAtacadoPadrao) =>
        Pedido.CalcularValorFaltanteParaMinimo(SubtotalProdutos, valorMinimoAtacado);
}

public sealed class ItemCarrinho : EntidadeBase
{
    public Guid CarrinhoId { get; private set; }
    public Guid ProdutoId { get; private set; }
    public Guid? VariacaoProdutoId { get; private set; }
    public string NomeProduto { get; private set; }
    public string? Cor { get; private set; }
    public string? Tamanho { get; private set; }
    public string? ImagemUrl { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public int Quantidade { get; private set; }
    public decimal Subtotal => decimal.Round(PrecoUnitario * Quantidade, 2, MidpointRounding.AwayFromZero);

    private ItemCarrinho() => NomeProduto = string.Empty;

    public ItemCarrinho(
        Guid carrinhoId,
        Guid produtoId,
        Guid? variacaoProdutoId,
        string nomeProduto,
        string? cor,
        string? tamanho,
        string? imagemUrl,
        decimal precoUnitario,
        int quantidade)
    {
        if (produtoId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Produto inválido.");
        if (string.IsNullOrWhiteSpace(nomeProduto))
            throw new ExcecaoValidacaoDominio("Nome do produto obrigatório.");
        if (precoUnitario <= 0)
            throw new ExcecaoValidacaoDominio("Preço unitário deve ser maior que zero.");
        if (quantidade <= 0)
            throw new ExcecaoValidacaoDominio("Quantidade deve ser maior que zero.");

        CarrinhoId = carrinhoId;
        ProdutoId = produtoId;
        VariacaoProdutoId = variacaoProdutoId;
        NomeProduto = nomeProduto.Trim();
        Cor = cor?.Trim();
        Tamanho = tamanho?.Trim().ToUpperInvariant();
        ImagemUrl = imagemUrl?.Trim();
        PrecoUnitario = decimal.Round(precoUnitario, 2, MidpointRounding.AwayFromZero);
        Quantidade = quantidade;
    }

    public void AtualizarQuantidade(int novaQuantidade, decimal precoUnitarioAtualizado)
    {
        if (novaQuantidade <= 0)
            throw new ExcecaoValidacaoDominio("Quantidade deve ser maior que zero.");
        if (precoUnitarioAtualizado <= 0)
            throw new ExcecaoValidacaoDominio("Preço unitário inválido.");

        Quantidade = novaQuantidade;
        PrecoUnitario = decimal.Round(precoUnitarioAtualizado, 2, MidpointRounding.AwayFromZero);
        MarcarComoAtualizado();
    }
}
