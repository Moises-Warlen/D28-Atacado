using System.Net;
using System.Net.Http.Json;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.DTOs.Sistema;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace D28.Testes.Integracao;

public sealed class SistemaApiTestes : IClassFixture<FabricaApiTeste>
{
    private readonly HttpClient _cliente;

    public SistemaApiTestes(FabricaApiTeste fabrica)
    {
        _cliente = fabrica.CreateClient();
    }

    [Fact]
    public async Task DeveRetornarRegrasComerciaisAtacadoComPedidoMinimo150()
    {
        var resposta = await _cliente.GetAsync("/api/regras-comerciais");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.True(resposta.Headers.Contains("X-Correlacao-Id"));
        Assert.Equal("nosniff", resposta.Headers.GetValues("X-Content-Type-Options").Single());

        var dados = await resposta.Content.ReadFromJsonAsync<RegrasComerciaisDto>();
        Assert.NotNull(dados);
        Assert.Equal("DZ8 Atacado", dados.NomeLoja);
        Assert.Equal("Atacado", dados.Modalidade);
        Assert.Equal(150.00m, dados.PedidoMinimo);
        Assert.Equal("BRL", dados.Moeda);
        Assert.False(dados.FreteContaParaMinimo);
    }

    [Fact]
    public async Task DeveRetornarStatusSaudeOperacional()
    {
        var resposta = await _cliente.GetAsync("/api/saude");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var dados = await resposta.Content.ReadFromJsonAsync<StatusSistemaDto>();
        Assert.NotNull(dados);
        Assert.Equal("DZ8 Atacado", dados.Sistema);
        Assert.Equal("operacional", dados.Situacao);
        Assert.Equal("conectado", dados.BancoDeDados);
    }
}

public sealed class FabricaApiTeste : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(servicos =>
        {
            servicos.RemoveAll<IServicoSaudeBanco>();
            servicos.AddScoped<IServicoSaudeBanco, SaudeBancoSimuladaTeste>();
        });
    }

    private sealed class SaudeBancoSimuladaTeste : IServicoSaudeBanco
    {
        public Task<bool> BancoAcessivelAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<bool> PossuiAdminAtivoAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }
}
