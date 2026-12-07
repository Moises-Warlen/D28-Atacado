using D28.Aplicacao.Contratos;
using D28.Dominio.Contratos;
using D28.Infraestrutura.Persistencia;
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
        servicos.AddScoped<IRepositorioPedido, RepositorioPedido>();
        servicos.AddSingleton<IServicoDataHora, ServicoDataHoraSistema>();
        servicos.AddScoped<IServicoSaudeBanco, ServicoSaudeBancoPostgres>();

        return servicos;
    }
}
