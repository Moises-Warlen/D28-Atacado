namespace D28.Dominio.Entidades;

public sealed class Produto
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public decimal PrecoAtacado { get; private set; }
    public int Estoque { get; private set; }
    public bool Ativo { get; private set; }

    private Produto() { Nome = ""; Descricao = ""; }

    public Produto(string nome, string descricao, decimal precoAtacado, int estoque)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Informe o nome do produto.");
        if (precoAtacado <= 0) throw new ArgumentOutOfRangeException(nameof(precoAtacado));
        if (estoque < 0) throw new ArgumentOutOfRangeException(nameof(estoque));
        Nome = nome.Trim();
        Descricao = descricao?.Trim() ?? "";
        PrecoAtacado = precoAtacado;
        Estoque = estoque;
        Ativo = true;
    }

    public void AtualizarEstoque(int quantidade)
    {
        if (quantidade < 0) throw new ArgumentOutOfRangeException(nameof(quantidade));
        Estoque = quantidade;
    }
}
