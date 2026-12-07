namespace D28.Dominio.Comum;

public interface IEventoDominio
{
    Guid EventoId { get; }
    DateTime OcorridoEmUtc { get; }
}
