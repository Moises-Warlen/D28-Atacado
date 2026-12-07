using D28.API.Configuracoes;
using D28.API.Middlewares;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.Dependencias;
using D28.Infraestrutura.Dependencias;
using D28.Infraestrutura.Persistencia;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var construtor = WebApplication.CreateBuilder(args);

construtor.Services
    .AdicionarConfiguracoesApi(construtor.Configuration, construtor.Environment)
    .AdicionarAplicacao()
    .AdicionarInfraestrutura(construtor.Configuration);

var app = construtor.Build();

var opcoesProxy = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
opcoesProxy.KnownNetworks.Clear();
opcoesProxy.KnownProxies.Clear();
app.UseForwardedHeaders(opcoesProxy);

app.UseMiddleware<MiddlewareSegurancaCorrelacao>();
app.UseMiddleware<MiddlewareTratamentoExcecoes>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(opcoes =>
    {
        opcoes.SwaggerEndpoint("/swagger/v1/swagger.json", "D28 Atacado API v1");
        opcoes.RoutePrefix = "swagger";
    });
}
else
{
    app.UseHsts();
}

app.UseCors(ConfiguracaoApi.PoliticaCorsPadrao);
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Inicialização segura de perfis RBAC, configuração padrão e dados demonstrativos (somente quando banco estiver acessível)
if (!string.Equals(app.Environment.EnvironmentName, "Testing", StringComparison.OrdinalIgnoreCase))
{
    using var escopo = app.Services.CreateScope();
    var registrador = escopo.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var contexto = escopo.ServiceProvider.GetRequiredService<D28DbContext>();
        if (await contexto.Database.CanConnectAsync())
        {
            var aplicarMigrations = string.Equals(
                app.Configuration["D28_APLICAR_MIGRATIONS_STARTUP"] ?? Environment.GetEnvironmentVariable("D28_APLICAR_MIGRATIONS_STARTUP"),
                "true",
                StringComparison.OrdinalIgnoreCase);

            if (aplicarMigrations && contexto.Database.IsRelational())
            {
                await contexto.Database.MigrateAsync();
                registrador.LogInformation("Migrations PostgreSQL aplicadas com sucesso na inicialização.");
            }

            var servicoHash = escopo.ServiceProvider.GetRequiredService<IServicoHashSenha>();
            await InicializadorBancoDados.GarantirDadosBaseAsync(
                contexto, servicoHash, app.Configuration, app.Environment.IsDevelopment(), registrador);
        }
    }
    catch (Exception ex)
    {
        registrador.LogWarning(ex, "Inicialização automática do banco adiada (verifique ConnectionStrings:PostgreSQL e migrations).");
    }
}

app.Run();

public partial class Program;
