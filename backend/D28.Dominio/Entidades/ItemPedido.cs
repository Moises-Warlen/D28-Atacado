namespace D28.Dominio.Entidades;

public sealed class ItemPedido
{
    public Guid ProdutoId { get; private set; }
    public string NomeProduto { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public int Quantidade { get; private set; }
    public decimal Subtotal => PrecoUnitario * Quantidade;

    private ItemPedido() { NomeProduto = ""; }

    public ItemPedido(Guid produtoId, string nomeProduto, decimal precoUnitario, int quantidade)
    {
        if (produtoId == Guid.Empty) throw new ArgumentException("Produto inválido.");
        if (string.IsNullOrWhiteSpace(nomeProduto)) throw new ArgumentException("Nome do produto obrigatório.");
        if (precoUnitario <= 0) throw new ArgumentOutOfRangeException(nameof(precoUnitario));
        if (quantidade <= 0) throw new ArgumentOutOfRangeException(nameof(quantidade));
        ProdutoId = produtoId;
        NomeProduto = nomeProduto;
        PrecoUnitario = precoUnitario;
        Quantidade = quantidade;
    }
}
