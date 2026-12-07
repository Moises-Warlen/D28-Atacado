using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.DTOs.Administracao;
using D28.Aplicacao.DTOs.Catalogo;
using D28.Aplicacao.DTOs.Clientes;
using D28.Aplicacao.DTOs.Compras;
using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;
using D28.Infraestrutura.Persistencia;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace D28.Testes.Integracao;

public sealed class ComprasPagamentosAdminTestes : IClassFixture<FabricaApiComprasTeste>
{
    private static readonly JsonSerializerOptions OpcoesJson = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http;

    public ComprasPagamentosAdminTestes(FabricaApiComprasTeste fabrica)
    {
        _http = fabrica.CreateClient();
    }

    [Fact]
    public async Task FluxoCompleto_CarrinhoPedidoMinimoCupomCheckoutWebhookIdempotenteIsolamentoEAdmin()
    {
        // 1. Login Admin e Operador
        var admin = await AutenticarAdminAsync("admin@d28.local", "Admin@2026");
        var operador = await AutenticarAdminAsync("operador@d28.local", "Operador@2026");

        // 2. Operador NÃO pode alterar configurações da loja (RBAC -> 403)
        using var reqConfigOp = CriarRequisicao(HttpMethod.Put, "/api/admin/configuracoes", operador.Token,
            new ConfiguracaoLojaDto("D28", null, null, null, null, null, 200m, true, true, true, TipoDocumentoExigido.ApenasCpf, TipoDocumentoExigido.ApenasCnpj, "MercadoPago"));
        var respConfigOp = await _http.SendAsync(reqConfigOp);
        Assert.Equal(HttpStatusCode.Forbidden, respConfigOp.StatusCode);

        // 3. Admin cadastra produto, variação, cupom e regra de frete
        using var reqProd = CriarRequisicao(HttpMethod.Post, "/api/admin/produtos", admin.Token,
            new SalvarProdutoEntradaDto("Jaqueta Corta-Vento Teste", "Impermeável", "TEST-JAQ-01", null, 60.00m, null, 0, Destaque: true, EhDemonstrativo: true));
        var respProd = await _http.SendAsync(reqProd);
        Assert.Equal(HttpStatusCode.Created, respProd.StatusCode);
        var prodCriado = await respProd.Content.ReadFromJsonAsync<JsonElement>();
        var produtoId = prodCriado.GetProperty("id").GetGuid();

        using var reqVar = CriarRequisicao(HttpMethod.Post, $"/api/admin/produtos/{produtoId}/variacoes", admin.Token,
            new AdicionarVariacaoEntradaDto("Preto", "G", Estoque: 5));
        var respVar = await _http.SendAsync(reqVar);
        Assert.Equal(HttpStatusCode.OK, respVar.StatusCode);
        var variacao = await respVar.Content.ReadFromJsonAsync<VariacaoProdutoDto>(OpcoesJson);
        Assert.NotNull(variacao);

        using var reqCupom = CriarRequisicao(HttpMethod.Post, "/api/admin/cupons", admin.Token,
            new CriarCupomEntradaDto("D28VIP10", "10% atacado", TipoDesconto.Percentual, 10m, 150.00m,
                DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(10), LimiteUsosTotal: 5));
        Assert.Equal(HttpStatusCode.Created, (await _http.SendAsync(reqCupom)).StatusCode);

        using var reqFrete = CriarRequisicao(HttpMethod.Post, "/api/admin/fretes", admin.Token,
            new CriarRegraFreteEntradaDto("Transportadora SP", "Expresso", TipoCalculoFrete.ValorFixoPorRegiao, 50.00m, 3, UfDestino: "SP"));
        var respFrete = await _http.SendAsync(reqFrete);
        Assert.Equal(HttpStatusCode.Created, respFrete.StatusCode);
        var regraFreteId = (await respFrete.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        // 4. Cadastrar dois clientes e aprovar ambos
        var clienteA = await CadastrarEAprovarClienteAsync("cliente.a@d28.com.br", "52998224725", admin.Token);
        var clienteB = await CadastrarEAprovarClienteAsync("cliente.b@d28.com.br", "11222333000181", admin.Token, TipoPessoa.PessoaJuridica);

        var sessaoA = $"sessao-{Guid.NewGuid():N}";

        // 5. Adicionar 2 unidades (R$ 120,00) -> abaixo do mínimo de R$ 150,00
        using var reqAdd1 = CriarRequisicao(HttpMethod.Post, "/api/carrinho/itens", clienteA.Token,
            new AdicionarItemCarrinhoEntradaDto(produtoId, variacao.Id, 2), sessaoA);
        var respAdd1 = await _http.SendAsync(reqAdd1);
        Assert.Equal(HttpStatusCode.OK, respAdd1.StatusCode);
        var carrinho120 = await respAdd1.Content.ReadFromJsonAsync<CarrinhoDto>(OpcoesJson);
        Assert.NotNull(carrinho120);
        Assert.Equal(120.00m, carrinho120.SubtotalProdutos);
        Assert.Equal(30.00m, carrinho120.ValorFaltanteParaMinimo);
        Assert.False(carrinho120.AtingiuPedidoMinimo);

        // 6. Tentar finalizar checkout com R$ 120,00 + R$ 50,00 de frete (total seria R$ 170) -> DEVE SER BLOQUEADO (422)
        var enderecoAId = clienteA.Cliente.Enderecos.First().Id;
        using var reqCheckoutBloqueado = CriarRequisicao(HttpMethod.Post, "/api/pedidos/checkout", clienteA.Token,
            new CheckoutEntradaDto(enderecoAId, regraFreteId, MetodoPagamento.Pix), sessaoA);
        var respCheckoutBloqueado = await _http.SendAsync(reqCheckoutBloqueado);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, respCheckoutBloqueado.StatusCode);

        // 7. Tentar ultrapassar estoque (pedir +4 totalizando 6 > estoque 5) -> DEVE SER BLOQUEADO (422)
        using var reqEstExcedido = CriarRequisicao(HttpMethod.Post, "/api/carrinho/itens", clienteA.Token,
            new AdicionarItemCarrinhoEntradaDto(produtoId, variacao.Id, 4), sessaoA);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await _http.SendAsync(reqEstExcedido)).StatusCode);

        // 8. Adicionar +1 unidade (total 3 x R$ 60 = R$ 180,00) -> atinge mínimo + aplica cupom D28VIP10 (R$ 18,00)
        using var reqAdd2 = CriarRequisicao(HttpMethod.Post, "/api/carrinho/itens", clienteA.Token,
            new AdicionarItemCarrinhoEntradaDto(produtoId, variacao.Id, 1), sessaoA);
        var carrinho180 = await (await _http.SendAsync(reqAdd2)).Content.ReadFromJsonAsync<CarrinhoDto>(OpcoesJson);
        Assert.NotNull(carrinho180);
        Assert.True(carrinho180.AtingiuPedidoMinimo);

        using var reqAplicarCupom = CriarRequisicao(HttpMethod.Post, "/api/carrinho/cupom", clienteA.Token,
            new AplicarCupomEntradaDto("D28VIP10"), sessaoA);
        var carrinhoComCupom = await (await _http.SendAsync(reqAplicarCupom)).Content.ReadFromJsonAsync<CarrinhoDto>(OpcoesJson);
        Assert.NotNull(carrinhoComCupom);
        Assert.Equal(18.00m, carrinhoComCupom.ValorDesconto);

        // 9. Finalizar checkout com sucesso -> Pedido (180 - 18 + 50 frete = R$ 212,00), status AguardandoPagamento
        using var reqCheckoutOk = CriarRequisicao(HttpMethod.Post, "/api/pedidos/checkout", clienteA.Token,
            new CheckoutEntradaDto(enderecoAId, regraFreteId, MetodoPagamento.Pix), sessaoA);
        var respCheckoutOk = await _http.SendAsync(reqCheckoutOk);
        Assert.Equal(HttpStatusCode.Created, respCheckoutOk.StatusCode);
        var pedido = await respCheckoutOk.Content.ReadFromJsonAsync<PedidoResumoDto>(OpcoesJson);
        Assert.NotNull(pedido);
        Assert.Equal(StatusPedido.AguardandoPagamento, pedido.Status);
        Assert.Equal(180.00m, pedido.ValorSubtotalProdutos);
        Assert.Equal(18.00m, pedido.ValorDesconto);
        Assert.Equal(50.00m, pedido.ValorFrete);
        Assert.Equal(212.00m, pedido.ValorTotal);
        Assert.NotNull(pedido.Pagamento);
        Assert.Equal(StatusPagamento.Pendente, pedido.Pagamento!.Status);

        // 10. Proteção contra acesso a pedido de outro cliente (Cliente B -> 403 Forbidden!)
        using var reqPedidoTerceiro = CriarRequisicao(HttpMethod.Get, $"/api/pedidos/{pedido.Id}", clienteB.Token);
        var respTerceiro = await _http.SendAsync(reqPedidoTerceiro);
        Assert.Equal(HttpStatusCode.Forbidden, respTerceiro.StatusCode);

        // 11. Webhook sem assinatura válida -> 401 Unauthorized
        var webhookPayload = JsonSerializer.Serialize(new WebhookPagamentoEntradaDto(
            "evt-pagamento-999", pedido.Pagamento.ReferenciaExterna!, "payment.updated", StatusPagamento.Aprovado), OpcoesJson);

        using var reqWebhookInvalido = new HttpRequestMessage(HttpMethod.Post, "/api/pagamentos/webhook/TesteGateway")
        {
            Content = new StringContent(webhookPayload, Encoding.UTF8, "application/json")
        };
        reqWebhookInvalido.Headers.Add("X-Assinatura-Webhook", "assinatura-falsa");
        Assert.Equal(HttpStatusCode.Unauthorized, (await _http.SendAsync(reqWebhookInvalido)).StatusCode);

        // 12. Webhook assinado corretamente -> aprova pagamento e pedido; 2º envio é idempotente!
        var assinaturaValida = AssinarHmac(webhookPayload, FabricaApiComprasTeste.SegredoWebhookTeste);

        using var reqWh1 = new HttpRequestMessage(HttpMethod.Post, "/api/pagamentos/webhook/TesteGateway")
        {
            Content = new StringContent(webhookPayload, Encoding.UTF8, "application/json")
        };
        reqWh1.Headers.Add("X-Assinatura-Webhook", assinaturaValida);
        var respWh1 = await _http.SendAsync(reqWh1);
        Assert.Equal(HttpStatusCode.OK, respWh1.StatusCode);
        var jsonWh1 = await respWh1.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(jsonWh1.GetProperty("processado").GetBoolean());

        using var reqWh2 = new HttpRequestMessage(HttpMethod.Post, "/api/pagamentos/webhook/TesteGateway")
        {
            Content = new StringContent(webhookPayload, Encoding.UTF8, "application/json")
        };
        reqWh2.Headers.Add("X-Assinatura-Webhook", assinaturaValida);
        var respWh2 = await _http.SendAsync(reqWh2);
        var jsonWh2 = await respWh2.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(jsonWh2.GetProperty("processado").GetBoolean());

        // 13. Verificar que o pedido do Cliente A agora está PagamentoAprovado e registrar rastreamento pelo Operador
        using var reqRastr = CriarRequisicao(HttpMethod.Post, $"/api/admin/pedidos/{pedido.Id}/rastreamento", operador.Token,
            new RegistrarRastreamentoEntradaDto("Correios", "BR123456789D28", "https://rastreamento.correios.com.br", DateTime.UtcNow.AddDays(3)));
        Assert.Equal(HttpStatusCode.OK, (await _http.SendAsync(reqRastr)).StatusCode);

        using var reqPedidoAtualizado = CriarRequisicao(HttpMethod.Get, $"/api/pedidos/{pedido.Id}", clienteA.Token);
        var pedidoAtualizado = await (await _http.SendAsync(reqPedidoAtualizado)).Content.ReadFromJsonAsync<PedidoResumoDto>(OpcoesJson);
        Assert.NotNull(pedidoAtualizado);
        Assert.Equal(StatusPedido.Enviado, pedidoAtualizado.Status);
        Assert.Equal("BR123456789D28", pedidoAtualizado.Rastreamento?.CodigoRastreamento);

        // 14. Dashboard administrativo reflete vendas e contadores reais
        using var reqDash = CriarRequisicao(HttpMethod.Get, "/api/admin/dashboard", admin.Token);
        var dash = await (await _http.SendAsync(reqDash)).Content.ReadFromJsonAsync<DashboardAdminDto>(OpcoesJson);
        Assert.NotNull(dash);
        Assert.Equal(212.00m, dash.TotalVendasAprovadas);
        Assert.Equal(1, dash.PedidosRealizados);
        Assert.Equal(2, dash.ClientesCadastrados);
    }

    private async Task<RespostaAutenticacaoAdminDto> AutenticarAdminAsync(string email, string senha)
    {
        var resp = await _http.PostAsJsonAsync("/api/autenticacao/entrar-admin", new LoginEntradaDto(email, senha));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        return (await resp.Content.ReadFromJsonAsync<RespostaAutenticacaoAdminDto>(OpcoesJson))!;
    }

    private async Task<RespostaAutenticacaoClienteDto> CadastrarEAprovarClienteAsync(
        string email, string doc, string tokenAdmin, TipoPessoa tipo = TipoPessoa.PessoaFisica)
    {
        var respCad = await _http.PostAsJsonAsync("/api/autenticacao/cadastro-cliente", new CadastroClienteEntradaDto(
            "Cliente Atacado", tipo, doc, email, "11999998888", "11999998888", "SenhaForte@2026", true,
            new EnderecoEntradaDto("Loja", "Cliente", "01001000", "Rua Teste", "10", null, "Centro", "São Paulo", "SP", true)));
        Assert.Equal(HttpStatusCode.Created, respCad.StatusCode);
        var auth = (await respCad.Content.ReadFromJsonAsync<RespostaAutenticacaoClienteDto>(OpcoesJson))!;

        using var reqApr = CriarRequisicao(HttpMethod.Post, $"/api/admin/clientes/{auth.Cliente.Id}/aprovar", tokenAdmin,
            new DecisaoAprovacaoClienteEntradaDto("Aprovado teste"));
        Assert.Equal(HttpStatusCode.OK, (await _http.SendAsync(reqApr)).StatusCode);
        return auth;
    }

    private static HttpRequestMessage CriarRequisicao(HttpMethod metodo, string url, string token, object? corpo = null, string? sessaoCarrinho = null)
    {
        var req = new HttpRequestMessage(metodo, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (!string.IsNullOrWhiteSpace(sessaoCarrinho))
            req.Headers.Add("X-Sessao-Carrinho", sessaoCarrinho);
        if (corpo is not null)
            req.Content = JsonContent.Create(corpo, options: OpcoesJson);
        return req;
    }

    private static string AssinarHmac(string payload, string segredo)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(segredo));
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
    }
}

