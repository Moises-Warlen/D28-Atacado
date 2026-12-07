namespace D28.Dominio.Comum;

public abstract class EntidadeBase
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CriadoEmUtc { get; protected set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEmUtc { get; protected set; }

    protected void MarcarComoAtualizado()
    {
        AtualizadoEmUtc = DateTime.UtcNow;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not EntidadeBase outra)
            return false;

        if (ReferenceEquals(this, outra))
            return true;

        if (GetType() != outra.GetType())
            return false;

        if (Id == Guid.Empty || outra.Id == Guid.Empty)
            return false;

        return Id == outra.Id;
    }

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
}
