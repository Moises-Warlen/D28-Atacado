using D28.Dominio.Comum;
using D28.Dominio.Enumeradores;

namespace D28.Dominio.Eventos;

public sealed record ClienteCadastradoEvento(Guid ClienteId, string Email) : IEventoDominio
{
    public Guid EventoId { get; } = Guid.NewGuid();
    public DateTime OcorridoEmUtc { get; } = DateTime.UtcNow;
}

public sealed record ClienteStatusAlteradoEvento(
    Guid ClienteId,
    StatusCliente StatusAnterior,
    StatusCliente StatusNovo,
    Guid? UsuarioAdminId) : IEventoDominio
{
    public Guid EventoId { get; } = Guid.NewGuid();
    public DateTime OcorridoEmUtc { get; } = DateTime.UtcNow;
}

public sealed record PedidoStatusAlteradoEvento(
    Guid PedidoId,
    string NumeroPedido,
    StatusPedido StatusAnterior,
    StatusPedido StatusNovo) : IEventoDominio
{
    public Guid EventoId { get; } = Guid.NewGuid();
    public DateTime OcorridoEmUtc { get; } = DateTime.UtcNow;
}

public sealed record PagamentoConfirmadoEvento(
    Guid PagamentoId,
    Guid PedidoId,
    decimal Valor) : IEventoDominio
{
    public Guid EventoId { get; } = Guid.NewGuid();
    public DateTime OcorridoEmUtc { get; } = DateTime.UtcNow;
}
