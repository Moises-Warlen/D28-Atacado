using System.Text.RegularExpressions;
using D28.Dominio.Comum;

namespace D28.Dominio.ObjetosDeValor;

public sealed partial class Email : ObjetoDeValor
{
    public string Endereco { get; }

    private Email() => Endereco = string.Empty;

    public Email(string endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco))
            throw new ExcecaoValidacaoDominio("O endereço de e-mail é obrigatório.");

        var normalizado = endereco.Trim().ToLowerInvariant();
        if (normalizado.Length > 200 || !RegexEmail().IsMatch(normalizado))
            throw new ExcecaoValidacaoDominio("Informe um endereço de e-mail válido.");

        Endereco = normalizado;
    }

    protected override IEnumerable<object?> ObterComponentesIgualdade()
    {
        yield return Endereco;
    }

    public override string ToString() => Endereco;

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
    private static partial Regex RegexEmail();
}
