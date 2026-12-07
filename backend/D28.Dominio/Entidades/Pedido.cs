using D28.Dominio.Comum;
using D28.Dominio.Eventos;

namespace D28.Dominio.Entidades;

public sealed class Pedido : RaizAgregado
{
    public const decimal ValorMinimoAtacadoPadrao = 150.00m;

    private readonly List<ItemPedido> _itens = [];

    public Guid ClienteId { get; private set; }
    public decimal ValorMinimoAplicado { get; private set; }
    public decimal ValorFrete { get; private set; }
    public decimal ValorDesconto { get; private set; }
    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    public decimal TotalProdutos => decimal.Round(_itens.Sum(i => i.Subtotal), 2, MidpointRounding.AwayFromZero);
    public decimal TotalProdutosComDesconto => decimal.Round(Math.Max(0m, TotalProdutos - ValorDesconto), 2, MidpointRounding.AwayFromZero);
    public decimal TotalPedido => decimal.Round(TotalProdutosComDesconto + ValorFrete, 2, MidpointRounding.AwayFromZero);

    private Pedido() { }

    public Pedido(
        Guid clienteId,
        IEnumerable<ItemPedido> itens,
        decimal? valorMinimoAtacado = null,
        decimal valorFrete = 0m,
        decimal valorDesconto = 0m)
    {
        if (clienteId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Cliente inválido para criação do pedido.");

        if (itens is null)
            throw new ExcecaoValidacaoDominio("A lista de itens do pedido é obrigatória.");

        var listaItens = itens.ToList();
        if (listaItens.Count == 0)
            throw new ExcecaoRegraNegocio("Adicione ao menos um produto ao pedido.", "PEDIDO_SEM_ITENS");

        var minimo = valorMinimoAtacado ?? ValorMinimoAtacadoPadrao;
        if (minimo <= 0)
            throw new ExcecaoValidacaoDominio("O valor mínimo de atacado configurado deve ser maior que zero.");

        if (valorFrete < 0)
            throw new ExcecaoValidacaoDominio("O valor do frete não pode ser negativo.");

        if (valorDesconto < 0)
            throw new ExcecaoValidacaoDominio("O valor do desconto não pode ser negativo.");

        ClienteId = clienteId;
        ValorMinimoAplicado = decimal.Round(minimo, 2, MidpointRounding.AwayFromZero);
        ValorFrete = decimal.Round(valorFrete, 2, MidpointRounding.AwayFromZero);
        ValorDesconto = decimal.Round(valorDesconto, 2, MidpointRounding.AwayFromZero);
        _itens.AddRange(listaItens);

        // Regra comercial D28 Atacado: frete nunca compõe o valor mínimo de produtos.
        if (TotalProdutos < ValorMinimoAplicado)
        {
            var faltante = decimal.Round(ValorMinimoAplicado - TotalProdutos, 2, MidpointRounding.AwayFromZero);
            throw new ExcecaoRegraNegocio(
                $"O pedido mínimo para atacado é R$ {ValorMinimoAplicado:N2} em produtos (sem frete). Faltam R$ {faltante:N2} para atingir o mínimo.",
                "PEDIDO_ABAIXO_DO_MINIMO");
        }

        RegistrarEvento(new PedidoCriadoEvento(Id, ClienteId, TotalProdutos));
    }

    public static decimal CalcularValorFaltanteParaMinimo(decimal totalProdutos, decimal valorMinimo = ValorMinimoAtacadoPadrao)
    {
        var restante = valorMinimo - totalProdutos;
        return restante > 0 ? decimal.Round(restante, 2, MidpointRounding.AwayFromZero) : 0m;
    }
}
