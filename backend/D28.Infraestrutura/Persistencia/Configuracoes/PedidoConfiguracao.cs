using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D28.Infraestrutura.Persistencia.Configuracoes;

public sealed class PedidoConfiguracao : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> construtor)
    {
        construtor.ToTable("pedidos");
        construtor.HasKey(x => x.Id);

        construtor.Property(x => x.Id).HasColumnName("id");
        construtor.Property(x => x.ClienteId).HasColumnName("cliente_id").IsRequired();
        construtor.Property(x => x.ValorMinimoAplicado).HasColumnName("valor_minimo_aplicado").HasPrecision(12, 2).IsRequired();
        construtor.Property(x => x.ValorFrete).HasColumnName("valor_frete").HasPrecision(12, 2).IsRequired();
        construtor.Property(x => x.ValorDesconto).HasColumnName("valor_desconto").HasPrecision(12, 2).IsRequired();
        construtor.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        construtor.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        construtor.Ignore(x => x.TotalProdutos);
        construtor.Ignore(x => x.TotalProdutosComDesconto);
        construtor.Ignore(x => x.TotalPedido);
        construtor.Ignore(x => x.EventosDominio);

        construtor.HasIndex(x => x.ClienteId).HasDatabaseName("ix_pedidos_cliente_id");
        construtor.HasIndex(x => x.CriadoEmUtc).HasDatabaseName("ix_pedidos_criado_em_utc");

        construtor.OwnsMany(x => x.Itens, itens =>
        {
            itens.ToTable("itens_pedido");
            itens.WithOwner().HasForeignKey("pedido_id");
            itens.HasKey(i => i.Id);

            itens.Property(i => i.Id).HasColumnName("id").ValueGeneratedNever();
            itens.Property(i => i.ProdutoId).HasColumnName("produto_id").IsRequired();
            itens.Property(i => i.NomeProduto).HasColumnName("nome_produto").HasMaxLength(160).IsRequired();
            itens.Property(i => i.PrecoUnitario).HasColumnName("preco_unitario").HasPrecision(12, 2).IsRequired();
            itens.Property(i => i.Quantidade).HasColumnName("quantidade").IsRequired();
            itens.Property(i => i.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
            itens.Property(i => i.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

            itens.Ignore(i => i.Subtotal);
        });

        construtor.Navigation(x => x.Itens).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
