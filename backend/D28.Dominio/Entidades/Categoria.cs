using D28.Dominio.Comum;
using D28.Dominio.ObjetosDeValor;

namespace D28.Dominio.Entidades;

public sealed class Categoria : RaizAgregado
{
    private readonly List<Categoria> _subcategorias = [];

    public string Nome { get; private set; }
    public string Slug { get; private set; }
    public string Descricao { get; private set; }
    public Guid? CategoriaPaiId { get; private set; }
    public int OrdemExibicao { get; private set; }
    public bool Ativa { get; private set; }

    public IReadOnlyCollection<Categoria> Subcategorias => _subcategorias.AsReadOnly();

    private Categoria()
    {
        Nome = string.Empty;
        Slug = string.Empty;
        Descricao = string.Empty;
    }

    public Categoria(
        string nome,
        string? descricao = null,
        Guid? categoriaPaiId = null,
        int ordemExibicao = 0,
        string? slugCustomizado = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoValidacaoDominio("Informe o nome da categoria.");

        Nome = nome.Trim();
        Slug = new Slug(string.IsNullOrWhiteSpace(slugCustomizado) ? nome : slugCustomizado).Valor;
        Descricao = descricao?.Trim() ?? string.Empty;
        CategoriaPaiId = categoriaPaiId;
        OrdemExibicao = ordemExibicao;
        Ativa = true;
    }

    public void Atualizar(string nome, string? descricao, Guid? categoriaPaiId, int ordemExibicao, string? slugCustomizado = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoValidacaoDominio("Informe o nome da categoria.");

        if (categoriaPaiId == Id)
            throw new ExcecaoRegraNegocio("Uma categoria não pode ser subcategoria de si mesma.");

        Nome = nome.Trim();
        Slug = new Slug(string.IsNullOrWhiteSpace(slugCustomizado) ? nome : slugCustomizado).Valor;
        Descricao = descricao?.Trim() ?? string.Empty;
        CategoriaPaiId = categoriaPaiId;
        OrdemExibicao = ordemExibicao;
        MarcarComoAtualizado();
    }

    public void Ativar()
    {
        Ativa = true;
        MarcarComoAtualizado();
    }

    public void Desativar()
    {
        Ativa = false;
        MarcarComoAtualizado();
    }
}
