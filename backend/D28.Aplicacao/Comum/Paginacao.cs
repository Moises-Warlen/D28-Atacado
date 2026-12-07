namespace D28.Aplicacao.Comum;

public sealed record FiltroPaginacao(int Pagina = 1, int TamanhoPagina = 20)
{
    public const int TamanhoMaximo = 100;

    public int PaginaNormalizada => Pagina < 1 ? 1 : Pagina;
    public int TamanhoNormalizado => TamanhoPagina < 1 ? 20 : Math.Min(TamanhoPagina, TamanhoMaximo);
    public int Pular => (PaginaNormalizada - 1) * TamanhoNormalizado;
}

public sealed record PaginaResultado<T>(
    IReadOnlyList<T> Itens,
    int PaginaAtual,
    int TamanhoPagina,
    int TotalItens)
{
    public int TotalPaginas => TamanhoPagina <= 0 ? 0 : (int)Math.Ceiling((double)TotalItens / TamanhoPagina);
    public bool PossuiProxima => PaginaAtual < TotalPaginas;
    public bool PossuiAnterior => PaginaAtual > 1;
}
