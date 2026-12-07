using D28.Dominio.Comum;
using D28.Dominio.ObjetosDeValor;
using Xunit;

namespace D28.Testes.Dominio;

public sealed class DinheiroTestes
{
    [Fact]
    public void DeveCompararIgualdadePorValorEMoeda()
    {
        var a = new Dinheiro(150.00m, "BRL");
        var b = new Dinheiro(150m, "brl");

        Assert.Equal(a, b);
        Assert.True(a == b);
    }

    [Fact]
    public void DeveImpedirValorNegativo()
    {
        Assert.Throws<ExcecaoValidacaoDominio>(() => new Dinheiro(-1m));
    }

    [Fact]
    public void DeveSomarESubtrairCorretamente()
    {
        var baseValor = new Dinheiro(100.50m);
        var soma = baseValor.Somar(new Dinheiro(49.50m));
        var diferenca = soma.Subtrair(new Dinheiro(20.00m));

        Assert.Equal(150.00m, soma.Valor);
        Assert.Equal(130.00m, diferenca.Valor);
    }
}
