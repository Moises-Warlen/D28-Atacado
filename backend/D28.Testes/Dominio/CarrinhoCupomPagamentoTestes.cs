using D28.Dominio.Comum;
using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;
using Xunit;

namespace D28.Testes.Dominio;

public sealed class CarrinhoCupomPagamentoTestes
{
    [Fact]
    public void CarrinhoDeveImpedirQuantidadeAcimaDoEstoqueECalcularFaltanteParaMinimo()
    {
        var carrinho = new Carrinho("sessao-teste-01");
        var produtoId = Guid.NewGuid();
        var variacaoId = Guid.NewGuid();

        carrinho.AdicionarOuSomarItem(produtoId, variacaoId, "Camiseta Demo", "Preto", "G", null, 55.00m, 2, estoqueDisponivel: 3);

        Assert.Equal(110.00m, carrinho.SubtotalProdutos);
        Assert.Equal(40.00m, carrinho.CalcularFaltanteParaMinimo(150.00m));

        var erro = Assert.Throws<ExcecaoRegraNegocio>(() =>
            carrinho.AdicionarOuSomarItem(produtoId, variacaoId, "Camiseta Demo", "Preto", "G", null, 55.00m, 2, estoqueDisponivel: 3));
        Assert.Equal("ESTOQUE_INSUFICIENTE", erro.CodigoErro);
    }

    [Fact]
    public void CupomDeveAplicarDescontoEValidarExpiracaoELimiteDeUsos()
    {
        var agora = DateTime.UtcNow;
        var cupom = new Cupom(
            "ATACADO10",
            "10% para pedidos acima de R$ 200",
            TipoDesconto.Percentual,
            10m,
            valorMinimoProdutos: 200.00m,
            validoDeUtc: agora.AddDays(-1),
            validoAteUtc: agora.AddDays(5),
            limiteUsosTotal: 1);

        Assert.Throws<ExcecaoRegraNegocio>(() => cupom.CalcularDesconto(150.00m, agora));

        var desconto = cupom.CalcularDesconto(300.00m, agora);
        Assert.Equal(30.00m, desconto);

        cupom.RegistrarUso();
        var erroEsgotado = Assert.Throws<ExcecaoRegraNegocio>(() => cupom.CalcularDesconto(300.00m, agora));
        Assert.Equal("CUPOM_ESGOTADO", erroEsgotado.CodigoErro);
    }

    [Fact]
    public void PagamentoDeveGarantirIdempotenciaDeWebhookEProtecaoDadosCartao()
    {
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.CartaoCredito, "MercadoPago", 320.00m, parcelas: 3);

        // Nunca deve permitir armazenar número completo do cartão
        Assert.Throws<ExcecaoValidacaoDominio>(() =>
            pagamento.RegistrarCobrancaGerada("ext-123", ultimosQuatroDigitos: "4111111111111111"));

        pagamento.RegistrarCobrancaGerada("ext-123", ultimosQuatroDigitos: "1111", bandeiraCartao: "Visa");

        var processadoPrimeiraVez = pagamento.ProcessarEventoWebhook("evt-001", "payment.updated", StatusPagamento.Aprovado);
        var processadoDuplicado = pagamento.ProcessarEventoWebhook("evt-001", "payment.updated", StatusPagamento.Aprovado);

        Assert.True(processadoPrimeiraVez);
        Assert.False(processadoDuplicado);
        Assert.Equal(StatusPagamento.Aprovado, pagamento.Status);
        Assert.Single(pagamento.Transacoes);
        Assert.Single(pagamento.EventosDominio);
    }

    [Fact]
    public void PedidoDeveControlarTransicoesDeStatusEImpedirCancelamentoAposEnvio()
    {
        var itens = new[] { new ItemPedido(Guid.NewGuid(), "Jaqueta Street Demo", 160.00m, 1) };
        var pedido = new Pedido(Guid.NewGuid(), itens);

        Assert.StartsWith("D28-", pedido.NumeroPedido);
        Assert.Equal(StatusPedido.AguardandoPagamento, pedido.Status);

        pedido.ConfirmarPagamento();
        pedido.AlterarStatus(StatusPedido.EmPreparacao, "Operador");
        pedido.AlterarStatus(StatusPedido.Enviado, "Operador");

        var erro = Assert.Throws<ExcecaoRegraNegocio>(() => pedido.Cancelar("Desistência", "Admin"));
        Assert.Equal("CANCELAMENTO_NAO_PERMITIDO", erro.CodigoErro);
    }
}
