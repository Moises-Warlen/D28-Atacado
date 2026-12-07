using D28.API.Configuracoes;
using D28.API.Middlewares;
using D28.Aplicacao.Dependencias;
using D28.Infraestrutura.Dependencias;

var construtor = WebApplication.CreateBuilder(args);

construtor.Services
    .AdicionarConfiguracoesApi(construtor.Configuration, construtor.Environment)
    .AdicionarAplicacao()
    .AdicionarInfraestrutura(construtor.Configuration);

var app = construtor.Build();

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
    app.UseHttpsRedirection();
}

app.UseCors(ConfiguracaoApi.PoliticaCorsPadrao);
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
