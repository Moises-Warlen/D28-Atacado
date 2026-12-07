namespace D28.Dominio.Comum;

public abstract class ObjetoDeValor : IEquatable<ObjetoDeValor>
{
    protected abstract IEnumerable<object?> ObterComponentesIgualdade();

    public bool Equals(ObjetoDeValor? other)
    {
        if (other is null || other.GetType() != GetType())
            return false;

        return ObterComponentesIgualdade().SequenceEqual(other.ObterComponentesIgualdade());
    }

    public override bool Equals(object? obj) => obj is ObjetoDeValor valor && Equals(valor);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var componente in ObterComponentesIgualdade())
            hash.Add(componente);
        return hash.ToHashCode();
    }

    public static bool operator ==(ObjetoDeValor? esquerda, ObjetoDeValor? direita) =>
        Equals(esquerda, direita);

    public static bool operator !=(ObjetoDeValor? esquerda, ObjetoDeValor? direita) =>
        !Equals(esquerda, direita);
}
