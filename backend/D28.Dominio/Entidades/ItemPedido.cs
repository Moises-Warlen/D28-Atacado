using D28.Dominio.Comum;

namespace D28.Dominio.Entidades;

public sealed class ItemPedido : EntidadeBase
{
    public Guid PedidoId { get; private set; }
    public Guid ProdutoId { get; private set; }
    public Guid? VariacaoProdutoId { get; private set; }
    public string CodigoSku { get; private set; }
    public string NomeProduto { get; private set; }
    public string? Cor { get; private set; }
    public string? Tamanho { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public int Quantidade { get; private set; }
    public decimal Subtotal => decimal.Round(PrecoUnitario * Quantidade, 2, MidpointRounding.AwayFromZero);

    private ItemPedido()
    {
        CodigoSku = string.Empty;
        NomeProduto = string.Empty;
    }

    public ItemPedido(
        Guid produtoId,
        string nomeProduto,
        decimal precoUnitario,
        int quantidade,
        Guid? variacaoProdutoId = null,
        string? codigoSku = null,
        string? cor = null,
        string? tamanho = null)
    {
        if (produtoId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Produto inválido para o item do pedido.");

        if (string.IsNullOrWhiteSpace(nomeProduto))
            throw new ExcecaoValidacaoDominio("Nome do produto é obrigatório no item do pedido.");

        if (precoUnitario <= 0)
            throw new ExcecaoValidacaoDominio("O preço unitário deve ser maior que zero.");

        if (quantidade <= 0)
            throw new ExcecaoValidacaoDominio("A quantidade deve ser maior que zero.");

        ProdutoId = produtoId;
        VariacaoProdutoId = variacaoProdutoId;
        CodigoSku = string.IsNullOrWhiteSpace(codigoSku) ? "SKU-PADRAO" : codigoSku.Trim().ToUpperInvariant();
        NomeProduto = nomeProduto.Trim();
        Cor = cor?.Trim();
        Tamanho = tamanho?.Trim().ToUpperInvariant();
        PrecoUnitario = decimal.Round(precoUnitario, 2, MidpointRounding.AwayFromZero);
        Quantidade = quantidade;
    }

    internal void VincularPedido(Guid pedidoId)
    {
        PedidoId = pedidoId;
    }
}
