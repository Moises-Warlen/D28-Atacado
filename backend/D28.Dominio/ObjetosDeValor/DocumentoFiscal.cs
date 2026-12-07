using D28.Dominio.Comum;
using D28.Dominio.Enumeradores;

namespace D28.Dominio.ObjetosDeValor;

public sealed class DocumentoFiscal : ObjetoDeValor
{
    public string NumeroLimpo { get; }
    public TipoPessoa TipoPessoa { get; }

    private DocumentoFiscal() => NumeroLimpo = string.Empty;

    public DocumentoFiscal(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ExcecaoValidacaoDominio("O documento (CPF ou CNPJ) é obrigatório.");

        var digitos = new string(numero.Where(char.IsDigit).ToArray());

        if (digitos.Length == 11)
        {
            if (!ValidarCpf(digitos))
                throw new ExcecaoValidacaoDominio("CPF informado é inválido.");

            NumeroLimpo = digitos;
            TipoPessoa = TipoPessoa.PessoaFisica;
            return;
        }

        if (digitos.Length == 14)
        {
            if (!ValidarCnpj(digitos))
                throw new ExcecaoValidacaoDominio("CNPJ informado é inválido.");

            NumeroLimpo = digitos;
            TipoPessoa = TipoPessoa.PessoaJuridica;
            return;
        }

        throw new ExcecaoValidacaoDominio("Documento inválido. Informe um CPF (11 dígitos) ou CNPJ (14 dígitos).");
    }

    public string Formatado => TipoPessoa == TipoPessoa.PessoaFisica
        ? $"{NumeroLimpo[..3]}.{NumeroLimpo[3..6]}.{NumeroLimpo[6..9]}-{NumeroLimpo[9..]}"
        : $"{NumeroLimpo[..2]}.{NumeroLimpo[2..5]}.{NumeroLimpo[5..8]}/{NumeroLimpo[8..12]}-{NumeroLimpo[12..]}";

    public static bool ValidarCpf(string cpf)
    {
        if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
            return false;

        int[] mult1 = [10, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] mult2 = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];

        var soma = 0;
        for (var i = 0; i < 9; i++)
            soma += (cpf[i] - '0') * mult1[i];

        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        soma = 0;
        for (var i = 0; i < 10; i++)
            soma += (cpf[i] - '0') * mult2[i];

        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        return (cpf[9] - '0') == digito1 && (cpf[10] - '0') == digito2;
    }

    public static bool ValidarCnpj(string cnpj)
    {
        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1)
            return false;

        int[] mult1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] mult2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var soma = 0;
        for (var i = 0; i < 12; i++)
            soma += (cnpj[i] - '0') * mult1[i];

        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        soma = 0;
        for (var i = 0; i < 13; i++)
            soma += (cnpj[i] - '0') * mult2[i];

        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        return (cnpj[12] - '0') == digito1 && (cnpj[13] - '0') == digito2;
    }

    protected override IEnumerable<object?> ObterComponentesIgualdade()
    {
        yield return NumeroLimpo;
    }

    public override string ToString() => NumeroLimpo;
}
