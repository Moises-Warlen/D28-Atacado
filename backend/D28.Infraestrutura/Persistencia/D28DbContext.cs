using D28.Dominio.Comum;
using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace D28.Infraestrutura.Persistencia;

public sealed class D28DbContext(DbContextOptions<D28DbContext> opcoes) : DbContext(opcoes)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<EnderecoCliente> EnderecosCliente => Set<EnderecoCliente>();
    public DbSet<PerfilAcesso> PerfisAcesso => Set<PerfilAcesso>();
    public DbSet<PermissaoPerfil> PermissoesPerfil => Set<PermissaoPerfil>();
    public DbSet<UsuarioAdministrativo> UsuariosAdministrativos => Set<UsuarioAdministrativo>();

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<ImagemProduto> ImagensProduto => Set<ImagemProduto>();
    public DbSet<VariacaoProduto> VariacoesProduto => Set<VariacaoProduto>();
    public DbSet<MovimentacaoEstoque> MovimentacoesEstoque => Set<MovimentacaoEstoque>();

    public DbSet<Carrinho> Carrinhos => Set<Carrinho>();
    public DbSet<ItemCarrinho> ItensCarrinho => Set<ItemCarrinho>();

    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();
    public DbSet<HistoricoStatusPedido> HistoricosStatusPedido => Set<HistoricoStatusPedido>();

    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    public DbSet<TransacaoPagamento> TransacoesPagamento => Set<TransacaoPagamento>();

    public DbSet<Cupom> Cupons => Set<Cupom>();
    public DbSet<Promocao> Promocoes => Set<Promocao>();

    public DbSet<RegraFrete> RegrasFrete => Set<RegraFrete>();
    public DbSet<RastreamentoEntrega> RastreamentosEntrega => Set<RastreamentoEntrega>();
    public DbSet<EventoRastreamento> EventosRastreamento => Set<EventoRastreamento>();

    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<ConfiguracaoLoja> ConfiguracoesLoja => Set<ConfiguracaoLoja>();
    public DbSet<LogAuditoria> LogsAuditoria => Set<LogAuditoria>();

    protected override void OnModelCreating(ModelBuilder construtorModelo)
    {
        base.OnModelCreating(construtorModelo);
        construtorModelo.ApplyConfigurationsFromAssembly(typeof(D28DbContext).Assembly);

        // Em DDD, as entidades geram seu próprio Guid no domínio; ValueGeneratedNever garante INSERT correto para filhos adicionados a agregados rastreados.
        foreach (var tipoEntidade in construtorModelo.Model.GetEntityTypes())
        {
            if (typeof(EntidadeBase).IsAssignableFrom(tipoEntidade.ClrType))
            {
                tipoEntidade.FindProperty(nameof(EntidadeBase.Id))?.SetValueGenerationStrategy(
                    Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.None);
                var propId = tipoEntidade.FindProperty(nameof(EntidadeBase.Id));
                if (propId is not null)
                    propId.ValueGenerated = Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.Never;
            }
        }
    }
}
