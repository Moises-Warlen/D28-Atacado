using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using D28.Aplicacao.Comum;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.DTOs.Catalogo;
using D28.Aplicacao.DTOs.Clientes;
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

public sealed class CatalogoClientesApiTestes : IClassFixture<FabricaApiBancoMemoria>
{
    private static readonly JsonSerializerOptions OpcoesJson = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http;

    public CatalogoClientesApiTestes(FabricaApiBancoMemoria fabrica)
    {
        _http = fabrica.CreateClient();
    }

    [Fact]
    public async Task FluxoCompleto_CadastroAprovacaoRBAC_EPrecosAtacadoProtegidos()
    {
        // 1. Visitante anônimo vê vitrine, mas preços de atacado ficam ocultos
        var vitrineAnonima = await _http.GetFromJsonAsync<VitrineLojaDto>("/api/catalogo/vitrine");
        Assert.NotNull(vitrineAnonima);
        Assert.NotEmpty(vitrineAnonima.Destaques);
        Assert.False(vitrineAnonima.ClientePodeVerPrecos);
        Assert.All(vitrineAnonima.Destaques, p =>
        {
            Assert.True(p.PrecoOcultoPorAprovacao);
            Assert.Null(p.PrecoAtacado);
            Assert.Null(p.PrecoVigente);
        });

        // 2. Endpoint /api/clientes/me exige autenticação
        var semAuth = await _http.GetAsync("/api/clientes/me");
        Assert.Equal(HttpStatusCode.Unauthorized, semAuth.StatusCode);

        // 3. Cliente se cadastra (status inicial: AguardandoAprovacao)
        var cadastroReq = new CadastroClienteEntradaDto(
            NomeCompleto: "Lojista Teste D28",
            TipoPessoa: TipoPessoa.PessoaFisica,
            Documento: "52998224725",
            Email: "lojista.teste@d28.com.br",
            Telefone: "11988887777",
            WhatsApp: "11988887777",
            Senha: "SenhaForte@2026",
            AceiteLgpd: true,
            EnderecoInicial: new EnderecoEntradaDto("Loja", "Lojista Teste", "01001000", "Praça da Sé", "100", null, "Sé", "São Paulo", "SP", true));

        var respCadastro = await _http.PostAsJsonAsync("/api/autenticacao/cadastro-cliente", cadastroReq);
        Assert.Equal(HttpStatusCode.Created, respCadastro.StatusCode);
        var authCliente = await respCadastro.Content.ReadFromJsonAsync<RespostaAutenticacaoClienteDto>(OpcoesJson);
        Assert.NotNull(authCliente);
        Assert.Equal(StatusCliente.AguardandoAprovacao, authCliente.Cliente.Status);
        Assert.False(authCliente.Cliente.PodeVisualizarPrecosAtacado);

        // 4. Cliente ainda aguardando aprovação continua sem ver preços
        using var reqVitrinePendente = new HttpRequestMessage(HttpMethod.Get, "/api/catalogo/vitrine");
        reqVitrinePendente.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authCliente.Token);
        var respVitrinePendente = await _http.SendAsync(reqVitrinePendente);
        var vitrinePendente = await respVitrinePendente.Content.ReadFromJsonAsync<VitrineLojaDto>(OpcoesJson);
        Assert.NotNull(vitrinePendente);
        Assert.False(vitrinePendente.ClientePodeVerPrecos);
        Assert.All(vitrinePendente.Destaques, p => Assert.Null(p.PrecoAtacado));

        // 5. Operador NÃO tem permissão para aprovar clientes (RBAC -> 403 Forbidden)
        var loginOperadorResp = await _http.PostAsJsonAsync("/api/autenticacao/entrar-admin",
            new LoginEntradaDto("operador@d28.local", "Operador@2026"));
        Assert.Equal(HttpStatusCode.OK, loginOperadorResp.StatusCode);
        var authOperador = await loginOperadorResp.Content.ReadFromJsonAsync<RespostaAutenticacaoAdminDto>(OpcoesJson);
        Assert.NotNull(authOperador);

