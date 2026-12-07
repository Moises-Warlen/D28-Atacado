namespace D28.Aplicacao.DTOs.Sistema;

public sealed record RegrasComerciaisDto(
    string NomeLoja,
    string Modalidade,
    decimal PedidoMinimo,
    string Moeda,
    bool FreteContaParaMinimo,
    bool ExigirAprovacaoClienteParaPrecos);

public sealed record StatusSistemaDto(
    string Sistema,
    string Situacao,
    string BancoDeDados,
    bool AdminConfigurado,
    string Ambiente,
    DateTime VerificadoEmUtc);
