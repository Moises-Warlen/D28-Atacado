using D28.Dominio.Comum;
using D28.Dominio.Enumeradores;
using D28.Dominio.Eventos;

namespace D28.Dominio.Entidades;

public sealed class Pagamento : RaizAgregado
{
    private readonly List<TransacaoPagamento> _transacoes = [];

    public Guid PedidoId { get; private set; }
    public MetodoPagamento Metodo { get; private set; }
    public StatusPagamento Status { get; private set; }
    public string Provedor { get; private set; }
    public string? ReferenciaExterna { get; private set; }
    public decimal Valor { get; private set; }
    public string? CodigoPixCopiaCola { get; private set; }
    public string? QrCodePixBase64 { get; private set; }
    public string? UltimosQuatroDigitosCartao { get; private set; }
    public string? BandeiraCartao { get; private set; }
    public int Parcelas { get; private set; }
    public DateTime? ExpiraEmUtc { get; private set; }
    public DateTime? PagoEmUtc { get; private set; }
    public string? MotivoRecusa { get; private set; }

    public IReadOnlyCollection<TransacaoPagamento> Transacoes => _transacoes.AsReadOnly();

    private Pagamento() => Provedor = string.Empty;

    public Pagamento(
        Guid pedidoId,
        MetodoPagamento metodo,
        string provedor,
        decimal valor,
        int parcelas = 1)
    {
        if (pedidoId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Pedido inválido para o pagamento.");
        if (string.IsNullOrWhiteSpace(provedor))
            throw new ExcecaoValidacaoDominio("Informe o provedor de pagamento.");
        if (valor <= 0)
            throw new ExcecaoValidacaoDominio("O valor do pagamento deve ser maior que zero.");
        if (parcelas < 1 || parcelas > 12)
            throw new ExcecaoValidacaoDominio("Número de parcelas deve estar entre 1 e 12.");

        PedidoId = pedidoId;
        Metodo = metodo;
        Status = StatusPagamento.Pendente;
        Provedor = provedor.Trim();
        Valor = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
        Parcelas = metodo == MetodoPagamento.CartaoCredito ? parcelas : 1;
    }

    public void RegistrarCobrancaGerada(
        string referenciaExterna,
        string? codigoPixCopiaCola = null,
        string? qrCodePixBase64 = null,
        DateTime? expiraEmUtc = null,
        string? ultimosQuatroDigitos = null,
        string? bandeiraCartao = null)
    {
        if (string.IsNullOrWhiteSpace(referenciaExterna))
            throw new ExcecaoValidacaoDominio("Referência externa do gateway é obrigatória.");

        if (ultimosQuatroDigitos is not null && ultimosQuatroDigitos.Trim().Length != 4)
            throw new ExcecaoValidacaoDominio("Por segurança (PCI-DSS), armazene apenas os 4 últimos dígitos do cartão.");

        ReferenciaExterna = referenciaExterna.Trim();
        CodigoPixCopiaCola = codigoPixCopiaCola;
        QrCodePixBase64 = qrCodePixBase64;
        ExpiraEmUtc = expiraEmUtc;
        UltimosQuatroDigitosCartao = ultimosQuatroDigitos?.Trim();
        BandeiraCartao = bandeiraCartao?.Trim();
        MarcarComoAtualizado();
    }

    /// <summary>
    /// Processa uma notificação de webhook garantindo idempotência pelo EventoExternoId.
    /// Retorna false quando o evento já foi processado anteriormente.
    /// </summary>
    public bool ProcessarEventoWebhook(
        string eventoExternoId,
        string tipoEvento,
        StatusPagamento novoStatus,
        string? payloadResumido = null,
        string? motivoRecusa = null)
    {
        if (string.IsNullOrWhiteSpace(eventoExternoId))
            throw new ExcecaoValidacaoDominio("Identificador do evento externo do webhook é obrigatório.");

        var idNormalizado = eventoExternoId.Trim();
        if (_transacoes.Any(t => t.EventoExternoId == idNormalizado))
            return false;

        _transacoes.Add(new TransacaoPagamento(
            Id,
            idNormalizado,
            tipoEvento,
            novoStatus,
            payloadResumido,
            sucesso: novoStatus is StatusPagamento.Aprovado or StatusPagamento.Autorizado or StatusPagamento.Pendente,
            mensagemErro: motivoRecusa));

        if (Status == StatusPagamento.Aprovado && novoStatus == StatusPagamento.Pendente)
            return true; // Não regride pagamento já aprovado

        Status = novoStatus;
        MotivoRecusa = motivoRecusa?.Trim();

        if (novoStatus == StatusPagamento.Aprovado && PagoEmUtc is null)
        {
            PagoEmUtc = DateTime.UtcNow;
            RegistrarEvento(new PagamentoConfirmadoEvento(Id, PedidoId, Valor));
        }

        MarcarComoAtualizado();
        return true;
    }
}

public sealed class TransacaoPagamento : EntidadeBase
{
    public Guid PagamentoId { get; private set; }
    public string EventoExternoId { get; private set; }
    public string TipoEvento { get; private set; }
    public StatusPagamento StatusRetornado { get; private set; }
    public string? PayloadResumido { get; private set; }
    public bool Sucesso { get; private set; }
    public string? MensagemErro { get; private set; }

    private TransacaoPagamento()
    {
        EventoExternoId = string.Empty;
        TipoEvento = string.Empty;
    }

    public TransacaoPagamento(
        Guid pagamentoId,
        string eventoExternoId,
        string tipoEvento,
        StatusPagamento statusRetornado,
        string? payloadResumido,
        bool sucesso,
        string? mensagemErro)
    {
        PagamentoId = pagamentoId;
        EventoExternoId = eventoExternoId.Trim();
        TipoEvento = string.IsNullOrWhiteSpace(tipoEvento) ? "webhook" : tipoEvento.Trim();
        StatusRetornado = statusRetornado;
        PayloadResumido = payloadResumido;
        Sucesso = sucesso;
        MensagemErro = mensagemErro?.Trim();
    }
}
