using D28.Dominio.Contratos;
using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace D28.Infraestrutura.Persistencia;

public sealed class RepositorioPedido(D28DbContext contexto) : IRepositorioPedido
{
    public async Task AdicionarAsync(Pedido pedido, CancellationToken cancellationToken = default)
    {
        await contexto.Pedidos.AddAsync(pedido, cancellationToken);
    }

    public Task<Pedido?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return contexto.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
