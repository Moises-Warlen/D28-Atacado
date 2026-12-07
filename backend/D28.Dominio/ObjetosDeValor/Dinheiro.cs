using D28.Dominio.Comum;

namespace D28.Dominio.ObjetosDeValor;

public sealed class Dinheiro : ObjetoDeValor
{
    public decimal Valor { get; }
    public string Moeda { get; }

    private Dinheiro()
    {
        Valor = 0m;
        Moeda = "BRL";
    }

    public Dinheiro(decimal valor, string moeda = "BRL")
    {
        if (valor < 0)
            throw new ExcecaoValidacaoDominio("O valor monetário não pode ser negativo.");

        if (string.IsNullOrWhiteSpace(moeda) || moeda.Trim().Length != 3)
            throw new ExcecaoValidacaoDominio("Código de moeda inválido. Utilize padrão ISO de 3 letras (ex.: BRL).");

        Valor = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
        Moeda = moeda.Trim().ToUpperInvariant();
    }

    public static Dinheiro Zero(string moeda = "BRL") => new(0m, moeda);

    public Dinheiro Somar(Dinheiro outro)
    {
        GarantirMesmaMoeda(outro);
        return new Dinheiro(Valor + outro.Valor, Moeda);
    }

    public Dinheiro Subtrair(Dinheiro outro)
    {
        GarantirMesmaMoeda(outro);
        if (outro.Valor > Valor)
            throw new ExcecaoRegraNegocio("O resultado da subtração monetária não pode ser negativo.");

        return new Dinheiro(Valor - outro.Valor, Moeda);
    }

    public Dinheiro Multiplicar(int quantidade)
    {
        if (quantidade < 0)
            throw new ExcecaoValidacaoDominio("A quantidade multiplicadora não pode ser negativa.");

        return new Dinheiro(Valor * quantidade, Moeda);
    }

    private void GarantirMesmaMoeda(Dinheiro outro)
    {
        if (Moeda != outro.Moeda)
            throw new ExcecaoRegraNegocio($"Não é permitido operar valores em moedas diferentes ({Moeda} e {outro.Moeda}).");
    }

    protected override IEnumerable<object?> ObterComponentesIgualdade()
    {
        yield return Valor;
        yield return Moeda;
    }

    public override string ToString() => $"{Moeda} {Valor:N2}";
}
