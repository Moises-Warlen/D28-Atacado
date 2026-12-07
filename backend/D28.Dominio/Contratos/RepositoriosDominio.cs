using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;

namespace D28.Dominio.Contratos;

public interface IRepositorioCategoria
{
    Task<Categoria?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Categoria?> ObterPorSlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Categoria>> ListarAtivasAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Categoria>> ListarTodasAsync(CancellationToken cancellationToken = default);
    Task AdicionarAsync(Categoria categoria, CancellationToken cancellationToken = default);
    void Remover(Categoria categoria);
}

public interface IRepositorioProduto
{
    Task<Produto?> ObterPorIdAsync(Guid id, bool incluirRelacionamentos = true, CancellationToken cancellationToken = default);
    Task<Produto?> ObterPorSlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<bool> ExisteSkuAsync(string codigoSku, Guid? ignorarProdutoId = null, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Produto> Itens, int Total)> ListarPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        string? busca = null,
        Guid? categoriaId = null,
        bool? apenasAtivos = true,
        bool? apenasDestaque = null,
        bool? apenasLancamento = null,
        bool? apenasMaisVendido = null,
        bool? apenasOferta = null,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Produto>> ListarComEstoqueBaixoAsync(CancellationToken cancellationToken = default);
    Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default);
    void Remover(Produto produto);
}

public interface IRepositorioCliente
{
    Task<Cliente?> ObterPorIdAsync(Guid id, bool incluirEnderecos = true, CancellationToken cancellationToken = default);
    Task<Cliente?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExisteEmailAsync(string email, Guid? ignorarClienteId = null, CancellationToken cancellationToken = default);
    Task<bool> ExisteDocumentoAsync(string documentoLimpo, Guid? ignorarClienteId = null, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Cliente> Itens, int Total)> ListarPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        StatusCliente? status = null,
        string? busca = null,
        CancellationToken cancellationToken = default);
    Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken = default);
}

public interface IRepositorioUsuarioAdministrativo
{
    Task<UsuarioAdministrativo?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UsuarioAdministrativo?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UsuarioAdministrativo>> ListarTodosAsync(CancellationToken cancellationToken = default);
    Task<PerfilAcesso?> ObterPerfilPorCodigoAsync(PerfilAdministrativo codigo, CancellationToken cancellationToken = default);
    Task AdicionarAsync(UsuarioAdministrativo usuario, CancellationToken cancellationToken = default);
    Task AdicionarPerfilAsync(PerfilAcesso perfil, CancellationToken cancellationToken = default);
}

public interface IRepositorioCarrinho
{
    Task<Carrinho?> ObterPorClienteIdAsync(Guid clienteId, CancellationToken cancellationToken = default);
    Task<Carrinho?> ObterPorChaveSessaoAsync(string chaveSessao, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Carrinho carrinho, CancellationToken cancellationToken = default);
    void Remover(Carrinho carrinho);
}

public interface IRepositorioPagamento
{
    Task<Pagamento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Pagamento?> ObterPorPedidoIdAsync(Guid pedidoId, CancellationToken cancellationToken = default);
    Task<Pagamento?> ObterPorReferenciaExternaAsync(string referenciaExterna, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Pagamento pagamento, CancellationToken cancellationToken = default);
}

public interface IRepositorioCupom
{
    Task<Cupom?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<Cupom?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Cupom>> ListarTodosAsync(CancellationToken cancellationToken = default);
    Task AdicionarAsync(Cupom cupom, CancellationToken cancellationToken = default);
}

public interface IRepositorioFreteEntrega
{
    Task<IReadOnlyList<RegraFrete>> ListarRegrasAtivasAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegraFrete>> ListarTodasRegrasAsync(CancellationToken cancellationToken = default);
    Task AdicionarRegraAsync(RegraFrete regra, CancellationToken cancellationToken = default);
    Task<RastreamentoEntrega?> ObterRastreamentoPorPedidoIdAsync(Guid pedidoId, CancellationToken cancellationToken = default);
    Task AdicionarRastreamentoAsync(RastreamentoEntrega rastreamento, CancellationToken cancellationToken = default);
}

public interface IRepositorioLoja
{
    Task<ConfiguracaoLoja> ObterOuCriarConfiguracaoAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Banner>> ListarBannersAtivosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Banner>> ListarTodosBannersAsync(CancellationToken cancellationToken = default);
    Task AdicionarBannerAsync(Banner banner, CancellationToken cancellationToken = default);
    Task AdicionarLogAuditoriaAsync(LogAuditoria log, CancellationToken cancellationToken = default);
}
