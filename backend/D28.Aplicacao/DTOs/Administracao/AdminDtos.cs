using D28.Dominio.Enumeradores;

namespace D28.Aplicacao.DTOs.Administracao;

public sealed record DashboardAdminDto(
    decimal TotalVendasAprovadas,
    decimal FaturamentoPeriodo,
    int PedidosRealizados,
    int PedidosPendentes,
    int ClientesCadastrados,
    int ClientesAguardandoAprovacao,
    int ProdutosCadastrados,
    int ProdutosComEstoqueBaixo,
    decimal PedidoMinimoConfigurado);

public sealed record SalvarCategoriaEntradaDto(
    string Nome,
    string? Descricao,
    Guid? CategoriaPaiId,
    int OrdemExibicao = 0,
    string? SlugCustomizado = null,
    bool Ativa = true);

public sealed record SalvarProdutoEntradaDto(
    string Nome,
    string Descricao,
    string CodigoSku,
    Guid? CategoriaId,
    decimal PrecoAtacado,
    decimal? PrecoPromocional,
    int Estoque,
    bool Destaque = false,
    bool Lancamento = false,
    bool MaisVendido = false,
    bool EmOferta = false,
    bool EhDemonstrativo = false);

public sealed record AdicionarVariacaoEntradaDto(
    string Cor,
    string Tamanho,
    int Estoque,
    string? CodigoSkuVariacao = null,
    decimal PrecoAdicional = 0m,
    string? CodigoCorHex = null,
    int EstoqueMinimoAlerta = 5);

public sealed record AtualizarEstoqueVariacaoEntradaDto(int NovoEstoque);

public sealed record AdicionarImagemProdutoEntradaDto(
    string Url,
    string? TextoAlternativo = null,
    int Ordem = 0,
    bool Principal = false);

public sealed record AtualizarPromocaoProdutoEntradaDto(
    decimal? PrecoPromocional,
    bool EmOferta);

public sealed record AlterarStatusPedidoEntradaDto(
    StatusPedido NovoStatus,
    string? Observacao);

public sealed record RegistrarRastreamentoEntradaDto(
    string Transportadora,
    string CodigoRastreamento,
    string? UrlRastreamento,
    DateTime? PrevisaoEntregaUtc);

public sealed record AdicionarEventoRastreamentoEntradaDto(
    StatusEntrega NovoStatus,
    string Descricao,
    string? Local);

public sealed record CriarCupomEntradaDto(
    string Codigo,
    string Descricao,
    TipoDesconto TipoDesconto,
    decimal ValorDesconto,
    decimal ValorMinimoProdutos,
    DateTime ValidoDeUtc,
    DateTime ValidoAteUtc,
    int? LimiteUsosTotal = null);

public sealed record CriarRegraFreteEntradaDto(
    string Nome,
    string Modalidade,
    TipoCalculoFrete TipoCalculo,
    decimal ValorFixo,
    int PrazoEstimadoDias,
    string? UfDestino = null,
    string? CepInicio = null,
    string? CepFim = null,
    decimal? ValorMinimoFreteGratis = null,
    int Ordem = 0);

public sealed record CriarBannerEntradaDto(
    string Titulo,
    string ImagemDesktopUrl,
    string? Subtitulo = null,
    string? TextoBotao = null,
    string? LinkDestino = null,
    string? ImagemMobileUrl = null,
    int Ordem = 0);

public sealed record ConfiguracaoLojaDto(
    string NomeLoja,
    string? CnpjLoja,
    string? EmailContato,
    string? TelefoneContato,
    string? WhatsAppContato,
    string? InstagramUrl,
    decimal PedidoMinimoAtacado,
    bool ExigirAprovacaoClienteParaPrecos,
    bool PermitirCadastroPf,
    bool PermitirCadastroPj,
    TipoDocumentoExigido DocumentoExigidoPf,
    TipoDocumentoExigido DocumentoExigidoPj,
    string ProvedorPagamentoAtivo);

public sealed record CriarUsuarioAdminEntradaDto(
    string NomeCompleto,
    string Email,
    string Senha,
    PerfilAdministrativo Perfil);