        using var reqAprovarOperador = new HttpRequestMessage(HttpMethod.Post, $"/api/admin/clientes/{authCliente.Cliente.Id}/aprovar");
        reqAprovarOperador.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authOperador.Token);
        reqAprovarOperador.Content = JsonContent.Create(new DecisaoAprovacaoClienteEntradaDto("Tentativa indevida"));
        var respOp = await _http.SendAsync(reqAprovarOperador);
        Assert.Equal(HttpStatusCode.Forbidden, respOp.StatusCode);

        // 6. Administrador aprova o cliente
        var loginAdminResp = await _http.PostAsJsonAsync("/api/autenticacao/entrar-admin",
            new LoginEntradaDto("admin@d28.local", "Admin@2026"));
        Assert.Equal(HttpStatusCode.OK, loginAdminResp.StatusCode);
        var authAdmin = await loginAdminResp.Content.ReadFromJsonAsync<RespostaAutenticacaoAdminDto>(OpcoesJson);
        Assert.NotNull(authAdmin);

        using var reqAprovarAdmin = new HttpRequestMessage(HttpMethod.Post, $"/api/admin/clientes/{authCliente.Cliente.Id}/aprovar");
        reqAprovarAdmin.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authAdmin.Token);
        reqAprovarAdmin.Content = JsonContent.Create(new DecisaoAprovacaoClienteEntradaDto("Cadastro conferido"));
        var respAdmin = await _http.SendAsync(reqAprovarAdmin);
        Assert.Equal(HttpStatusCode.OK, respAdmin.StatusCode);
        var clienteAprovado = await respAdmin.Content.ReadFromJsonAsync<ClienteResumoDto>(OpcoesJson);
        Assert.NotNull(clienteAprovado);
        Assert.Equal(StatusCliente.Aprovado, clienteAprovado.Status);

        // 7. Agora o cliente aprovado visualiza os preços reais de atacado na vitrine e no detalhe
        using var reqVitrineAprovada = new HttpRequestMessage(HttpMethod.Get, "/api/catalogo/vitrine");
        reqVitrineAprovada.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authCliente.Token);
        var respVitrineAprovada = await _http.SendAsync(reqVitrineAprovada);
        var vitrineAprovada = await respVitrineAprovada.Content.ReadFromJsonAsync<VitrineLojaDto>(OpcoesJson);
        Assert.NotNull(vitrineAprovada);
        Assert.True(vitrineAprovada.ClientePodeVerPrecos);
        Assert.All(vitrineAprovada.Destaques, p =>
        {
            Assert.False(p.PrecoOcultoPorAprovacao);
            Assert.NotNull(p.PrecoAtacado);
            Assert.True(p.PrecoAtacado > 0);
        });

        // 8. Sitemap XML dinâmico funciona
        var sitemap = await _http.GetStringAsync("/sitemap.xml");
        Assert.Contains("<urlset", sitemap);
        Assert.Contains("/produto/", sitemap);
    }
}

public sealed class FabricaApiBancoMemoria : WebApplicationFactory<Program>
{
    private readonly string _nomeBanco = $"d28_teste_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("RegrasComerciais:ExigirAprovacaoClienteParaPrecos", "true");
        builder.ConfigureServices(servicos =>
        {
            servicos.RemoveAll<DbContextOptions<D28DbContext>>();
            servicos.RemoveAll<D28DbContext>();
            servicos.AddDbContext<D28DbContext>(op => op.UseInMemoryDatabase(_nomeBanco));

            using var provedor = servicos.BuildServiceProvider();
            using var escopo = provedor.CreateScope();
            var db = escopo.ServiceProvider.GetRequiredService<D28DbContext>();
            var hash = escopo.ServiceProvider.GetRequiredService<IServicoHashSenha>();
            var config = escopo.ServiceProvider.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();

            InicializadorBancoDados.GarantirDadosBaseAsync(db, hash, config, ambienteDesenvolvimento: true).GetAwaiter().GetResult();

            // Este teste valida especificamente o modo opcional de aprovação prévia obrigatória ativado pelo administrador
            var cfg = db.ConfiguracoesLoja.First();
            cfg.AtualizarPoliticaCadastro(
                exigirAprovacaoClienteParaPrecos: true,
                cfg.PermitirCadastroPf,
                cfg.PermitirCadastroPj,
                cfg.DocumentoExigidoPf,
                cfg.DocumentoExigidoPj);

            var perfilAdmin = db.PerfisAcesso.First(p => p.Codigo == PerfilAdministrativo.Administrador);
            var perfilOperador = db.PerfisAcesso.First(p => p.Codigo == PerfilAdministrativo.Operador);

            db.UsuariosAdministrativos.Add(new UsuarioAdministrativo(
                "Admin Teste", "admin@d28.local", hash.GerarHash("Admin@2026"), perfilAdmin.Id, PerfilAdministrativo.Administrador));
            db.UsuariosAdministrativos.Add(new UsuarioAdministrativo(
                "Operador Teste", "operador@d28.local", hash.GerarHash("Operador@2026"), perfilOperador.Id, PerfilAdministrativo.Operador));

            db.SaveChanges();
        });
    }
}