public sealed class FabricaApiComprasTeste : WebApplicationFactory<Program>
{
    public const string SegredoWebhookTeste = "segredo_webhook_teste_d28_super_seguro";
    private readonly string _nomeBanco = $"d28_compras_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(servicos =>
        {
            servicos.RemoveAll<DbContextOptions<D28DbContext>>();
            servicos.RemoveAll<D28DbContext>();
            servicos.AddDbContext<D28DbContext>(op => op.UseInMemoryDatabase(_nomeBanco));

            servicos.RemoveAll<IGatewayPagamento>();
            servicos.AddSingleton<IGatewayPagamento, GatewayPagamentoDoubleTeste>();

            using var provedor = servicos.BuildServiceProvider();
            using var escopo = provedor.CreateScope();
            var db = escopo.ServiceProvider.GetRequiredService<D28DbContext>();
            var hash = escopo.ServiceProvider.GetRequiredService<IServicoHashSenha>();
            var config = escopo.ServiceProvider.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();

            InicializadorBancoDados.GarantirDadosBaseAsync(db, hash, config, ambienteDesenvolvimento: false).GetAwaiter().GetResult();

            var perfilAdmin = db.PerfisAcesso.First(p => p.Codigo == PerfilAdministrativo.Administrador);
            var perfilOperador = db.PerfisAcesso.First(p => p.Codigo == PerfilAdministrativo.Operador);

            db.UsuariosAdministrativos.Add(new UsuarioAdministrativo(
                "Admin Teste", "admin@d28.local", hash.GerarHash("Admin@2026"), perfilAdmin.Id, PerfilAdministrativo.Administrador));
            db.UsuariosAdministrativos.Add(new UsuarioAdministrativo(
                "Operador Teste", "operador@d28.local", hash.GerarHash("Operador@2026"), perfilOperador.Id, PerfilAdministrativo.Operador));

            db.SaveChanges();
        });
    }

    private sealed class GatewayPagamentoDoubleTeste : IGatewayPagamento
    {
        public string NomeProvedor => "TesteGateway";
        public bool CredenciaisConfiguradas => true;

        public Task<ResultadoCobrancaGateway> CriarCobrancaAsync(SolicitacaoCobrancaGateway s, CancellationToken ct = default) =>
            Task.FromResult(new ResultadoCobrancaGateway(
                true, NomeProvedor, $"REF-{s.PedidoId:N}", StatusPagamento.Pendente,
                CodigoPixCopiaCola: $"000201PIXTESTE{s.NumeroPedido}",
                ExpiraEmUtc: DateTime.UtcNow.AddMinutes(30)));

        public bool ValidarAssinaturaWebhook(string payloadBruto, string? assinaturaRecebida)
        {
            if (string.IsNullOrWhiteSpace(assinaturaRecebida)) return false;
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SegredoWebhookTeste));
            var esperado = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payloadBruto))).ToLowerInvariant();
            return string.Equals(esperado, assinaturaRecebida.Trim().ToLowerInvariant(), StringComparison.Ordinal);
        }
    }
}
