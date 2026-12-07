namespace D28.Dominio.Entidades;

public sealed class Pedido
{
    public const decimal ValorMinimoAtacado = 150m;
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ClienteId { get; private set; }
    public DateTime CriadoEm { get; private set; } = DateTime.UtcNow;
    public List<ItemPedido> Itens { get; private set; } = [];
    public decimal TotalProdutos => Itens.Sum(i => i.Subtotal);

    private Pedido() { }

    public Pedido(Guid clienteId, IEnumerable<ItemPedido> itens)
    {
        if (clienteId == Guid.Empty) throw new ArgumentException("Cliente inválido.");
        ClienteId = clienteId;
        Itens = itens?.ToList() ?? throw new ArgumentNullException(nameof(itens));
        if (Itens.Count == 0) throw new InvalidOperationException("Adicione produtos ao pedido.");
        if (TotalProdutos < ValorMinimoAtacado)
            throw new InvalidOperationException($"O pedido mínimo para atacado é R$ {ValorMinimoAtacado:N2}.");
    }
}
