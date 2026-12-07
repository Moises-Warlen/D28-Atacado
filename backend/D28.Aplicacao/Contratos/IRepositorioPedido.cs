using D28.Dominio.Entidades;

namespace D28.Aplicacao.Contratos;

public interface IRepositorioPedido
{
    Task AdicionarAsync(Pedido pedido, CancellationToken cancellationToken = default);
}
