using D28.Aplicacao.CasosDeUso;
using D28.Aplicacao.Contratos;
using D28.Infraestrutura.Persistencia;
using Microsoft.EntityFrameworkCore;

var construtor = WebApplication.CreateBuilder(args);
construtor.Services.AddEndpointsApiExplorer();
construtor.Services.AddSwaggerGen();

var conexao = construtor.Configuration.GetConnectionString("PostgreSQL")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:PostgreSQL.");

construtor.Services.AddDbContext<D28DbContext>(opcoes => opcoes.UseNpgsql(conexao));
construtor.Services.AddScoped<IRepositorioPedido, RepositorioPedido>();
construtor.Services.AddScoped<CriarPedido>();

var app = construtor.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.MapGet("/api/saude", () => Results.Ok(new { sistema = "D28 Atacado", situacao = "operacional" }));
app.MapGet("/api/regras-comerciais", () => Results.Ok(new { modalidade = "Atacado", pedidoMinimo = 150.00m, moeda = "BRL" }));
app.Run();
