using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using D28.API.Servicos;
using D28.Aplicacao.Configuracoes;
using D28.Aplicacao.Contratos;
using D28.Dominio.Enumeradores;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace D28.API.Configuracoes;

public static class ConfiguracaoApi
{
    public const string PoliticaCorsPadrao = "CorsD28Atacado";
    public const string PoliticaRateLimitGeral = "LimiteGeral";
    public const string PoliticaRateLimitAutenticacao = "LimiteAutenticacao";

    public const string PoliticaCliente = "SomenteCliente";
    public const string PoliticaAdminOperador = "AdminOperadorOuSuperior";
    public const string PoliticaAdminGerente = "AdminGerenteOuSuperior";
    public const string PoliticaAdminTotal = "AdminTotal";

    public static IServiceCollection AdicionarConfiguracoesApi(
        this IServiceCollection servicos,
        IConfiguration configuracao,
        IHostEnvironment ambiente)
    {
        servicos.Configure<OpcoesComerciais>(configuracao.GetSection(OpcoesComerciais.Secao));

        var chaveJwt = configuracao["Jwt:ChaveSecreta"];
        if (string.IsNullOrWhiteSpace(chaveJwt) || chaveJwt.Length < 32)
        {
            if (ambiente.IsDevelopment() || ambiente.EnvironmentName == "Testing")
            {
                // Chave efêmera somente em desenvolvimento/testes quando variável de ambiente não foi informada
                chaveJwt = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            }
            else
            {
                throw new InvalidOperationException(
                    "Defina a variável de ambiente Jwt__ChaveSecreta com pelo menos 32 caracteres em produção.");
            }
        }

        var emissor = configuracao["Jwt:Emissor"] ?? "D28.Atacado.API";
        var audiencia = configuracao["Jwt:Audiencia"] ?? "D28.Atacado.Clientes";
        var expiracao = int.TryParse(configuracao["Jwt:ExpiracaoMinutos"], out var min) ? min : 60;

        servicos.Configure<OpcoesJwt>(opcoes =>
        {
            opcoes.Emissor = emissor;
            opcoes.Audiencia = audiencia;
            opcoes.ChaveSecreta = chaveJwt;
            opcoes.ExpiracaoMinutos = expiracao;
        });

        servicos.AddHttpContextAccessor();
        servicos.AddScoped<IContextoUsuarioAtual, ContextoUsuarioAtualHttp>();

        servicos
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opcoes =>
            {
                opcoes.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = emissor,
                    ValidAudience = audiencia,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveJwt)),
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        servicos.AddAuthorizationBuilder()
            .AddPolicy(PoliticaCliente, p => p.RequireClaim("tipo_usuario", "Cliente"))
            .AddPolicy(PoliticaAdminOperador, p => p
                .RequireClaim("tipo_usuario", "Admin")
                .RequireRole(
                    PerfilAdministrativo.Operador.ToString(),
                    PerfilAdministrativo.Gerente.ToString(),
                    PerfilAdministrativo.Administrador.ToString()))
            .AddPolicy(PoliticaAdminGerente, p => p
                .RequireClaim("tipo_usuario", "Admin")
                .RequireRole(
                    PerfilAdministrativo.Gerente.ToString(),
                    PerfilAdministrativo.Administrador.ToString()))
            .AddPolicy(PoliticaAdminTotal, p => p
                .RequireClaim("tipo_usuario", "Admin")
                .RequireRole(PerfilAdministrativo.Administrador.ToString()));

        servicos.AddControllers()
            .AddJsonOptions(opcoes =>
            {
                opcoes.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                opcoes.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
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

        var origensPermitidas = (configuracao.GetSection("Cors:OrigensPermitidas").Get<string[]>() ?? [])
            .Where(o => !string.IsNullOrWhiteSpace(o))
            .Select(o => o.Trim().TrimEnd('/'))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (origensPermitidas.Length == 0)
            origensPermitidas = ["http://localhost:5173", "http://127.0.0.1:5173"];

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
                cfg.PermitLimit = 180;
                cfg.Window = TimeSpan.FromMinutes(1);
                cfg.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                cfg.QueueLimit = 0;
            });

            opcoes.AddFixedWindowLimiter(PoliticaRateLimitAutenticacao, cfg =>
            {
                cfg.PermitLimit = 20;
                cfg.Window = TimeSpan.FromMinutes(1);
                cfg.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                cfg.QueueLimit = 0;
            });
        });

        return servicos;
    }
}
