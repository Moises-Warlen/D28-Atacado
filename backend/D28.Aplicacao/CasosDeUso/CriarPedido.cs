using D28.Aplicacao.Contratos;
using D28.Dominio.Entidades;

namespace D28.Aplicacao.CasosDeUso;

public sealed class CriarPedido(IRepositorioPedido repositorio)
{
    public async Task<Guid> ExecutarAsync(Guid clienteId, IEnumerable<ItemPedido> itens, CancellationToken cancellationToken = default)
    {
        var pedido = new Pedido(clienteId, itens);
        await repositorio.AdicionarAsync(pedido, cancellationToken);
        return pedido.Id;
    }
}
