using D28.Dominio.Comum;

namespace D28.Dominio.Entidades;

public sealed class ItemPedido : EntidadeBase
{
    public Guid ProdutoId { get; private set; }
    public string NomeProduto { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public int Quantidade { get; private set; }
    public decimal Subtotal => decimal.Round(PrecoUnitario * Quantidade, 2, MidpointRounding.AwayFromZero);

    private ItemPedido()
    {
        NomeProduto = string.Empty;
    }

    public ItemPedido(Guid produtoId, string nomeProduto, decimal precoUnitario, int quantidade)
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
        NomeProduto = nomeProduto.Trim();
        PrecoUnitario = decimal.Round(precoUnitario, 2, MidpointRounding.AwayFromZero);
        Quantidade = quantidade;
    }
}
