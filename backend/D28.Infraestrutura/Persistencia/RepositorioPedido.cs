using D28.Aplicacao.Contratos;
using D28.Dominio.Entidades;

namespace D28.Infraestrutura.Persistencia;

public sealed class RepositorioPedido(D28DbContext contexto) : IRepositorioPedido
{
    public async Task AdicionarAsync(Pedido pedido, CancellationToken cancellationToken = default)
    {
        await contexto.Pedidos.AddAsync(pedido, cancellationToken);
        await contexto.SaveChangesAsync(cancellationToken);
    }
}
