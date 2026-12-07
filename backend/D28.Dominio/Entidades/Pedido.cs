using D28.Dominio.Comum;
using D28.Dominio.Enumeradores;
using D28.Dominio.Eventos;

namespace D28.Dominio.Entidades;

public sealed class Pedido : RaizAgregado
{
    public const decimal ValorMinimoAtacadoPadrao = 150.00m;

    private readonly List<ItemPedido> _itens = [];
    private readonly List<HistoricoStatusPedido> _historicoStatus = [];

    public string NumeroPedido { get; private set; }
    public Guid ClienteId { get; private set; }
    public StatusPedido Status { get; private set; }
    public decimal ValorMinimoAplicado { get; private set; }
    public decimal ValorSubtotalProdutos { get; private set; }
    public decimal ValorDesconto { get; private set; }
    public decimal ValorFrete { get; private set; }
    public decimal ValorTotal { get; private set; }
    public string? CupomCodigo { get; private set; }
    public string? ModalidadeFrete { get; private set; }
    public int? PrazoEntregaDias { get; private set; }
    public string EnderecoEntregaJson { get; private set; }
    public string? Observacoes { get; private set; }

    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();
    public IReadOnlyCollection<HistoricoStatusPedido> HistoricoStatus => _historicoStatus.AsReadOnly();

    public decimal TotalProdutos => ValorSubtotalProdutos;
    public decimal TotalProdutosComDesconto => decimal.Round(Math.Max(0m, ValorSubtotalProdutos - ValorDesconto), 2, MidpointRounding.AwayFromZero);
    public decimal TotalPedido => ValorTotal;

    private Pedido()
    {
        NumeroPedido = string.Empty;
        EnderecoEntregaJson = "{}";
    }

    public Pedido(
        Guid clienteId,
        IEnumerable<ItemPedido> itens,
        decimal? valorMinimoAtacado = null,
        decimal valorFrete = 0m,
        decimal valorDesconto = 0m,
        string? cupomCodigo = null,
        string? modalidadeFrete = null,
        int? prazoEntregaDias = null,
        string? enderecoEntregaJson = null,
        string? observacoes = null)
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

        var subtotal = decimal.Round(listaItens.Sum(i => i.Subtotal), 2, MidpointRounding.AwayFromZero);
        if (valorDesconto > subtotal)
            throw new ExcecaoRegraNegocio("O desconto não pode ultrapassar o valor dos produtos.");

        // Regra comercial D28 Atacado: frete NUNCA conta para atingir o valor mínimo.
        if (subtotal < minimo)
        {
            var faltante = decimal.Round(minimo - subtotal, 2, MidpointRounding.AwayFromZero);
            throw new ExcecaoRegraNegocio(
                $"O pedido mínimo para atacado é R$ {minimo:N2} em produtos (sem frete). Faltam R$ {faltante:N2} para atingir o mínimo.",
                "PEDIDO_ABAIXO_DO_MINIMO");
        }

        ClienteId = clienteId;
        NumeroPedido = GerarNumeroPedido(Id, CriadoEmUtc);
        Status = StatusPedido.AguardandoPagamento;
        ValorMinimoAplicado = decimal.Round(minimo, 2, MidpointRounding.AwayFromZero);
        ValorSubtotalProdutos = subtotal;
        ValorDesconto = decimal.Round(valorDesconto, 2, MidpointRounding.AwayFromZero);
        ValorFrete = decimal.Round(valorFrete, 2, MidpointRounding.AwayFromZero);
        ValorTotal = decimal.Round((ValorSubtotalProdutos - ValorDesconto) + ValorFrete, 2, MidpointRounding.AwayFromZero);
        CupomCodigo = string.IsNullOrWhiteSpace(cupomCodigo) ? null : cupomCodigo.Trim().ToUpperInvariant();
        ModalidadeFrete = modalidadeFrete?.Trim();
        PrazoEntregaDias = prazoEntregaDias;
        EnderecoEntregaJson = string.IsNullOrWhiteSpace(enderecoEntregaJson) ? "{}" : enderecoEntregaJson;
        Observacoes = observacoes?.Trim();

        foreach (var item in listaItens)
        {
            item.VincularPedido(Id);
            _itens.Add(item);
        }

        _historicoStatus.Add(new HistoricoStatusPedido(
            Id, StatusPedido.AguardandoPagamento, StatusPedido.AguardandoPagamento, "Pedido criado.", "Sistema"));

        RegistrarEvento(new PedidoCriadoEvento(Id, ClienteId, ValorSubtotalProdutos));
    }

    public void AlterarStatus(StatusPedido novoStatus, string responsavel, string? observacao = null)
    {
        if (Status == novoStatus)
            return;

        if (Status == StatusPedido.Cancelado)
            throw new ExcecaoRegraNegocio("Pedidos cancelados não podem mudar de status.", "TRANSICAO_STATUS_INVALIDA");

        if (Status == StatusPedido.Entregue)
            throw new ExcecaoRegraNegocio("Pedidos já entregues não podem ser alterados.", "TRANSICAO_STATUS_INVALIDA");

        if (novoStatus == StatusPedido.Cancelado && Status is StatusPedido.Enviado or StatusPedido.EmTransporte)
            throw new ExcecaoRegraNegocio("Pedidos já enviados ou em transporte não podem ser cancelados diretamente.", "CANCELAMENTO_NAO_PERMITIDO");

        var anterior = Status;
        Status = novoStatus;
        MarcarComoAtualizado();

        _historicoStatus.Add(new HistoricoStatusPedido(
            Id, anterior, novoStatus, observacao ?? $"Status alterado para {novoStatus}.", responsavel));

        RegistrarEvento(new PedidoStatusAlteradoEvento(Id, NumeroPedido, anterior, novoStatus));
    }

    public void ConfirmarPagamento(string responsavel = "WebhookPagamento") =>
        AlterarStatus(StatusPedido.PagamentoAprovado, responsavel, "Pagamento confirmado pelo gateway.");

    public void Cancelar(string motivo, string responsavel)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ExcecaoValidacaoDominio("Informe o motivo do cancelamento do pedido.");

        AlterarStatus(StatusPedido.Cancelado, responsavel, motivo.Trim());
    }

    public static decimal CalcularValorFaltanteParaMinimo(decimal totalProdutos, decimal valorMinimo = ValorMinimoAtacadoPadrao)
    {
        var restante = valorMinimo - totalProdutos;
        return restante > 0 ? decimal.Round(restante, 2, MidpointRounding.AwayFromZero) : 0m;
    }

    private static string GerarNumeroPedido(Guid id, DateTime criadoEmUtc) =>
        $"D28-{criadoEmUtc:yyyyMMdd}-{id.ToString("N")[..6].ToUpperInvariant()}";
}

public sealed class HistoricoStatusPedido : EntidadeBase
{
    public Guid PedidoId { get; private set; }
    public StatusPedido StatusAnterior { get; private set; }
    public StatusPedido StatusNovo { get; private set; }
    public string Observacao { get; private set; }
    public string Responsavel { get; private set; }

    private HistoricoStatusPedido()
    {
        Observacao = string.Empty;
        Responsavel = string.Empty;
    }

    public HistoricoStatusPedido(
        Guid pedidoId,
        StatusPedido statusAnterior,
        StatusPedido statusNovo,
        string observacao,
        string responsavel)
    {
        PedidoId = pedidoId;
        StatusAnterior = statusAnterior;
        StatusNovo = statusNovo;
        Observacao = observacao.Trim();
        Responsavel = string.IsNullOrWhiteSpace(responsavel) ? "Sistema" : responsavel.Trim();
    }
}
