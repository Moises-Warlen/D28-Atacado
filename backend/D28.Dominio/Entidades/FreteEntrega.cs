using D28.Dominio.Comum;
using D28.Dominio.Enumeradores;

namespace D28.Dominio.Entidades;

public sealed class RegraFrete : RaizAgregado
{
    public string Nome { get; private set; }
    public string Modalidade { get; private set; }
    public TipoCalculoFrete TipoCalculo { get; private set; }
    public string? UfDestino { get; private set; }
    public string? CepInicio { get; private set; }
    public string? CepFim { get; private set; }
    public decimal ValorFixo { get; private set; }
    public decimal? ValorMinimoFreteGratis { get; private set; }
    public int PrazoEstimadoDias { get; private set; }
    public int Ordem { get; private set; }
    public bool Ativa { get; private set; }

    private RegraFrete()
    {
        Nome = string.Empty;
        Modalidade = string.Empty;
    }

    public RegraFrete(
        string nome,
        string modalidade,
        TipoCalculoFrete tipoCalculo,
        decimal valorFixo,
        int prazoEstimadoDias,
        string? ufDestino = null,
        string? cepInicio = null,
        string? cepFim = null,
        decimal? valorMinimoFreteGratis = null,
        int ordem = 0)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoValidacaoDominio("Nome da regra de frete é obrigatório.");
        if (string.IsNullOrWhiteSpace(modalidade))
            throw new ExcecaoValidacaoDominio("Modalidade de frete é obrigatória.");
        if (valorFixo < 0)
            throw new ExcecaoValidacaoDominio("Valor do frete não pode ser negativo.");
        if (prazoEstimadoDias < 0)
            throw new ExcecaoValidacaoDominio("Prazo estimado de entrega inválido.");

        Nome = nome.Trim();
        Modalidade = modalidade.Trim();
        TipoCalculo = tipoCalculo;
        ValorFixo = decimal.Round(valorFixo, 2, MidpointRounding.AwayFromZero);
        PrazoEstimadoDias = prazoEstimadoDias;
        UfDestino = ufDestino?.Trim().ToUpperInvariant();
        CepInicio = cepInicio?.Trim();
        CepFim = cepFim?.Trim();
        ValorMinimoFreteGratis = valorMinimoFreteGratis.HasValue
            ? decimal.Round(valorMinimoFreteGratis.Value, 2, MidpointRounding.AwayFromZero)
            : null;
        Ordem = ordem;
        Ativa = true;
    }

    public decimal CalcularValor(decimal subtotalProdutos)
    {
        if (TipoCalculo == TipoCalculoFrete.RetiradaNaLoja)
            return 0m;

        if (ValorMinimoFreteGratis.HasValue && subtotalProdutos >= ValorMinimoFreteGratis.Value)
            return 0m;

        return ValorFixo;
    }
}

public sealed class RastreamentoEntrega : RaizAgregado
{
    private readonly List<EventoRastreamento> _eventos = [];

    public Guid PedidoId { get; private set; }
    public string Transportadora { get; private set; }
    public string CodigoRastreamento { get; private set; }
    public string? UrlRastreamento { get; private set; }
    public StatusEntrega Status { get; private set; }
    public DateTime? PrevisaoEntregaUtc { get; private set; }

    public IReadOnlyCollection<EventoRastreamento> Eventos => _eventos.AsReadOnly();

    private RastreamentoEntrega()
    {
        Transportadora = string.Empty;
        CodigoRastreamento = string.Empty;
    }

    public RastreamentoEntrega(
        Guid pedidoId,
        string transportadora,
        string codigoRastreamento,
        string? urlRastreamento = null,
        DateTime? previsaoEntregaUtc = null)
    {
        if (pedidoId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Pedido inválido para o rastreamento.");
        if (string.IsNullOrWhiteSpace(transportadora))
            throw new ExcecaoValidacaoDominio("Informe a transportadora.");
        if (string.IsNullOrWhiteSpace(codigoRastreamento))
            throw new ExcecaoValidacaoDominio("Informe o código de rastreamento.");

        PedidoId = pedidoId;
        Transportadora = transportadora.Trim();
        CodigoRastreamento = codigoRastreamento.Trim().ToUpperInvariant();
        UrlRastreamento = urlRastreamento?.Trim();
        Status = StatusEntrega.AguardandoPostagem;
        PrevisaoEntregaUtc = previsaoEntregaUtc;
    }

    public void RegistrarEvento(StatusEntrega novoStatus, string descricao, string? local = null, DateTime? ocorridoEmUtc = null)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ExcecaoValidacaoDominio("Descrição do evento de rastreamento é obrigatória.");

        Status = novoStatus;
        _eventos.Add(new EventoRastreamento(Id, descricao.Trim(), local?.Trim(), ocorridoEmUtc ?? DateTime.UtcNow));
        MarcarComoAtualizado();
    }
}

public sealed class EventoRastreamento : EntidadeBase
{
    public Guid RastreamentoEntregaId { get; private set; }
    public string Descricao { get; private set; }
    public string? Local { get; private set; }
    public DateTime OcorridoEmUtc { get; private set; }

    private EventoRastreamento() => Descricao = string.Empty;

    public EventoRastreamento(Guid rastreamentoEntregaId, string descricao, string? local, DateTime ocorridoEmUtc)
    {
        RastreamentoEntregaId = rastreamentoEntregaId;
        Descricao = descricao;
        Local = local;
        OcorridoEmUtc = ocorridoEmUtc;
    }
}
