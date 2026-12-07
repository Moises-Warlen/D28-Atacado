using D28.Dominio.Enumeradores;

namespace D28.Aplicacao.Contratos;

public sealed record EnderecoCepDto(
    string Cep,
    string Logradouro,
    string Complemento,
    string Bairro,
    string Cidade,
    string Estado);

public interface IServicoConsultaCep
{
    Task<EnderecoCepDto?> ConsultarAsync(string cep, CancellationToken cancellationToken = default);
}

public sealed record ItemCotacaoTransportadoraDto(
    string Id,
    int LarguraCm,
    int AlturaCm,
    int ComprimentoCm,
    decimal PesoKg,
    decimal ValorSeguro,
    int Quantidade);

public sealed record OpcaoFreteTransportadoraDto(
    string CodigoServicoExterno,
    string Transportadora,
    string NomeServico,
    decimal Valor,
    int PrazoEstimadoDias);

public interface IServicoCotacaoTransportadora
{
    bool CredenciaisConfiguradas { get; }
    Task<IReadOnlyList<OpcaoFreteTransportadoraDto>> CotarAsync(
        string cepDestino,
        IReadOnlyList<ItemCotacaoTransportadoraDto> itens,
        CancellationToken cancellationToken = default);
}

public sealed record SolicitacaoCobrancaGateway(
    Guid PedidoId,
    string NumeroPedido,
    decimal Valor,
    MetodoPagamento Metodo,
    int Parcelas,
    string EmailPagador,
    string NomePagador,
    string? DocumentoPagador,
    string? TokenCartao = null,
    string? UltimosQuatroDigitos = null,
    string? BandeiraCartao = null);

public sealed record ResultadoCobrancaGateway(
    bool IntegracaoConfigurada,
    string Provedor,
    string ReferenciaExterna,
    StatusPagamento StatusInicial,
    string? CodigoPixCopiaCola = null,
    string? QrCodePixBase64 = null,
    DateTime? ExpiraEmUtc = null,
    string? Mensagem = null);

public interface IGatewayPagamento
{
    string NomeProvedor { get; }
    bool CredenciaisConfiguradas { get; }
    Task<ResultadoCobrancaGateway> CriarCobrancaAsync(SolicitacaoCobrancaGateway solicitacao, CancellationToken cancellationToken = default);
    bool ValidarAssinaturaWebhook(string payloadBruto, string? assinaturaRecebida);
}
