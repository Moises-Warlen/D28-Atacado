using D28.Aplicacao.Contratos;
using D28.Dominio.Contratos;
using D28.Infraestrutura.Integracoes;
using D28.Infraestrutura.Persistencia;
using D28.Infraestrutura.Persistencia.Repositorios;
using D28.Infraestrutura.Seguranca;
using D28.Infraestrutura.Servicos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace D28.Infraestrutura.Dependencias;

public static class InjecaoDependenciaInfraestrutura
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection servicos,
        IConfiguration configuracao)
    {
        var conexaoBruta = configuracao.GetConnectionString("PostgreSQL")
            ?? Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? throw new InvalidOperationException("Configure ConnectionStrings:PostgreSQL ou DATABASE_URL via variáveis de ambiente.");

        var stringConexao = NormalizarStringConexaoPostgres(conexaoBruta);

        servicos.AddDbContext<D28DbContext>(opcoes =>
            opcoes.UseNpgsql(stringConexao, npgsql =>
            {
                npgsql.MigrationsAssembly(typeof(D28DbContext).Assembly.FullName);
                npgsql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        servicos.AddScoped<IUnidadeDeTrabalho, UnidadeDeTrabalho>();
        servicos.AddScoped<IRepositorioCategoria, RepositorioCategoria>();
        servicos.AddScoped<IRepositorioProduto, RepositorioProduto>();
        servicos.AddScoped<IRepositorioCliente, RepositorioCliente>();
        servicos.AddScoped<IRepositorioUsuarioAdministrativo, RepositorioUsuarioAdministrativo>();
        servicos.AddScoped<IRepositorioCarrinho, RepositorioCarrinho>();
        servicos.AddScoped<IRepositorioPedido, RepositorioPedido>();
        servicos.AddScoped<IRepositorioPagamento, RepositorioPagamento>();
        servicos.AddScoped<IRepositorioCupom, RepositorioCupom>();
        servicos.AddScoped<IRepositorioFreteEntrega, RepositorioFreteEntrega>();
        servicos.AddScoped<IRepositorioLoja, RepositorioLoja>();

        servicos.AddSingleton<IServicoDataHora, ServicoDataHoraSistema>();
        servicos.AddScoped<IServicoSaudeBanco, ServicoSaudeBancoPostgres>();
        servicos.AddSingleton<IServicoHashSenha, ServicoHashSenhaPbkdf2>();
        servicos.AddSingleton<IServicoTokenJwt, ServicoTokenJwt>();

        servicos.AddHttpClient<IServicoConsultaCep, ServicoConsultaCepViaCep>(c => c.Timeout = TimeSpan.FromSeconds(10));
        servicos.AddHttpClient<IServicoCotacaoTransportadora, AdaptadorMelhorEnvio>(c => c.Timeout = TimeSpan.FromSeconds(15));
        servicos.AddHttpClient<IGatewayPagamento, AdaptadorGatewayPagamentoMercadoPago>(c => c.Timeout = TimeSpan.FromSeconds(20));

        return servicos;
    }

    /// <summary>
    /// Converte URIs no formato postgres:// ou postgresql:// (padrão Render/Railway/Neon) para o formato Npgsql.
    /// </summary>
    public static string NormalizarStringConexaoPostgres(string conexaoBruta)
    {
        var texto = conexaoBruta.Trim();
        if (!texto.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !texto.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return texto;
        }

        var uri = new Uri(texto);
        var usuarioInfo = uri.UserInfo.Split(':', 2);
        var usuario = Uri.UnescapeDataString(usuarioInfo[0]);
        var senha = usuarioInfo.Length > 1 ? Uri.UnescapeDataString(usuarioInfo[1]) : string.Empty;
        var banco = uri.AbsolutePath.TrimStart('/');

        var construtor = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = banco,
            Username = usuario,
            Password = senha,
            SslMode = SslMode.Prefer
        };

        return construtor.ConnectionString;
    }
}
