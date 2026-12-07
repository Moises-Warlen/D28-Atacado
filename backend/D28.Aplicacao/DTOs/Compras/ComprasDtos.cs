using D28.Dominio.Enumeradores;

namespace D28.Aplicacao.DTOs.Compras;

public sealed record AdicionarItemCarrinhoEntradaDto(
    Guid ProdutoId,
    Guid? VariacaoProdutoId,
    int Quantidade);

public sealed record AtualizarQuantidadeItemCarrinhoEntradaDto(int Quantidade);

public sealed record AplicarCupomEntradaDto(string Codigo);

public sealed record ItemCarrinhoDto(
    Guid Id,
    Guid ProdutoId,
    Guid? VariacaoProdutoId,
    string NomeProduto,
    string? Cor,
    string? Tamanho,
    string? ImagemUrl,
    decimal PrecoUnitario,
    int Quantidade,
    decimal Subtotal);

public sealed record CarrinhoDto(
    Guid Id,
    string ChaveSessao,
    IReadOnlyList<ItemCarrinhoDto> Itens,
    int QuantidadeTotalPecas,
    decimal SubtotalProdutos,
    string? CupomCodigo,
    decimal ValorDesconto,
    decimal TotalComDescontoSemFrete,
    decimal PedidoMinimoAtacado,
    decimal ValorFaltanteParaMinimo,
    bool AtingiuPedidoMinimo,
    string MensagemPedidoMinimo);

public sealed record CotacaoFreteEntradaDto(
    string CepDestino,
    decimal SubtotalProdutos);

public sealed record OpcaoFreteDto(
    Guid? RegraFreteId,
    string? CodigoServicoExterno,
    string Origem,
    string Nome,
    string Modalidade,
    decimal Valor,
    int PrazoEstimadoDias,
    bool FreteGratis);

public sealed record RespostaCotacaoFreteDto(
    string CepDestino,
    string? Cidade,
    string? Estado,
    IReadOnlyList<OpcaoFreteDto> Opcoes,
    string? Aviso);

public sealed record CheckoutEntradaDto(
    Guid EnderecoClienteId,
    Guid? RegraFreteId,
    MetodoPagamento MetodoPagamento,
    int Parcelas = 1,
    string? CupomCodigo = null,
    string? TokenCartao = null,
    string? UltimosQuatroDigitosCartao = null,
    string? BandeiraCartao = null,
    string? Observacoes = null,
    string? CodigoServicoFreteExterno = null);

public sealed record ItemPedidoDto(
    Guid Id,
    Guid ProdutoId,
    Guid? VariacaoProdutoId,
    string CodigoSku,
    string NomeProduto,
    string? Cor,
    string? Tamanho,
    decimal PrecoUnitario,
    int Quantidade,
    decimal Subtotal);

public sealed record PagamentoResumoDto(
    Guid Id,
    MetodoPagamento Metodo,
    StatusPagamento Status,
    string Provedor,
    string? ReferenciaExterna,
    decimal Valor,
    string? CodigoPixCopiaCola,
    string? QrCodePixBase64,
    string? UltimosQuatroDigitosCartao,
    string? BandeiraCartao,
    int Parcelas,
    DateTime? ExpiraEmUtc,
    DateTime? PagoEmUtc,
    string? MotivoRecusa);

public sealed record EventoRastreamentoDto(
    Guid Id,
    string Descricao,
    string? Local,
    DateTime OcorridoEmUtc);

public sealed record RastreamentoResumoDto(
    Guid Id,
    string Transportadora,
    string CodigoRastreamento,
    string? UrlRastreamento,
    StatusEntrega Status,
    DateTime? PrevisaoEntregaUtc,
    IReadOnlyList<EventoRastreamentoDto> Eventos);

public sealed record PedidoResumoDto(
    Guid Id,
    string NumeroPedido,
    Guid ClienteId,
    StatusPedido Status,
    decimal ValorSubtotalProdutos,
    decimal ValorDesconto,
    decimal ValorFrete,
    decimal ValorTotal,
    string? CupomCodigo,
    string? ModalidadeFrete,
    int? PrazoEntregaDias,
    string EnderecoEntregaJson,
    DateTime CriadoEmUtc,
    IReadOnlyList<ItemPedidoDto> Itens,
    PagamentoResumoDto? Pagamento,
    RastreamentoResumoDto? Rastreamento);

public sealed record WebhookPagamentoEntradaDto(
    string EventoExternoId,
    string ReferenciaExterna,
    string TipoEvento,
    StatusPagamento NovoStatus,
    string? MotivoRecusa = null);
