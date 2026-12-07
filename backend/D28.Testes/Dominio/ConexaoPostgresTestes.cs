using D28.Infraestrutura.Dependencias;
using Xunit;

namespace D28.Testes.Dominio;

public sealed class ConexaoPostgresTestes
{
    [Fact]
    public void DeveConverterUriPostgresDoRenderParaFormatoNpgsql()
    {
        var uriRender = "postgres://d28_app:Senha%40Forte@dpg-abc123-a/d28_atacado";
        var convertida = InjecaoDependenciaInfraestrutura.NormalizarStringConexaoPostgres(uriRender);

        Assert.Contains("Host=dpg-abc123-a", convertida);
        Assert.Contains("Port=5432", convertida);
        Assert.Contains("Database=d28_atacado", convertida);
        Assert.Contains("Username=d28_app", convertida);
        Assert.Contains("Password=Senha@Forte", convertida);
    }

    [Fact]
    public void DeveManterStringConexaoNpgsqlPadraoInalterada()
    {
        var padrao = "Host=localhost;Port=5432;Database=d28_atacado;Username=postgres;Password=teste";
        var resultado = InjecaoDependenciaInfraestrutura.NormalizarStringConexaoPostgres(padrao);

        Assert.Equal(padrao, resultado);
    }
}
