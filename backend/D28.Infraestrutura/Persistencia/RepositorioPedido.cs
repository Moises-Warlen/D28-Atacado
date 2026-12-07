using D28.Dominio.Contratos;
using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;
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
            .Include(p => p.HistoricoStatus)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public Task<Pedido?> ObterPorNumeroAsync(string numeroPedido, CancellationToken cancellationToken = default)
    {
        var normalizado = numeroPedido.Trim().ToUpperInvariant();
        return contexto.Pedidos
            .Include(p => p.Itens)
            .Include(p => p.HistoricoStatus)
            .FirstOrDefaultAsync(p => p.NumeroPedido == normalizado, cancellationToken);
    }

    public async Task<IReadOnlyList<Pedido>> ListarPorClienteAsync(Guid clienteId, CancellationToken cancellationToken = default)
    {
        return await contexto.Pedidos
            .Include(p => p.Itens)
            .Where(p => p.ClienteId == clienteId)
            .OrderByDescending(p => p.CriadoEmUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Pedido> Itens, int Total)> ListarPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        StatusPedido? status = null,
        string? busca = null,
        CancellationToken cancellationToken = default)
    {
        var consulta = contexto.Pedidos
            .Include(p => p.Itens)
            .AsQueryable();

        if (status.HasValue)
            consulta = consulta.Where(p => p.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToUpperInvariant();
            consulta = consulta.Where(p => p.NumeroPedido.Contains(termo));
        }

        var total = await consulta.CountAsync(cancellationToken);
        var itens = await consulta
            .OrderByDescending(p => p.CriadoEmUtc)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);

        return (itens, total);
    }
}
