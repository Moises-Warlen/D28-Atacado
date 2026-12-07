using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D28.Infraestrutura.Persistencia.Configuracoes;

public sealed class ProdutoConfiguracao : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> construtor)
    {
        construtor.ToTable("produtos");
        construtor.HasKey(x => x.Id);

        construtor.Property(x => x.Id).HasColumnName("id");
        construtor.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(160).IsRequired();
        construtor.Property(x => x.Descricao).HasColumnName("descricao").HasMaxLength(2000).IsRequired();
        construtor.Property(x => x.PrecoAtacado).HasColumnName("preco_atacado").HasPrecision(12, 2).IsRequired();
        construtor.Property(x => x.Estoque).HasColumnName("estoque").IsRequired();
        construtor.Property(x => x.Ativo).HasColumnName("ativo").IsRequired();
        construtor.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        construtor.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        construtor.Ignore(x => x.EventosDominio);

        construtor.HasIndex(x => x.Ativo).HasDatabaseName("ix_produtos_ativo");
    }
}
