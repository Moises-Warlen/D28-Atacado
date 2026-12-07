using D28.Dominio.Comum;

namespace D28.Dominio.Entidades;

public sealed class Produto : RaizAgregado
{
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public decimal PrecoAtacado { get; private set; }
    public int Estoque { get; private set; }
    public bool Ativo { get; private set; }

    private Produto()
    {
        Nome = string.Empty;
        Descricao = string.Empty;
    }

    public Produto(string nome, string descricao, decimal precoAtacado, int estoque)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoValidacaoDominio("Informe o nome do produto.");

        if (precoAtacado <= 0)
            throw new ExcecaoValidacaoDominio("O preço de atacado deve ser maior que zero.");

        if (estoque < 0)
            throw new ExcecaoValidacaoDominio("O estoque não pode ser negativo.");

        Nome = nome.Trim();
        Descricao = descricao?.Trim() ?? string.Empty;
        PrecoAtacado = decimal.Round(precoAtacado, 2, MidpointRounding.AwayFromZero);
        Estoque = estoque;
        Ativo = true;
    }

    public void AtualizarEstoque(int quantidade)
    {
        if (quantidade < 0)
            throw new ExcecaoValidacaoDominio("O estoque não pode ser negativo.");

        Estoque = quantidade;
        MarcarComoAtualizado();
    }

    public void Ativar()
    {
        Ativo = true;
        MarcarComoAtualizado();
    }

    public void Desativar()
    {
        Ativo = false;
        MarcarComoAtualizado();
    }
}
