namespace D28.Dominio.Comum;

public abstract class RaizAgregado : EntidadeBase
{
    private readonly List<IEventoDominio> _eventosDominio = [];

    public IReadOnlyCollection<IEventoDominio> EventosDominio => _eventosDominio.AsReadOnly();

    protected void RegistrarEvento(IEventoDominio evento)
    {
        _eventosDominio.Add(evento);
    }

    public void LimparEventosDominio()
    {
        _eventosDominio.Clear();
    }
}
