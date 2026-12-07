using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using D28.Dominio.Comum;

namespace D28.Dominio.ObjetosDeValor;

public sealed class Cep : ObjetoDeValor
{
    public string Valor { get; }

    private Cep() => Valor = string.Empty;

    public Cep(string cep)
    {
        var digitos = new string((cep ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digitos.Length != 8)
            throw new ExcecaoValidacaoDominio("CEP inválido. Informe 8 dígitos numéricos.");

        Valor = digitos;
    }

    public string Formatado => $"{Valor[..5]}-{Valor[5..]}";

    protected override IEnumerable<object?> ObterComponentesIgualdade()
    {
        yield return Valor;
    }

    public override string ToString() => Valor;
}

public sealed class Telefone : ObjetoDeValor
{
    public string Valor { get; }

    private Telefone() => Valor = string.Empty;

    public Telefone(string telefone)
    {
        var digitos = new string((telefone ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digitos.Length is < 10 or > 13)
            throw new ExcecaoValidacaoDominio("Telefone inválido. Informe DDD e número (10 a 13 dígitos).");

        Valor = digitos;
    }

    protected override IEnumerable<object?> ObterComponentesIgualdade()
    {
        yield return Valor;
    }

    public override string ToString() => Valor;
}

public sealed partial class Slug : ObjetoDeValor
{
    public string Valor { get; }

    private Slug() => Valor = string.Empty;

    public Slug(string texto)
    {
        var gerado = Gerar(texto);
        if (string.IsNullOrWhiteSpace(gerado))
            throw new ExcecaoValidacaoDominio("Não foi possível gerar uma URL amigável (slug) válida.");

        Valor = gerado;
    }

    public static string Gerar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return string.Empty;

        var decomposto = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var semAcentos = new StringBuilder();
        foreach (var caractere in decomposto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
                semAcentos.Append(caractere);
        }

        var limpo = RegexCaracteresInvalidos().Replace(semAcentos.ToString().Normalize(NormalizationForm.FormC), "-");
        limpo = RegexHifensDuplicados().Replace(limpo, "-").Trim('-');
        return limpo.Length > 180 ? limpo[..180].TrimEnd('-') : limpo;
    }

    protected override IEnumerable<object?> ObterComponentesIgualdade()
    {
        yield return Valor;
    }

    public override string ToString() => Valor;

    [GeneratedRegex(@"[^a-z0-9]+", RegexOptions.Compiled)]
    private static partial Regex RegexCaracteresInvalidos();

    [GeneratedRegex(@"-{2,}", RegexOptions.Compiled)]
    private static partial Regex RegexHifensDuplicados();
}
