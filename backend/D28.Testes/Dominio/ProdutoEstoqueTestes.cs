using D28.Dominio.Comum;
using D28.Dominio.Entidades;
using Xunit;

namespace D28.Testes.Dominio;

public sealed class ProdutoEstoqueTestes
{
    [Fact]
    public void DeveControlarEstoqueIndividualPorVariacaoCorETamanho()
    {
        var produto = new Produto("Camiseta Oversized D28 Demo", "Algodão pesado", 49.90m, 0, "CAM-OV-01", ehDemonstrativo: true);
        var pretoG = produto.AdicionarVariacao("Preto", "G", estoque: 10);
        var brancoM = produto.AdicionarVariacao("Branco", "M", estoque: 4, estoqueMinimoAlerta: 5);

        Assert.Equal(14, produto.ObterEstoqueDisponivelTotal());
        Assert.True(produto.PossuiEstoqueBaixo()); // Branco/M está com 4 <= 5

        produto.BaixarEstoque(6, pretoG.Id);
        Assert.Equal(4, pretoG.Estoque);
        Assert.Equal(8, produto.ObterEstoqueDisponivelTotal());

        var erro = Assert.Throws<ExcecaoRegraNegocio>(() => produto.BaixarEstoque(5, pretoG.Id));
        Assert.Equal("ESTOQUE_INSUFICIENTE", erro.CodigoErro);

        produto.EstornarEstoque(2, pretoG.Id);
        Assert.Equal(6, pretoG.Estoque);
        Assert.Equal(4, brancoM.Estoque);
    }

    [Fact]
    public void DeveImpedirVariacaoDuplicadaMesmaCorETamanho()
    {
        var produto = new Produto("Moletom Street Demo", "Flanelado", 99.90m, 0, "MOL-01", ehDemonstrativo: true);
        produto.AdicionarVariacao("Preto", "GG", 12);

        Assert.Throws<ExcecaoConflito>(() => produto.AdicionarVariacao("preto", "gg", 5));
    }
}
