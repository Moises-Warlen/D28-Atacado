using D28.Aplicacao.Configuracoes;
using D28.Dominio.Contratos;
using D28.Dominio.Entidades;
using Microsoft.Extensions.Options;

namespace D28.Aplicacao.CasosDeUso;

public sealed class CriarPedido(
    IRepositorioPedido repositorio,
    IUnidadeDeTrabalho unidadeDeTrabalho,
    IOptions<OpcoesComerciais> opcoesComerciais)
{
    public async Task<Guid> ExecutarAsync(
        Guid clienteId,
        IEnumerable<ItemPedido> itens,
        decimal valorFrete = 0m,
        decimal valorDesconto = 0m,
        CancellationToken cancellationToken = default)
    {
        var pedido = new Pedido(
            clienteId: clienteId,
            itens: itens,
            valorMinimoAtacado: opcoesComerciais.Value.PedidoMinimo,
            valorFrete: valorFrete,
            valorDesconto: valorDesconto);

        await repositorio.AdicionarAsync(pedido, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return pedido.Id;
    }
}
