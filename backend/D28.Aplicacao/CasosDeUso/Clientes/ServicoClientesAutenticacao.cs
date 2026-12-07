using System.Security.Cryptography;
using System.Text;
using D28.Aplicacao.Comum;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.DTOs.Clientes;
using D28.Dominio.Comum;
using D28.Dominio.Contratos;
using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;
using D28.Dominio.ObjetosDeValor;

namespace D28.Aplicacao.CasosDeUso.Clientes;

public sealed class ServicoClientesAutenticacao(
    IRepositorioCliente repositorioCliente,
    IRepositorioUsuarioAdministrativo repositorioAdmin,
    IRepositorioLoja repositorioLoja,
    IUnidadeDeTrabalho unidadeDeTrabalho,
    IServicoHashSenha servicoHash,
    IServicoTokenJwt servicoToken,
    IContextoUsuarioAtual usuarioAtual)
{
    public async Task<RespostaAutenticacaoClienteDto> CadastrarClienteAsync(
        CadastroClienteEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entrada.Senha) || entrada.Senha.Length < 8)
            throw new ExcecaoValidacaoDominio("A senha deve possuir no mínimo 8 caracteres.");

        var emailValidado = new Email(entrada.Email);
        if (await repositorioCliente.ExisteEmailAsync(emailValidado.Endereco, cancellationToken: cancellationToken))
            throw new ExcecaoConflito("Já existe um cadastro com este e-mail.", "EMAIL_DUPLICADO");

        var configLoja = await repositorioLoja.ObterOuCriarConfiguracaoAsync(cancellationToken);

        if (entrada.TipoPessoa == TipoPessoa.PessoaFisica && !configLoja.PermitirCadastroPf)
            throw new ExcecaoRegraNegocio("O cadastro para Pessoa Física está temporariamente desabilitado.", "CADASTRO_PF_DESABILITADO");
        if (entrada.TipoPessoa == TipoPessoa.PessoaJuridica && !configLoja.PermitirCadastroPj)
            throw new ExcecaoRegraNegocio("O cadastro para Pessoa Jurídica está temporariamente desabilitado.", "CADASTRO_PJ_DESABILITADO");

        var politicaDoc = entrada.TipoPessoa == TipoPessoa.PessoaFisica
            ? configLoja.DocumentoExigidoPf
            : configLoja.DocumentoExigidoPj;

        var senhaHash = servicoHash.GerarHash(entrada.Senha);
        var aprovarAutomaticamente = !configLoja.ExigirAprovacaoClienteParaPrecos;
        var cliente = new Cliente(
            entrada.NomeCompleto,
            entrada.TipoPessoa,
            entrada.Documento,
            emailValidado.Endereco,
            entrada.Telefone,
            entrada.WhatsApp,
            senhaHash,
            politicaDoc,
            entrada.AceiteLgpd,
            aprovarAutomaticamente);

        if (!string.IsNullOrWhiteSpace(cliente.Documento) &&
            await repositorioCliente.ExisteDocumentoAsync(cliente.Documento, cancellationToken: cancellationToken))
        {
            throw new ExcecaoConflito("Já existe um cliente cadastrado com este CPF/CNPJ.", "DOCUMENTO_DUPLICADO");
        }

        if (entrada.EnderecoInicial is not null)
        {
            var e = entrada.EnderecoInicial;
            cliente.AdicionarEndereco(
                e.Rotulo,
                string.IsNullOrWhiteSpace(e.Destinatario) ? cliente.NomeCompleto : e.Destinatario,
                e.Cep,
                e.Logradouro,
                e.Numero,
                e.Complemento,
                e.Bairro,
                e.Cidade,
                e.Estado,
                principal: true);
        }

        await repositorioCliente.AdicionarAsync(cliente, cancellationToken);
        await repositorioLoja.AdicionarLogAuditoriaAsync(new LogAuditoria(
            cliente.Id, "Cliente", "CADASTRO_CLIENTE", nameof(Cliente), cliente.Id.ToString(),
            $"Cadastro criado com status {cliente.Status}.", usuarioAtual.EnderecoIp, usuarioAtual.CorrelacaoId), cancellationToken);

        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        var token = servicoToken.GerarTokenCliente(cliente);
        return new RespostaAutenticacaoClienteDto(token.Token, token.ExpiraEmUtc, MapearCliente(cliente));
    }

    public async Task<RespostaAutenticacaoClienteDto> EntrarClienteAsync(
        LoginEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entrada.Email) || string.IsNullOrWhiteSpace(entrada.Senha))
            throw new ExcecaoNaoAutorizado("Informe e-mail e senha válidos.");

        var cliente = await repositorioCliente.ObterPorEmailAsync(entrada.Email, cancellationToken);
        if (cliente is null || !servicoHash.Verificar(entrada.Senha, cliente.SenhaHash))
            throw new ExcecaoNaoAutorizado("E-mail ou senha inválidos.");

        if (cliente.Status == StatusCliente.Bloqueado)
            throw new ExcecaoProibido("Sua conta está bloqueada. Entre em contato com o atendimento D28.", "CONTA_BLOQUEADA");

        var token = servicoToken.GerarTokenCliente(cliente);
        return new RespostaAutenticacaoClienteDto(token.Token, token.ExpiraEmUtc, MapearCliente(cliente));
    }

    public async Task<RespostaAutenticacaoAdminDto> EntrarAdminAsync(
        LoginEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entrada.Email) || string.IsNullOrWhiteSpace(entrada.Senha))
            throw new ExcecaoNaoAutorizado("Informe e-mail e senha válidos.");

        var usuario = await repositorioAdmin.ObterPorEmailAsync(entrada.Email, cancellationToken);
        if (usuario is null || !usuario.Ativo || !servicoHash.Verificar(entrada.Senha, usuario.SenhaHash))
            throw new ExcecaoNaoAutorizado("Credenciais administrativas inválidas.");

        var perfil = await repositorioAdmin.ObterPerfilPorCodigoAsync(usuario.Perfil, cancellationToken);
        var permissoes = perfil?.Permissoes.Select(p => p.ChavePermissao).ToList() ?? [];

        usuario.RegistrarAcesso();
        await repositorioLoja.AdicionarLogAuditoriaAsync(new LogAuditoria(
            usuario.Id, "Admin", "LOGIN_ADMIN", nameof(UsuarioAdministrativo), usuario.Id.ToString(),
            $"Acesso realizado com perfil {usuario.Perfil}.", usuarioAtual.EnderecoIp, usuarioAtual.CorrelacaoId), cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        var token = servicoToken.GerarTokenAdmin(usuario, permissoes);
        var resumo = new UsuarioAdminResumoDto(usuario.Id, usuario.NomeCompleto, usuario.Email, usuario.Perfil, usuario.Ativo, permissoes);
        return new RespostaAutenticacaoAdminDto(token.Token, token.ExpiraEmUtc, resumo);
    }

    public async Task<ClienteResumoDto> ObterMeuPerfilAsync(CancellationToken cancellationToken = default)
    {
        var clienteId = ExigirClienteIdAutenticado();
        var cliente = await repositorioCliente.ObterPorIdAsync(clienteId, incluirEnderecos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Cliente não encontrado.");

        return MapearCliente(cliente);
    }

    public async Task<ClienteResumoDto> AtualizarMeusDadosAsync(
        AtualizarDadosClienteEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var clienteId = ExigirClienteIdAutenticado();
        var cliente = await repositorioCliente.ObterPorIdAsync(clienteId, incluirEnderecos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Cliente não encontrado.");

        cliente.AtualizarDadosCadastrais(entrada.NomeCompleto, entrada.Telefone, entrada.WhatsApp);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return MapearCliente(cliente);
    }

    public async Task<EnderecoSaidaDto> AdicionarEnderecoAsync(
        EnderecoEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var clienteId = ExigirClienteIdAutenticado();
        var cliente = await repositorioCliente.ObterPorIdAsync(clienteId, incluirEnderecos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Cliente não encontrado.");

        var endereco = cliente.AdicionarEndereco(
            entrada.Rotulo,
            string.IsNullOrWhiteSpace(entrada.Destinatario) ? cliente.NomeCompleto : entrada.Destinatario,
            entrada.Cep,
            entrada.Logradouro,
            entrada.Numero,
            entrada.Complemento,
            entrada.Bairro,
            entrada.Cidade,
            entrada.Estado,
            entrada.Principal);

        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return MapearEndereco(endereco);
    }

    public async Task<string?> SolicitarRecuperacaoSenhaAsync(
        SolicitarRecuperacaoSenhaEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var cliente = await repositorioCliente.ObterPorEmailAsync(entrada.Email, cancellationToken);
        if (cliente is null)
            return null; // Não vaza se o e-mail existe ou não em produção

        var tokenPlano = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        var tokenHash = HashSha256(tokenPlano);
        cliente.DefinirTokenRecuperacaoSenha(tokenHash, DateTime.UtcNow.AddMinutes(30));

        await repositorioLoja.AdicionarLogAuditoriaAsync(new LogAuditoria(
            cliente.Id, "Cliente", "SOLICITACAO_RECUPERACAO_SENHA", nameof(Cliente), cliente.Id.ToString(),
            "Token de recuperação de senha gerado (validade 30 min).", usuarioAtual.EnderecoIp, usuarioAtual.CorrelacaoId), cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return tokenPlano;
    }

    public async Task RedefinirSenhaAsync(
        RedefinirSenhaEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entrada.NovaSenha) || entrada.NovaSenha.Length < 8)
            throw new ExcecaoValidacaoDominio("A nova senha deve possuir no mínimo 8 caracteres.");

        var cliente = await repositorioCliente.ObterPorEmailAsync(entrada.Email, cancellationToken);
        if (cliente is null ||
            string.IsNullOrWhiteSpace(cliente.TokenRecuperacaoSenhaHash) ||
            !cliente.TokenRecuperacaoExpiraEmUtc.HasValue ||
            cliente.TokenRecuperacaoExpiraEmUtc.Value < DateTime.UtcNow)
        {
            throw new ExcecaoRegraNegocio("Token de recuperação inválido ou expirado.", "TOKEN_RECUPERACAO_INVALIDO");
        }

        var hashInformado = HashSha256(entrada.Token.Trim());
        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(hashInformado),
                Encoding.UTF8.GetBytes(cliente.TokenRecuperacaoSenhaHash)))
        {
            throw new ExcecaoRegraNegocio("Token de recuperação inválido ou expirado.", "TOKEN_RECUPERACAO_INVALIDO");
        }

        cliente.RedefinirSenha(servicoHash.GerarHash(entrada.NovaSenha));
        await repositorioLoja.AdicionarLogAuditoriaAsync(new LogAuditoria(
            cliente.Id, "Cliente", "SENHA_REDEFINIDA", nameof(Cliente), cliente.Id.ToString(),
            "Senha redefinida via token de recuperação.", usuarioAtual.EnderecoIp, usuarioAtual.CorrelacaoId), cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task<PaginaResultado<ClienteResumoDto>> ListarClientesAdminAsync(
        FiltroPaginacao paginacao,
        StatusCliente? status = null,
        string? busca = null,
        CancellationToken cancellationToken = default)
    {
        var (itens, total) = await repositorioCliente.ListarPaginadoAsync(
            paginacao.PaginaNormalizada, paginacao.TamanhoNormalizado, status, busca, cancellationToken);

        return new PaginaResultado<ClienteResumoDto>(
            itens.Select(MapearCliente).ToList(),
            paginacao.PaginaNormalizada,
            paginacao.TamanhoNormalizado,
            total);
    }

    public async Task<ClienteResumoDto> AlterarStatusClienteAsync(
        Guid clienteId,
        StatusCliente novoStatus,
        string? motivo,
        CancellationToken cancellationToken = default)
    {
        var adminId = usuarioAtual.UsuarioId ?? throw new ExcecaoNaoAutorizado();
        var cliente = await repositorioCliente.ObterPorIdAsync(clienteId, incluirEnderecos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Cliente não encontrado.");

        switch (novoStatus)
        {
            case StatusCliente.Aprovado:
                cliente.Aprovar(adminId, motivo);
                break;
            case StatusCliente.Reprovado:
                cliente.Reprovar(adminId, motivo ?? "Cadastro não atende aos critérios de atacado.");
                break;
            case StatusCliente.Bloqueado:
                cliente.Bloquear(adminId, motivo ?? "Conta bloqueada pela administração.");
                break;
            default:
                throw new ExcecaoValidacaoDominio("Status de destino inválido para esta operação.");
        }

        await repositorioLoja.AdicionarLogAuditoriaAsync(new LogAuditoria(
            adminId, "Admin", $"CLIENTE_{novoStatus.ToString().ToUpperInvariant()}", nameof(Cliente), cliente.Id.ToString(),
            motivo, usuarioAtual.EnderecoIp, usuarioAtual.CorrelacaoId), cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return MapearCliente(cliente);
    }

    private Guid ExigirClienteIdAutenticado()
    {
        if (!usuarioAtual.EstaAutenticado || usuarioAtual.TipoUsuario != "Cliente" || !usuarioAtual.UsuarioId.HasValue)
            throw new ExcecaoNaoAutorizado("Faça login na sua conta de cliente para continuar.");

        return usuarioAtual.UsuarioId.Value;
    }

    private static string HashSha256(string valor) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(valor)));

    public static ClienteResumoDto MapearCliente(Cliente c) => new(
        c.Id,
        c.NomeCompleto,
        c.TipoPessoa,
        c.Documento,
        c.Email,
        c.Telefone,
        c.WhatsApp,
        c.Status,
        c.MotivoStatus,
        c.PodeVisualizarPrecosAtacado(),
        c.CriadoEmUtc,
        c.Enderecos.Select(MapearEndereco).ToList());

    private static EnderecoSaidaDto MapearEndereco(EnderecoCliente e) => new(
        e.Id, e.Rotulo, e.Destinatario, e.Cep, e.Logradouro, e.Numero, e.Complemento, e.Bairro, e.Cidade, e.Estado, e.Principal);
}
