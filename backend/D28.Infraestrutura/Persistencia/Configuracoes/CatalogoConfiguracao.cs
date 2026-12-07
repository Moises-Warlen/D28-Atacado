using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D28.Infraestrutura.Persistencia.Configuracoes;

public sealed class CategoriaConfiguracao : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> e)
    {
        e.ToTable("categorias");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(120).IsRequired();
        e.Property(x => x.Slug).HasColumnName("slug").HasMaxLength(180).IsRequired();
        e.Property(x => x.Descricao).HasColumnName("descricao").HasMaxLength(600).IsRequired();
        e.Property(x => x.CategoriaPaiId).HasColumnName("categoria_pai_id");
        e.Property(x => x.OrdemExibicao).HasColumnName("ordem_exibicao").IsRequired();
        e.Property(x => x.Ativa).HasColumnName("ativa").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.Slug).IsUnique().HasDatabaseName("ux_categorias_slug");
        e.HasIndex(x => x.CategoriaPaiId).HasDatabaseName("ix_categorias_categoria_pai_id");

        e.HasMany(x => x.Subcategorias)
            .WithOne()
            .HasForeignKey(x => x.CategoriaPaiId)
            .OnDelete(DeleteBehavior.Restrict);

        e.Navigation(x => x.Subcategorias).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class ProdutoConfiguracao : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> e)
    {
        e.ToTable("produtos");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(180).IsRequired();
        e.Property(x => x.Slug).HasColumnName("slug").HasMaxLength(200).IsRequired();
        e.Property(x => x.Descricao).HasColumnName("descricao").HasMaxLength(4000).IsRequired();
        e.Property(x => x.CodigoSku).HasColumnName("codigo_sku").HasMaxLength(64).IsRequired();
        e.Property(x => x.CategoriaId).HasColumnName("categoria_id");
        e.Property(x => x.PrecoAtacado).HasColumnName("preco_atacado").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.PrecoPromocional).HasColumnName("preco_promocional").HasPrecision(12, 2);
        e.Property(x => x.Estoque).HasColumnName("estoque").IsRequired();
        e.Property(x => x.EstoqueMinimoAlerta).HasColumnName("estoque_minimo_alerta").IsRequired();
        e.Property(x => x.Ativo).HasColumnName("ativo").IsRequired();
        e.Property(x => x.Destaque).HasColumnName("destaque").IsRequired();
        e.Property(x => x.Lancamento).HasColumnName("lancamento").IsRequired();
        e.Property(x => x.MaisVendido).HasColumnName("mais_vendido").IsRequired();
        e.Property(x => x.EmOferta).HasColumnName("em_oferta").IsRequired();
        e.Property(x => x.EhDemonstrativo).HasColumnName("eh_demonstrativo").IsRequired();
        e.Property(x => x.PesoGramas).HasColumnName("peso_gramas").IsRequired();
        e.Property(x => x.AlturaCm).HasColumnName("altura_cm").IsRequired();
        e.Property(x => x.LarguraCm).HasColumnName("largura_cm").IsRequired();
        e.Property(x => x.ComprimentoCm).HasColumnName("comprimento_cm").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.Slug).IsUnique().HasDatabaseName("ux_produtos_slug");
        e.HasIndex(x => x.CodigoSku).IsUnique().HasDatabaseName("ux_produtos_codigo_sku");
        e.HasIndex(x => x.CategoriaId).HasDatabaseName("ix_produtos_categoria_id");
        e.HasIndex(x => x.Ativo).HasDatabaseName("ix_produtos_ativo");

        e.HasOne<Categoria>()
            .WithMany()
            .HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        e.HasMany(x => x.Imagens)
            .WithOne()
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Cascade);

        e.HasMany(x => x.Variacoes)
            .WithOne()
            .HasForeignKey(v => v.ProdutoId)
            .OnDelete(DeleteBehavior.Cascade);

        e.Navigation(x => x.Imagens).UsePropertyAccessMode(PropertyAccessMode.Field);
        e.Navigation(x => x.Variacoes).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class ImagemProdutoConfiguracao : IEntityTypeConfiguration<ImagemProduto>
{
    public void Configure(EntityTypeBuilder<ImagemProduto> e)
    {
        e.ToTable("imagens_produto");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.ProdutoId).HasColumnName("produto_id").IsRequired();
        e.Property(x => x.Url).HasColumnName("url").HasColumnType("text").IsRequired();
        e.Property(x => x.TextoAlternativo).HasColumnName("texto_alternativo").HasMaxLength(200).IsRequired();
        e.Property(x => x.Ordem).HasColumnName("ordem").IsRequired();
        e.Property(x => x.Principal).HasColumnName("principal").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.HasIndex(x => x.ProdutoId).HasDatabaseName("ix_imagens_produto_produto_id");
    }
}

public sealed class VariacaoProdutoConfiguracao : IEntityTypeConfiguration<VariacaoProduto>
{
    public void Configure(EntityTypeBuilder<VariacaoProduto> e)
    {
        e.ToTable("variacoes_produto");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.ProdutoId).HasColumnName("produto_id").IsRequired();
        e.Property(x => x.CodigoSkuVariacao).HasColumnName("codigo_sku_variacao").HasMaxLength(96).IsRequired();
        e.Property(x => x.Cor).HasColumnName("cor").HasMaxLength(60).IsRequired();
        e.Property(x => x.CodigoCorHex).HasColumnName("codigo_cor_hex").HasMaxLength(16);
        e.Property(x => x.Tamanho).HasColumnName("tamanho").HasMaxLength(24).IsRequired();
        e.Property(x => x.PrecoAdicional).HasColumnName("preco_adicional").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.Estoque).HasColumnName("estoque").IsRequired();
        e.Property(x => x.EstoqueMinimoAlerta).HasColumnName("estoque_minimo_alerta").IsRequired();
        e.Property(x => x.Ativa).HasColumnName("ativa").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.HasIndex(x => x.CodigoSkuVariacao).IsUnique().HasDatabaseName("ux_variacoes_produto_sku");
        e.HasIndex(x => new { x.ProdutoId, x.Cor, x.Tamanho }).IsUnique().HasDatabaseName("ux_variacoes_produto_cor_tamanho");
    }
}

public sealed class MovimentacaoEstoqueConfiguracao : IEntityTypeConfiguration<MovimentacaoEstoque>
{
    public void Configure(EntityTypeBuilder<MovimentacaoEstoque> e)
    {
        e.ToTable("estoques_movimentacoes");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.ProdutoId).HasColumnName("produto_id").IsRequired();
        e.Property(x => x.VariacaoProdutoId).HasColumnName("variacao_produto_id");
        e.Property(x => x.QuantidadeDelta).HasColumnName("quantidade_delta").IsRequired();
        e.Property(x => x.EstoqueAnterior).HasColumnName("estoque_anterior").IsRequired();
        e.Property(x => x.EstoqueAtual).HasColumnName("estoque_atual").IsRequired();
        e.Property(x => x.Motivo).HasColumnName("motivo").HasMaxLength(300).IsRequired();
        e.Property(x => x.ReferenciaPedidoId).HasColumnName("referencia_pedido_id");
        e.Property(x => x.UsuarioResponsavelId).HasColumnName("usuario_responsavel_id");
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.HasIndex(x => x.ProdutoId).HasDatabaseName("ix_estoques_movimentacoes_produto_id");
        e.HasOne<Produto>().WithMany().HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Restrict);
    }
}
