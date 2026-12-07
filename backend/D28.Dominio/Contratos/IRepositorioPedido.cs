using D28.Dominio.Entidades;

namespace D28.Dominio.Contratos;

public interface IRepositorioPedido
{
    Task AdicionarAsync(Pedido pedido, CancellationToken cancellationToken = default);
    Task<Pedido?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
}
