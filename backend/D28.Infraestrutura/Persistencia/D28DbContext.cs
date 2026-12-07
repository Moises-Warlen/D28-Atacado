using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace D28.Infraestrutura.Persistencia;

public sealed class D28DbContext(DbContextOptions<D28DbContext> opcoes) : DbContext(opcoes)
{
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    protected override void OnModelCreating(ModelBuilder construtorModelo)
    {
        base.OnModelCreating(construtorModelo);
        construtorModelo.ApplyConfigurationsFromAssembly(typeof(D28DbContext).Assembly);
    }
}
