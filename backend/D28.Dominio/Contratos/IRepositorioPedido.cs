using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;

namespace D28.Dominio.Contratos;

public interface IRepositorioPedido
{
    Task AdicionarAsync(Pedido pedido, CancellationToken cancellationToken = default);
    Task<Pedido?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Pedido?> ObterPorNumeroAsync(string numeroPedido, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Pedido>> ListarPorClienteAsync(Guid clienteId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Pedido> Itens, int Total)> ListarPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        StatusPedido? status = null,
        string? busca = null,
        CancellationToken cancellationToken = default);
}
