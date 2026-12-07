using D28.Dominio.Comum;
using D28.Dominio.Enumeradores;
using D28.Dominio.Eventos;
using D28.Dominio.ObjetosDeValor;

namespace D28.Dominio.Entidades;

public sealed class Cliente : RaizAgregado
{
    private readonly List<EnderecoCliente> _enderecos = [];

    public string NomeCompleto { get; private set; }
    public TipoPessoa TipoPessoa { get; private set; }
    public string? Documento { get; private set; }
    public string Email { get; private set; }
    public string Telefone { get; private set; }
    public string WhatsApp { get; private set; }
    public string SenhaHash { get; private set; }
    public StatusCliente Status { get; private set; }
    public string? MotivoStatus { get; private set; }
    public DateTime? AprovadoEmUtc { get; private set; }
    public Guid? AprovadoPorUsuarioId { get; private set; }
    public string? TokenRecuperacaoSenhaHash { get; private set; }
    public DateTime? TokenRecuperacaoExpiraEmUtc { get; private set; }
    public DateTime ConsentimentoLgpdEmUtc { get; private set; }

    public IReadOnlyCollection<EnderecoCliente> Enderecos => _enderecos.AsReadOnly();

    private Cliente()
    {
        NomeCompleto = string.Empty;
        Email = string.Empty;
        Telefone = string.Empty;
        WhatsApp = string.Empty;
        SenhaHash = string.Empty;
    }

    public Cliente(
        string nomeCompleto,
        TipoPessoa tipoPessoa,
        string? documento,
        string email,
        string telefone,
        string whatsApp,
        string senhaHash,
        TipoDocumentoExigido politicaDocumento = TipoDocumentoExigido.CpfOuCnpj,
        bool consentimentoLgpd = true,
        bool aprovarAutomaticamente = false)
    {
        if (string.IsNullOrWhiteSpace(nomeCompleto) || nomeCompleto.Trim().Length < 3)
            throw new ExcecaoValidacaoDominio("Informe o nome completo com pelo menos 3 caracteres.");

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new ExcecaoValidacaoDominio("O hash da senha é obrigatório.");

        if (!consentimentoLgpd)
            throw new ExcecaoRegraNegocio("É necessário aceitar a Política de Privacidade (LGPD) para concluir o cadastro.", "LGPD_NAO_ACEITA");

        var emailValidado = new Email(email);
        var telefoneValidado = new Telefone(telefone);
        var whatsAppValidado = new Telefone(string.IsNullOrWhiteSpace(whatsApp) ? telefone : whatsApp);
        var documentoValidado = ValidarDocumentoConformePolitica(documento, tipoPessoa, politicaDocumento);

        NomeCompleto = nomeCompleto.Trim();
        TipoPessoa = documentoValidado?.TipoPessoa ?? tipoPessoa;
        Documento = documentoValidado?.NumeroLimpo;
        Email = emailValidado.Endereco;
        Telefone = telefoneValidado.Valor;
        WhatsApp = whatsAppValidado.Valor;
        SenhaHash = senhaHash;
        Status = aprovarAutomaticamente ? StatusCliente.Aprovado : StatusCliente.AguardandoAprovacao;
        if (aprovarAutomaticamente)
        {
            AprovadoEmUtc = DateTime.UtcNow;
            MotivoStatus = "Aprovação automática liberada pela loja.";
        }
        ConsentimentoLgpdEmUtc = DateTime.UtcNow;

        RegistrarEvento(new ClienteCadastradoEvento(Id, Email));
    }

    public bool PodeVisualizarPrecosAtacado() => Status == StatusCliente.Aprovado;

    public bool PodeFinalizarPedido() => Status == StatusCliente.Aprovado;

