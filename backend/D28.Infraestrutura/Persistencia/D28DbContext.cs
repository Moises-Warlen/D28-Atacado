using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace D28.Infraestrutura.Persistencia;

public sealed class D28DbContext(DbContextOptions<D28DbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>(e =>
        {
            e.ToTable("produtos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(160).IsRequired();
            e.Property(x => x.Descricao).HasMaxLength(2000);
            e.Property(x => x.PrecoAtacado).HasPrecision(12, 2);
        });
        modelBuilder.Entity<Pedido>(e =>
        {
            e.ToTable("pedidos");
            e.HasKey(x => x.Id);
            e.Property(x => x.CriadoEm).IsRequired();
            e.OwnsMany(x => x.Itens, itens =>
            {
                itens.ToTable("itens_pedido");
                itens.WithOwner().HasForeignKey("PedidoId");
                itens.Property<Guid>("Id");
                itens.HasKey("Id");
                itens.Property(x => x.NomeProduto).HasMaxLength(160).IsRequired();
                itens.Property(x => x.PrecoUnitario).HasPrecision(12, 2);
            });
        });
    }
}
