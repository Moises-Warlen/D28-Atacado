using System.Threading.RateLimiting;
using D28.Aplicacao.Configuracoes;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;

namespace D28.API.Configuracoes;

public static class ConfiguracaoApi
{
    public const string PoliticaCorsPadrao = "CorsD28Atacado";
    public const string PoliticaRateLimitGeral = "LimiteGeral";
    public const string PoliticaRateLimitAutenticacao = "LimiteAutenticacao";

    public static IServiceCollection AdicionarConfiguracoesApi(
        this IServiceCollection servicos,
        IConfiguration configuracao)
    {
        servicos.Configure<OpcoesComerciais>(configuracao.GetSection(OpcoesComerciais.Secao));
        servicos.Configure<OpcoesJwt>(configuracao.GetSection(OpcoesJwt.Secao));

        servicos.AddControllers()
            .AddJsonOptions(opcoes =>
            {
                opcoes.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            });

        servicos.AddEndpointsApiExplorer();
        servicos.AddSwaggerGen(opcoes =>
        {
            opcoes.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "D28 Atacado — API",
                Version = "v1",
                Description = "API REST oficial da plataforma de comércio eletrônico atacadista D28 Atacado."
            });

            var esquemaJwt = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Informe o token JWT no formato: Bearer {seu_token}",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            opcoes.AddSecurityDefinition("Bearer", esquemaJwt);
            opcoes.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [esquemaJwt] = Array.Empty<string>()
            });
        });

        var origensPermitidas = configuracao.GetSection("Cors:OrigensPermitidas").Get<string[]>()
            ?? ["http://localhost:5173", "http://127.0.0.1:5173"];

        servicos.AddCors(opcoes =>
        {
            opcoes.AddPolicy(PoliticaCorsPadrao, politica =>
            {
                politica
                    .WithOrigins(origensPermitidas)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        servicos.AddRateLimiter(opcoes =>
        {
            opcoes.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            opcoes.AddFixedWindowLimiter(PoliticaRateLimitGeral, cfg =>
            {
                cfg.PermitLimit = 120;
                cfg.Window = TimeSpan.FromMinutes(1);
                cfg.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                cfg.QueueLimit = 0;
            });

            opcoes.AddFixedWindowLimiter(PoliticaRateLimitAutenticacao, cfg =>
            {
                cfg.PermitLimit = 15;
                cfg.Window = TimeSpan.FromMinutes(1);
                cfg.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                cfg.QueueLimit = 0;
            });
        });

        return servicos;
    }
}
