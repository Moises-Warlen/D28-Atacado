using D28.Dominio.Comum;
using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;
using D28.Dominio.ObjetosDeValor;
using Xunit;

namespace D28.Testes.Dominio;

public sealed class ClienteTestes
{
    private const string CpfValido = "52998224725";
    private const string CnpjValido = "11222333000181";

    [Fact]
    public void ClienteNovoDeveIniciarAguardandoAprovacaoSemAcessoAPrecosAtacado()
    {
        var cliente = new Cliente(
            "Maria Oliveira",
            TipoPessoa.PessoaFisica,
            CpfValido,
            "maria@loja.com.br",
            "11988887777",
            "11988887777",
            "hash_seguro",
            TipoDocumentoExigido.CpfOuCnpj,
            consentimentoLgpd: true);

        Assert.Equal(StatusCliente.AguardandoAprovacao, cliente.Status);
        Assert.False(cliente.PodeVisualizarPrecosAtacado());
        Assert.False(cliente.PodeFinalizarPedido());
        Assert.Throws<ExcecaoProibido>(() => cliente.GarantirAprovadoParaCompra());
    }

    [Fact]
    public void AprovarClienteDeveLiberarPrecosECompraNoAtacado()
    {
        var cliente = new Cliente(
            "Loja Urbana LTDA",
            TipoPessoa.PessoaJuridica,
            CnpjValido,
            "compras@lojaurbana.com.br",
            "1133334444",
            "11999998888",
            "hash_seguro",
            TipoDocumentoExigido.ApenasCnpj);

        var adminId = Guid.NewGuid();
        cliente.Aprovar(adminId, "Cadastro validado");

        Assert.Equal(StatusCliente.Aprovado, cliente.Status);
        Assert.True(cliente.PodeVisualizarPrecosAtacado());
        Assert.True(cliente.PodeFinalizarPedido());
        Assert.Equal(adminId, cliente.AprovadoPorUsuarioId);
    }

    [Fact]
    public void ReprovarOuBloquearClienteDeveImpedirFinalizacaoDePedido()
    {
        var cliente = new Cliente(
            "Carlos Souza",
            TipoPessoa.PessoaFisica,
            CpfValido,
            "carlos@teste.com.br",
            "11977776666",
            "11977776666",
            "hash_seguro");

        var adminId = Guid.NewGuid();
        cliente.Aprovar(adminId);
        cliente.Bloquear(adminId, "Inadimplência recorrente");

        Assert.Equal(StatusCliente.Bloqueado, cliente.Status);
        Assert.False(cliente.PodeFinalizarPedido());
        Assert.Throws<ExcecaoProibido>(() => cliente.GarantirAprovadoParaCompra());
    }

    [Fact]
    public void DevePermitirCadastroSemDocumentoQuandoPoliticaForOpcional()
    {
        var cliente = new Cliente(
            "Ana Paula",
            TipoPessoa.PessoaFisica,
            documento: null,
            "ana@revenda.com.br",
            "21988887777",
            "21988887777",
            "hash_seguro",
            TipoDocumentoExigido.Opcional);

        Assert.Null(cliente.Documento);
    }

    [Theory]
    [InlineData("11111111111")]
    [InlineData("12345678900")]
    [InlineData("11222333000199")]
    public void DeveRejeitarCpfOuCnpjInvalido(string documentoInvalido)
    {
        Assert.Throws<ExcecaoValidacaoDominio>(() => new DocumentoFiscal(documentoInvalido));
    }

    [Fact]
    public void CadastroComAprovacaoAutomaticaDeveLiberarCompraImediatamente()
    {
        var cliente = new Cliente(
            "Cliente Primeira Compra",
            TipoPessoa.PessoaFisica,
            CpfValido,
            "primeira.compra@dz8.com.br",
            "11988887777",
            "11988887777",
            "hash_seguro",
            TipoDocumentoExigido.CpfOuCnpj,
            consentimentoLgpd: true,
            aprovarAutomaticamente: true);

        Assert.Equal(StatusCliente.Aprovado, cliente.Status);
        Assert.True(cliente.PodeVisualizarPrecosAtacado());
        Assert.True(cliente.PodeFinalizarPedido());
    }

    [Fact]
    public void DeveExigirConsentimentoLgpdNoCadastro()
    {
        var excecao = Assert.Throws<ExcecaoRegraNegocio>(() => new Cliente(
            "João Silva",
            TipoPessoa.PessoaFisica,
            CpfValido,
            "joao@teste.com",
            "11999990000",
            "11999990000",
            "hash_seguro",
            consentimentoLgpd: false));

        Assert.Equal("LGPD_NAO_ACEITA", excecao.CodigoErro);
    }
}
