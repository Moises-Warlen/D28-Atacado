using D28.Dominio.Comum;
using D28.Dominio.Entidades;
using Xunit;

namespace D28.Testes.Dominio;

public sealed class PedidoTestes
{
    [Fact]
    public void DeveImpedirPedidoAbaixoDoValorMinimoDe150Reais()
    {
        var itens = new[]
        {
            new ItemPedido(Guid.NewGuid(), "Camiseta Oversized Demo", 55.00m, 2) // R$ 110,00
        };

        var excecao = Assert.Throws<ExcecaoRegraNegocio>(() =>
            new Pedido(Guid.NewGuid(), itens));

        Assert.Equal("PEDIDO_ABAIXO_DO_MINIMO", excecao.CodigoErro);
        Assert.Contains("40,00", excecao.Message);
    }

    [Fact]
    public void FreteNaoDeveContarParaAtingirValorMinimo()
    {
        var itens = new[]
        {
            new ItemPedido(Guid.NewGuid(), "Camiseta Oversized Demo", 120.00m, 1) // R$ 120,00
        };

        var excecao = Assert.Throws<ExcecaoRegraNegocio>(() =>
            new Pedido(Guid.NewGuid(), itens, valorMinimoAtacado: 150.00m, valorFrete: 50.00m));

        Assert.Equal("PEDIDO_ABAIXO_DO_MINIMO", excecao.CodigoErro);
        Assert.Contains("30,00", excecao.Message);
    }

    [Fact]
    public void DevePermitirPedidoQuandoTotalProdutosAtingeExatamente150Reais()
    {
        var itens = new[]
        {
            new ItemPedido(Guid.NewGuid(), "Moletom Essential Demo", 75.00m, 2) // R$ 150,00
        };

        var pedido = new Pedido(Guid.NewGuid(), itens, valorMinimoAtacado: 150.00m, valorFrete: 25.00m);

        Assert.Equal(150.00m, pedido.TotalProdutos);
        Assert.Equal(175.00m, pedido.TotalPedido);
        Assert.Single(pedido.EventosDominio);
    }

    [Fact]
    public void DeveRespeitarValorMinimoConfiguravelPeloAdministrador()
    {
        var itens = new[]
        {
            new ItemPedido(Guid.NewGuid(), "Jaqueta Street Demo", 180.00m, 1)
        };

        var excecao = Assert.Throws<ExcecaoRegraNegocio>(() =>
            new Pedido(Guid.NewGuid(), itens, valorMinimoAtacado: 250.00m));

        Assert.Equal("PEDIDO_ABAIXO_DO_MINIMO", excecao.CodigoErro);
    }

    [Theory]
    [InlineData(110.00, 150.00, 40.00)]
    [InlineData(150.00, 150.00, 0.00)]
    [InlineData(230.50, 150.00, 0.00)]
    public void DeveCalcularValorFaltanteCorretamente(decimal totalProdutos, decimal minimo, decimal esperado)
    {
        var faltante = Pedido.CalcularValorFaltanteParaMinimo(totalProdutos, minimo);
        Assert.Equal(esperado, faltante);
    }
}
