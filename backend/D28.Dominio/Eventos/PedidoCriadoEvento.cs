using D28.Dominio.Comum;

namespace D28.Dominio.Eventos;

public sealed record PedidoCriadoEvento(
    Guid PedidoId,
    Guid ClienteId,
    decimal TotalProdutos) : IEventoDominio
{
    public Guid EventoId { get; } = Guid.NewGuid();
    public DateTime OcorridoEmUtc { get; } = DateTime.UtcNow;
}
