using System.Security.Cryptography;
using D28.Aplicacao.Contratos;

namespace D28.Infraestrutura.Seguranca;

public sealed class ServicoHashSenhaPbkdf2 : IServicoHashSenha
{
    private const int TamanhoSalt = 16;
    private const int TamanhoHash = 32;
    private const int Iteracoes = 120_000;
    private static readonly HashAlgorithmName Algoritmo = HashAlgorithmName.SHA512;

    public string GerarHash(string senhaPlana)
    {
        if (string.IsNullOrEmpty(senhaPlana))
            throw new ArgumentException("Senha não pode ser vazia.", nameof(senhaPlana));

        var salt = RandomNumberGenerator.GetBytes(TamanhoSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(senhaPlana, salt, Iteracoes, Algoritmo, TamanhoHash);
        return $"PBKDF2${Iteracoes}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string senhaPlana, string hashArmazenado)
    {
        if (string.IsNullOrEmpty(senhaPlana) || string.IsNullOrWhiteSpace(hashArmazenado))
            return false;

        var partes = hashArmazenado.Split('$');
        if (partes.Length != 4 || partes[0] != "PBKDF2" || !int.TryParse(partes[1], out var iteracoes))
            return false;

        try
        {
            var salt = Convert.FromBase64String(partes[2]);
            var hashEsperado = Convert.FromBase64String(partes[3]);
            var hashCalculado = Rfc2898DeriveBytes.Pbkdf2(senhaPlana, salt, iteracoes, Algoritmo, hashEsperado.Length);
            return CryptographicOperations.FixedTimeEquals(hashCalculado, hashEsperado);
        }
        catch
        {
            return false;
        }
    }
}
