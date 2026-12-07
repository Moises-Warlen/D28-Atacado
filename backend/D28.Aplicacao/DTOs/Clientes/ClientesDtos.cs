using D28.Dominio.Enumeradores;

namespace D28.Aplicacao.DTOs.Clientes;

public sealed record EnderecoEntradaDto(
    string Rotulo,
    string Destinatario,
    string Cep,
    string Logradouro,
    string Numero,
    string? Complemento,
    string Bairro,
    string Cidade,
    string Estado,
    bool Principal = true);

public sealed record CadastroClienteEntradaDto(
    string NomeCompleto,
    TipoPessoa TipoPessoa,
    string? Documento,
    string Email,
    string Telefone,
    string WhatsApp,
    string Senha,
    bool AceiteLgpd,
    EnderecoEntradaDto? EnderecoInicial);

public sealed record LoginEntradaDto(
    string Email,
    string Senha);

public sealed record AtualizarDadosClienteEntradaDto(
    string NomeCompleto,
    string Telefone,
    string WhatsApp);

public sealed record SolicitarRecuperacaoSenhaEntradaDto(string Email);

public sealed record RedefinirSenhaEntradaDto(
    string Email,
    string Token,
    string NovaSenha);

public sealed record DecisaoAprovacaoClienteEntradaDto(string? Motivo);

public sealed record EnderecoSaidaDto(
    Guid Id,
    string Rotulo,
    string Destinatario,
    string Cep,
    string Logradouro,
    string Numero,
    string? Complemento,
    string Bairro,
    string Cidade,
    string Estado,
    bool Principal);

public sealed record ClienteResumoDto(
    Guid Id,
    string NomeCompleto,
    TipoPessoa TipoPessoa,
    string? Documento,
    string Email,
    string Telefone,
    string WhatsApp,
    StatusCliente Status,
    string? MotivoStatus,
    bool PodeVisualizarPrecosAtacado,
    DateTime CriadoEmUtc,
    IReadOnlyList<EnderecoSaidaDto> Enderecos);

public sealed record RespostaAutenticacaoClienteDto(
    string Token,
    DateTime ExpiraEmUtc,
    ClienteResumoDto Cliente);

public sealed record UsuarioAdminResumoDto(
    Guid Id,
    string NomeCompleto,
    string Email,
    PerfilAdministrativo Perfil,
    bool Ativo,
    IReadOnlyList<string> Permissoes);

public sealed record RespostaAutenticacaoAdminDto(
    string Token,
    DateTime ExpiraEmUtc,
    UsuarioAdminResumoDto Usuario);
