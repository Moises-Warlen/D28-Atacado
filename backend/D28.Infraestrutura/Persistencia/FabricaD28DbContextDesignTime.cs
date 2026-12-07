using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace D28.Infraestrutura.Persistencia;

public sealed class FabricaD28DbContextDesignTime : IDesignTimeDbContextFactory<D28DbContext>
{
    public D28DbContext CreateDbContext(string[] args)
    {
        var conexao = Environment.GetEnvironmentVariable("ConnectionStrings__PostgreSQL")
            ?? "Host=localhost;Port=5432;Database=d28_atacado;Username=postgres;Password=SOMENTE_DESIGN_TIME";

        var opcoes = new DbContextOptionsBuilder<D28DbContext>()
            .UseNpgsql(conexao, npgsql =>
                npgsql.MigrationsAssembly(typeof(D28DbContext).Assembly.FullName))
            .Options;

        return new D28DbContext(opcoes);
    }
}
