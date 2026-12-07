using D28.Dominio.Comum;
using D28.Dominio.Enumeradores;

namespace D28.Dominio.Entidades;

public sealed class Banner : RaizAgregado
{
    public string Titulo { get; private set; }
    public string? Subtitulo { get; private set; }
    public string? TextoBotao { get; private set; }
    public string? LinkDestino { get; private set; }
    public string ImagemDesktopUrl { get; private set; }
    public string? ImagemMobileUrl { get; private set; }
    public int Ordem { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime? ValidoDeUtc { get; private set; }
    public DateTime? ValidoAteUtc { get; private set; }

    private Banner()
    {
        Titulo = string.Empty;
        ImagemDesktopUrl = string.Empty;
    }

    public Banner(
        string titulo,
        string imagemDesktopUrl,
        string? subtitulo = null,
        string? textoBotao = null,
        string? linkDestino = null,
        string? imagemMobileUrl = null,
        int ordem = 0)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ExcecaoValidacaoDominio("Título do banner é obrigatório.");
        if (string.IsNullOrWhiteSpace(imagemDesktopUrl))
            throw new ExcecaoValidacaoDominio("URL da imagem desktop do banner é obrigatória.");

        Titulo = titulo.Trim();
        Subtitulo = subtitulo?.Trim();
        TextoBotao = textoBotao?.Trim();
        LinkDestino = linkDestino?.Trim();
        ImagemDesktopUrl = imagemDesktopUrl.Trim();
        ImagemMobileUrl = imagemMobileUrl?.Trim();
        Ordem = ordem;
        Ativo = true;
    }
}

public sealed class ConfiguracaoLoja : RaizAgregado
{
    public string NomeLoja { get; private set; }
    public string? CnpjLoja { get; private set; }
    public string? EmailContato { get; private set; }
    public string? TelefoneContato { get; private set; }
    public string? WhatsAppContato { get; private set; }
    public string? InstagramUrl { get; private set; }
    public decimal PedidoMinimoAtacado { get; private set; }
    public bool ExigirAprovacaoClienteParaPrecos { get; private set; }
    public bool PermitirCadastroPf { get; private set; }
    public bool PermitirCadastroPj { get; private set; }
    public TipoDocumentoExigido DocumentoExigidoPf { get; private set; }
    public TipoDocumentoExigido DocumentoExigidoPj { get; private set; }
    public string ProvedorPagamentoAtivo { get; private set; }
    public string? PoliticaPrivacidadeTexto { get; private set; }
    public string? TermosUsoTexto { get; private set; }

    private ConfiguracaoLoja()
    {
        NomeLoja = "DZ8 Atacado";
        ProvedorPagamentoAtivo = "NaoConfigurado";
    }

    public static ConfiguracaoLoja CriarPadrao() => new()
    {
        NomeLoja = "DZ8 Atacado",
        PedidoMinimoAtacado = Pedido.ValorMinimoAtacadoPadrao,
        ExigirAprovacaoClienteParaPrecos = false,
        PermitirCadastroPf = true,
        PermitirCadastroPj = true,
        DocumentoExigidoPf = TipoDocumentoExigido.ApenasCpf,
        DocumentoExigidoPj = TipoDocumentoExigido.ApenasCnpj,
        ProvedorPagamentoAtivo = "NaoConfigurado"
    };

    public void AtualizarPedidoMinimo(decimal novoValor)
    {
        if (novoValor <= 0)
            throw new ExcecaoValidacaoDominio("O pedido mínimo de atacado deve ser maior que zero.");

        PedidoMinimoAtacado = decimal.Round(novoValor, 2, MidpointRounding.AwayFromZero);
        MarcarComoAtualizado();
    }

    public void AtualizarPoliticaCadastro(
        bool exigirAprovacaoClienteParaPrecos,
        bool permitirCadastroPf,
        bool permitirCadastroPj,
        TipoDocumentoExigido documentoExigidoPf,
        TipoDocumentoExigido documentoExigidoPj)
    {
        if (!permitirCadastroPf && !permitirCadastroPj)
            throw new ExcecaoRegraNegocio("Ao menos um tipo de cadastro (PF ou PJ) deve permanecer habilitado.");

        ExigirAprovacaoClienteParaPrecos = exigirAprovacaoClienteParaPrecos;
        PermitirCadastroPf = permitirCadastroPf;
        PermitirCadastroPj = permitirCadastroPj;
        DocumentoExigidoPf = documentoExigidoPf;
        DocumentoExigidoPj = documentoExigidoPj;
        MarcarComoAtualizado();
    }

    public void AtualizarInformacoesInstitucionais(
        string nomeLoja,
        string? cnpjLoja,
        string? emailContato,
        string? telefoneContato,
        string? whatsAppContato,
        string? instagramUrl)
    {
        if (string.IsNullOrWhiteSpace(nomeLoja))
            throw new ExcecaoValidacaoDominio("Nome da loja é obrigatório.");

        NomeLoja = nomeLoja.Trim();
        CnpjLoja = cnpjLoja?.Trim();
        EmailContato = emailContato?.Trim();
        TelefoneContato = telefoneContato?.Trim();
        WhatsAppContato = whatsAppContato?.Trim();
        InstagramUrl = instagramUrl?.Trim();
        MarcarComoAtualizado();
    }
}

public sealed class LogAuditoria : EntidadeBase
{
    public Guid? UsuarioId { get; private set; }
    public string TipoUsuario { get; private set; }
    public string Acao { get; private set; }
    public string Entidade { get; private set; }
    public string? EntidadeId { get; private set; }
    public string? Detalhes { get; private set; }
    public string? EnderecoIp { get; private set; }
    public string? CorrelacaoId { get; private set; }

    private LogAuditoria()
    {
        TipoUsuario = string.Empty;
        Acao = string.Empty;
        Entidade = string.Empty;
    }

    public LogAuditoria(
        Guid? usuarioId,
        string tipoUsuario,
        string acao,
        string entidade,
        string? entidadeId = null,
        string? detalhes = null,
        string? enderecoIp = null,
        string? correlacaoId = null)
    {
        UsuarioId = usuarioId;
        TipoUsuario = string.IsNullOrWhiteSpace(tipoUsuario) ? "Sistema" : tipoUsuario.Trim();
        Acao = acao.Trim();
        Entidade = entidade.Trim();
        EntidadeId = entidadeId?.Trim();
        Detalhes = detalhes;
        EnderecoIp = enderecoIp?.Trim();
        CorrelacaoId = correlacaoId?.Trim();
    }
}
