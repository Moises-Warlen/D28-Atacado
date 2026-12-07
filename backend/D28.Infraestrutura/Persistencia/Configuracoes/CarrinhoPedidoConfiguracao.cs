using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D28.Infraestrutura.Persistencia.Configuracoes;

public sealed class CarrinhoConfiguracao : IEntityTypeConfiguration<Carrinho>
{
    public void Configure(EntityTypeBuilder<Carrinho> e)
    {
        e.ToTable("carrinhos");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.ClienteId).HasColumnName("cliente_id");
        e.Property(x => x.ChaveSessao).HasColumnName("chave_sessao").HasMaxLength(120).IsRequired();
        e.Property(x => x.CupomCodigo).HasColumnName("cupom_codigo").HasMaxLength(50);
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.Ignore(x => x.SubtotalProdutos);
        e.Ignore(x => x.QuantidadeTotalPecas);
        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.ChaveSessao).IsUnique().HasDatabaseName("ux_carrinhos_chave_sessao");
        e.HasIndex(x => x.ClienteId).HasDatabaseName("ix_carrinhos_cliente_id");

        e.HasOne<Cliente>().WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.SetNull);

        e.HasMany(x => x.Itens)
            .WithOne()
            .HasForeignKey(i => i.CarrinhoId)
            .OnDelete(DeleteBehavior.Cascade);

        e.Navigation(x => x.Itens).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class ItemCarrinhoConfiguracao : IEntityTypeConfiguration<ItemCarrinho>
{
    public void Configure(EntityTypeBuilder<ItemCarrinho> e)
    {
        e.ToTable("itens_carrinho");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.CarrinhoId).HasColumnName("carrinho_id").IsRequired();
        e.Property(x => x.ProdutoId).HasColumnName("produto_id").IsRequired();
        e.Property(x => x.VariacaoProdutoId).HasColumnName("variacao_produto_id");
        e.Property(x => x.NomeProduto).HasColumnName("nome_produto").HasMaxLength(180).IsRequired();
        e.Property(x => x.Cor).HasColumnName("cor").HasMaxLength(60);
        e.Property(x => x.Tamanho).HasColumnName("tamanho").HasMaxLength(24);
        e.Property(x => x.ImagemUrl).HasColumnName("imagem_url").HasMaxLength(600);
        e.Property(x => x.PrecoUnitario).HasColumnName("preco_unitario").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.Quantidade).HasColumnName("quantidade").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.Ignore(x => x.Subtotal);

        e.HasIndex(x => x.CarrinhoId).HasDatabaseName("ix_itens_carrinho_carrinho_id");
        e.HasOne<Produto>().WithMany().HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class PedidoConfiguracao : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> e)
    {
        e.ToTable("pedidos");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.NumeroPedido).HasColumnName("numero_pedido").HasMaxLength(40).IsRequired();
        e.Property(x => x.ClienteId).HasColumnName("cliente_id").IsRequired();
        e.Property(x => x.Status).HasColumnName("status").IsRequired();
        e.Property(x => x.ValorMinimoAplicado).HasColumnName("valor_minimo_aplicado").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.ValorSubtotalProdutos).HasColumnName("valor_subtotal_produtos").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.ValorDesconto).HasColumnName("valor_desconto").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.ValorFrete).HasColumnName("valor_frete").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.ValorTotal).HasColumnName("valor_total").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.CupomCodigo).HasColumnName("cupom_codigo").HasMaxLength(50);
        e.Property(x => x.ModalidadeFrete).HasColumnName("modalidade_frete").HasMaxLength(100);
        e.Property(x => x.PrazoEntregaDias).HasColumnName("prazo_entrega_dias");
        e.Property(x => x.EnderecoEntregaJson).HasColumnName("endereco_entrega_json").HasColumnType("jsonb").IsRequired();
        e.Property(x => x.Observacoes).HasColumnName("observacoes").HasMaxLength(1000);
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.Ignore(x => x.TotalProdutos);
        e.Ignore(x => x.TotalProdutosComDesconto);
        e.Ignore(x => x.TotalPedido);
        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.NumeroPedido).IsUnique().HasDatabaseName("ux_pedidos_numero_pedido");
        e.HasIndex(x => x.ClienteId).HasDatabaseName("ix_pedidos_cliente_id");
        e.HasIndex(x => x.Status).HasDatabaseName("ix_pedidos_status");
        e.HasIndex(x => x.CriadoEmUtc).HasDatabaseName("ix_pedidos_criado_em_utc");

        e.HasOne<Cliente>().WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);

        e.HasMany(x => x.Itens)
            .WithOne()
            .HasForeignKey(i => i.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        e.HasMany(x => x.HistoricoStatus)
            .WithOne()
            .HasForeignKey(h => h.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        e.Navigation(x => x.Itens).UsePropertyAccessMode(PropertyAccessMode.Field);
        e.Navigation(x => x.HistoricoStatus).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class ItemPedidoConfiguracao : IEntityTypeConfiguration<ItemPedido>
{
    public void Configure(EntityTypeBuilder<ItemPedido> e)
    {
        e.ToTable("itens_pedido");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.PedidoId).HasColumnName("pedido_id").IsRequired();
        e.Property(x => x.ProdutoId).HasColumnName("produto_id").IsRequired();
        e.Property(x => x.VariacaoProdutoId).HasColumnName("variacao_produto_id");
        e.Property(x => x.CodigoSku).HasColumnName("codigo_sku").HasMaxLength(96).IsRequired();
        e.Property(x => x.NomeProduto).HasColumnName("nome_produto").HasMaxLength(180).IsRequired();
        e.Property(x => x.Cor).HasColumnName("cor").HasMaxLength(60);
        e.Property(x => x.Tamanho).HasColumnName("tamanho").HasMaxLength(24);
        e.Property(x => x.PrecoUnitario).HasColumnName("preco_unitario").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.Quantidade).HasColumnName("quantidade").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.Ignore(x => x.Subtotal);

        e.HasIndex(x => x.PedidoId).HasDatabaseName("ix_itens_pedido_pedido_id");
        e.HasOne<Produto>().WithMany().HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class HistoricoStatusPedidoConfiguracao : IEntityTypeConfiguration<HistoricoStatusPedido>
{
    public void Configure(EntityTypeBuilder<HistoricoStatusPedido> e)
    {
        e.ToTable("historico_status_pedido");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.PedidoId).HasColumnName("pedido_id").IsRequired();
        e.Property(x => x.StatusAnterior).HasColumnName("status_anterior").IsRequired();
        e.Property(x => x.StatusNovo).HasColumnName("status_novo").IsRequired();
        e.Property(x => x.Observacao).HasColumnName("observacao").HasMaxLength(500).IsRequired();
        e.Property(x => x.Responsavel).HasColumnName("responsavel").HasMaxLength(160).IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.HasIndex(x => x.PedidoId).HasDatabaseName("ix_historico_status_pedido_pedido_id");
    }
}
