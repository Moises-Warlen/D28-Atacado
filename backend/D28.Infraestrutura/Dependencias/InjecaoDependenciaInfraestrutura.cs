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

namespace D28.Infraestrutura.Dependencias;

public static class InjecaoDependenciaInfraestrutura
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection servicos,
        IConfiguration configuracao)
    {
        var stringConexao = configuracao.GetConnectionString("PostgreSQL")
            ?? throw new InvalidOperationException("Configure ConnectionStrings:PostgreSQL via variáveis de ambiente ou appsettings.");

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
        servicos.AddHttpClient<IGatewayPagamento, AdaptadorGatewayPagamentoMercadoPago>(c => c.Timeout = TimeSpan.FromSeconds(20));

        return servicos;
    }
}