    public void GarantirAprovadoParaCompra()
    {
        if (Status == StatusCliente.Aprovado)
            return;

        var mensagem = Status switch
        {
            StatusCliente.AguardandoAprovacao => "Seu cadastro atacado ainda está aguardando aprovação da equipe DZ8.",
            StatusCliente.Reprovado => "Seu cadastro atacado não foi aprovado. Entre em contato com o suporte DZ8.",
            StatusCliente.Bloqueado => "Sua conta está bloqueada para novas compras.",
            _ => "Conta não autorizada para compras no atacado."
        };

        throw new ExcecaoProibido(mensagem, "CLIENTE_NAO_APROVADO");
    }

    public void Aprovar(Guid usuarioAdminId, string? observacao = null)
    {
        if (usuarioAdminId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Usuário administrativo responsável pela aprovação é obrigatório.");

        var anterior = Status;
        Status = StatusCliente.Aprovado;
        MotivoStatus = observacao?.Trim();
        AprovadoEmUtc = DateTime.UtcNow;
        AprovadoPorUsuarioId = usuarioAdminId;
        MarcarComoAtualizado();

        RegistrarEvento(new ClienteStatusAlteradoEvento(Id, anterior, Status, usuarioAdminId));
    }

    public void Reprovar(Guid usuarioAdminId, string motivo)
    {
        if (usuarioAdminId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Usuário administrativo responsável é obrigatório.");

        if (string.IsNullOrWhiteSpace(motivo))
            throw new ExcecaoValidacaoDominio("Informe o motivo da reprovação do cadastro.");

        var anterior = Status;
        Status = StatusCliente.Reprovado;
        MotivoStatus = motivo.Trim();
        MarcarComoAtualizado();

        RegistrarEvento(new ClienteStatusAlteradoEvento(Id, anterior, Status, usuarioAdminId));
    }

    public void Bloquear(Guid usuarioAdminId, string motivo)
    {
        if (usuarioAdminId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Usuário administrativo responsável é obrigatório.");

        if (string.IsNullOrWhiteSpace(motivo))
            throw new ExcecaoValidacaoDominio("Informe o motivo do bloqueio do cliente.");

        var anterior = Status;
        Status = StatusCliente.Bloqueado;
        MotivoStatus = motivo.Trim();
        MarcarComoAtualizado();

        RegistrarEvento(new ClienteStatusAlteradoEvento(Id, anterior, Status, usuarioAdminId));
    }

    public void AtualizarDadosCadastrais(string nomeCompleto, string telefone, string whatsApp)
    {
        if (string.IsNullOrWhiteSpace(nomeCompleto) || nomeCompleto.Trim().Length < 3)
            throw new ExcecaoValidacaoDominio("Informe o nome completo com pelo menos 3 caracteres.");

        NomeCompleto = nomeCompleto.Trim();
        Telefone = new Telefone(telefone).Valor;
        WhatsApp = new Telefone(whatsApp).Valor;
        MarcarComoAtualizado();
    }

    public EnderecoCliente AdicionarEndereco(
        string rotulo,
        string destinatario,
        string cep,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cidade,
        string estado,
        bool principal = false)
    {
        var deveSerPrincipal = principal || _enderecos.Count == 0;
        if (deveSerPrincipal)
        {
            foreach (var existente in _enderecos)
                existente.DefinirComoPrincipal(false);
        }

        var endereco = new EnderecoCliente(
            Id, rotulo, destinatario, cep, logradouro, numero, complemento, bairro, cidade, estado, deveSerPrincipal);

        _enderecos.Add(endereco);
        MarcarComoAtualizado();
        return endereco;
    }

    public void DefinirTokenRecuperacaoSenha(string tokenHash, DateTime expiraEmUtc)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ExcecaoValidacaoDominio("Token de recuperação inválido.");

        TokenRecuperacaoSenhaHash = tokenHash;
        TokenRecuperacaoExpiraEmUtc = expiraEmUtc;
        MarcarComoAtualizado();
    }

    public void RedefinirSenha(string novaSenhaHash)
    {
        if (string.IsNullOrWhiteSpace(novaSenhaHash))
            throw new ExcecaoValidacaoDominio("Nova senha inválida.");

        SenhaHash = novaSenhaHash;
        TokenRecuperacaoSenhaHash = null;
        TokenRecuperacaoExpiraEmUtc = null;
        MarcarComoAtualizado();
    }

    private static DocumentoFiscal? ValidarDocumentoConformePolitica(
        string? documento,
        TipoPessoa tipoPessoa,
        TipoDocumentoExigido politica)
    {
        if (string.IsNullOrWhiteSpace(documento))
        {
            if (politica == TipoDocumentoExigido.Opcional)
                return null;

            throw new ExcecaoValidacaoDominio("Informe o documento obrigatório conforme configuração da loja.");
        }

        var doc = new DocumentoFiscal(documento);

        if (politica == TipoDocumentoExigido.ApenasCpf && doc.TipoPessoa != TipoPessoa.PessoaFisica)
            throw new ExcecaoRegraNegocio("Esta modalidade de cadastro exige CPF válido.", "DOCUMENTO_EXIGE_CPF");

        if (politica == TipoDocumentoExigido.ApenasCnpj && doc.TipoPessoa != TipoPessoa.PessoaJuridica)
            throw new ExcecaoRegraNegocio("Esta modalidade de cadastro exige CNPJ válido.", "DOCUMENTO_EXIGE_CNPJ");

        if (tipoPessoa == TipoPessoa.PessoaFisica && doc.TipoPessoa != TipoPessoa.PessoaFisica && politica == TipoDocumentoExigido.ApenasCpf)
            throw new ExcecaoValidacaoDominio("Pessoa Física deve informar CPF.");

        return doc;
    }
}

public sealed class EnderecoCliente : EntidadeBase
{
    public Guid ClienteId { get; private set; }
    public string Rotulo { get; private set; }
    public string Destinatario { get; private set; }
    public string Cep { get; private set; }
    public string Logradouro { get; private set; }
    public string Numero { get; private set; }
    public string? Complemento { get; private set; }
    public string Bairro { get; private set; }
    public string Cidade { get; private set; }
    public string Estado { get; private set; }
    public bool Principal { get; private set; }

    private EnderecoCliente()
    {
        Rotulo = string.Empty;
        Destinatario = string.Empty;
        Cep = string.Empty;
        Logradouro = string.Empty;
        Numero = string.Empty;
        Bairro = string.Empty;
        Cidade = string.Empty;
        Estado = string.Empty;
    }

    public EnderecoCliente(
        Guid clienteId,
        string rotulo,
        string destinatario,
        string cep,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cidade,
        string estado,
        bool principal)
    {
        if (clienteId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Cliente inválido para o endereço.");
        if (string.IsNullOrWhiteSpace(logradouro))
            throw new ExcecaoValidacaoDominio("Logradouro é obrigatório.");
        if (string.IsNullOrWhiteSpace(numero))
            throw new ExcecaoValidacaoDominio("Número do endereço é obrigatório.");
        if (string.IsNullOrWhiteSpace(bairro))
            throw new ExcecaoValidacaoDominio("Bairro é obrigatório.");
        if (string.IsNullOrWhiteSpace(cidade))
            throw new ExcecaoValidacaoDominio("Cidade é obrigatória.");
        if (string.IsNullOrWhiteSpace(estado) || estado.Trim().Length != 2)
            throw new ExcecaoValidacaoDominio("Informe a sigla do estado (UF com 2 letras).");

        ClienteId = clienteId;
        Rotulo = string.IsNullOrWhiteSpace(rotulo) ? "Principal" : rotulo.Trim();
        Destinatario = string.IsNullOrWhiteSpace(destinatario) ? "Destinatário" : destinatario.Trim();
        Cep = new Cep(cep).Valor;
        Logradouro = logradouro.Trim();
        Numero = numero.Trim();
        Complemento = complemento?.Trim();
        Bairro = bairro.Trim();
        Cidade = cidade.Trim();
        Estado = estado.Trim().ToUpperInvariant();
        Principal = principal;
    }

    public void DefinirComoPrincipal(bool principal)
    {
        Principal = principal;
        MarcarComoAtualizado();
    }
}
