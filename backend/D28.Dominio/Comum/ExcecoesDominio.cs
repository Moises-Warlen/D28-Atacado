namespace D28.Dominio.Comum;

public class ExcecaoDominio : Exception
{
    public string CodigoErro { get; }

    public ExcecaoDominio(string mensagem, string codigoErro = "ERRO_DOMINIO")
        : base(mensagem)
    {
        CodigoErro = codigoErro;
    }
}

public sealed class ExcecaoRegraNegocio : ExcecaoDominio
{
    public ExcecaoRegraNegocio(string mensagem, string codigoErro = "REGRA_NEGOCIO_VIOLADA")
        : base(mensagem, codigoErro)
    {
    }
}

public sealed class ExcecaoValidacaoDominio : ExcecaoDominio
{
    public IDictionary<string, string[]> Erros { get; }

    public ExcecaoValidacaoDominio(string mensagem, IDictionary<string, string[]>? erros = null)
        : base(mensagem, "DADOS_INVALIDOS")
    {
        Erros = erros ?? new Dictionary<string, string[]>();
    }
}

public sealed class ExcecaoNaoEncontrado : ExcecaoDominio
{
    public ExcecaoNaoEncontrado(string mensagem, string codigoErro = "RECURSO_NAO_ENCONTRADO")
        : base(mensagem, codigoErro)
    {
    }
}

public sealed class ExcecaoConflito : ExcecaoDominio
{
    public ExcecaoConflito(string mensagem, string codigoErro = "CONFLITO_RECURSO")
        : base(mensagem, codigoErro)
    {
    }
}

public sealed class ExcecaoNaoAutorizado : ExcecaoDominio
{
    public ExcecaoNaoAutorizado(string mensagem = "Autenticação obrigatória.", string codigoErro = "NAO_AUTORIZADO")
        : base(mensagem, codigoErro)
    {
    }
}

public sealed class ExcecaoProibido : ExcecaoDominio
{
    public ExcecaoProibido(string mensagem = "Você não tem permissão para executar esta operação.", string codigoErro = "ACESSO_NEGADO")
        : base(mensagem, codigoErro)
    {
    }
}
