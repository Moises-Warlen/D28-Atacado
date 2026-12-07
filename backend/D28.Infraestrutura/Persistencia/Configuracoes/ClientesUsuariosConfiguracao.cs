using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D28.Infraestrutura.Persistencia.Configuracoes;

public sealed class ClienteConfiguracao : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> e)
    {
        e.ToTable("clientes");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.NomeCompleto).HasColumnName("nome_completo").HasMaxLength(180).IsRequired();
        e.Property(x => x.TipoPessoa).HasColumnName("tipo_pessoa").IsRequired();
        e.Property(x => x.Documento).HasColumnName("documento").HasMaxLength(20);
        e.Property(x => x.Email).HasColumnName("email").HasMaxLength(200).IsRequired();
        e.Property(x => x.Telefone).HasColumnName("telefone").HasMaxLength(20).IsRequired();
        e.Property(x => x.WhatsApp).HasColumnName("whatsapp").HasMaxLength(20).IsRequired();
        e.Property(x => x.SenhaHash).HasColumnName("senha_hash").HasMaxLength(256).IsRequired();
        e.Property(x => x.Status).HasColumnName("status").IsRequired();
        e.Property(x => x.MotivoStatus).HasColumnName("motivo_status").HasMaxLength(500);
        e.Property(x => x.AprovadoEmUtc).HasColumnName("aprovado_em_utc");
        e.Property(x => x.AprovadoPorUsuarioId).HasColumnName("aprovado_por_usuario_id");
        e.Property(x => x.TokenRecuperacaoSenhaHash).HasColumnName("token_recuperacao_senha_hash").HasMaxLength(256);
        e.Property(x => x.TokenRecuperacaoExpiraEmUtc).HasColumnName("token_recuperacao_expira_em_utc");
        e.Property(x => x.ConsentimentoLgpdEmUtc).HasColumnName("consentimento_lgpd_em_utc").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.Email).IsUnique().HasDatabaseName("ux_clientes_email");
        e.HasIndex(x => x.Documento).IsUnique().HasFilter("documento IS NOT NULL").HasDatabaseName("ux_clientes_documento");
        e.HasIndex(x => x.Status).HasDatabaseName("ix_clientes_status");

        e.HasMany(x => x.Enderecos)
            .WithOne()
            .HasForeignKey(end => end.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        e.Navigation(x => x.Enderecos).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class EnderecoClienteConfiguracao : IEntityTypeConfiguration<EnderecoCliente>
{
    public void Configure(EntityTypeBuilder<EnderecoCliente> e)
    {
        e.ToTable("enderecos_cliente");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.ClienteId).HasColumnName("cliente_id").IsRequired();
        e.Property(x => x.Rotulo).HasColumnName("rotulo").HasMaxLength(60).IsRequired();
        e.Property(x => x.Destinatario).HasColumnName("destinatario").HasMaxLength(160).IsRequired();
        e.Property(x => x.Cep).HasColumnName("cep").HasMaxLength(8).IsRequired();
        e.Property(x => x.Logradouro).HasColumnName("logradouro").HasMaxLength(200).IsRequired();
        e.Property(x => x.Numero).HasColumnName("numero").HasMaxLength(20).IsRequired();
        e.Property(x => x.Complemento).HasColumnName("complemento").HasMaxLength(120);
        e.Property(x => x.Bairro).HasColumnName("bairro").HasMaxLength(120).IsRequired();
        e.Property(x => x.Cidade).HasColumnName("cidade").HasMaxLength(120).IsRequired();
        e.Property(x => x.Estado).HasColumnName("estado").HasMaxLength(2).IsRequired();
        e.Property(x => x.Principal).HasColumnName("principal").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.HasIndex(x => x.ClienteId).HasDatabaseName("ix_enderecos_cliente_cliente_id");
    }
}

public sealed class PerfilAcessoConfiguracao : IEntityTypeConfiguration<PerfilAcesso>
{
    public void Configure(EntityTypeBuilder<PerfilAcesso> e)
    {
        e.ToTable("perfis_acesso");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(80).IsRequired();
        e.Property(x => x.Codigo).HasColumnName("codigo").IsRequired();
        e.Property(x => x.Descricao).HasColumnName("descricao").HasMaxLength(300).IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.Codigo).IsUnique().HasDatabaseName("ux_perfis_acesso_codigo");

        e.HasMany(x => x.Permissoes)
            .WithOne()
            .HasForeignKey(p => p.PerfilAcessoId)
            .OnDelete(DeleteBehavior.Cascade);

        e.Navigation(x => x.Permissoes).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class PermissaoPerfilConfiguracao : IEntityTypeConfiguration<PermissaoPerfil>
{
    public void Configure(EntityTypeBuilder<PermissaoPerfil> e)
    {
        e.ToTable("permissoes_perfil");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.PerfilAcessoId).HasColumnName("perfil_acesso_id").IsRequired();
        e.Property(x => x.ChavePermissao).HasColumnName("chave_permissao").HasMaxLength(100).IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.HasIndex(x => new { x.PerfilAcessoId, x.ChavePermissao }).IsUnique().HasDatabaseName("ux_permissoes_perfil_chave");
    }
}

public sealed class UsuarioAdministrativoConfiguracao : IEntityTypeConfiguration<UsuarioAdministrativo>
{
    public void Configure(EntityTypeBuilder<UsuarioAdministrativo> e)
    {
        e.ToTable("usuarios_administrativos");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.NomeCompleto).HasColumnName("nome_completo").HasMaxLength(180).IsRequired();
        e.Property(x => x.Email).HasColumnName("email").HasMaxLength(200).IsRequired();
        e.Property(x => x.SenhaHash).HasColumnName("senha_hash").HasMaxLength(256).IsRequired();
        e.Property(x => x.PerfilAcessoId).HasColumnName("perfil_acesso_id").IsRequired();
        e.Property(x => x.Perfil).HasColumnName("perfil").IsRequired();
        e.Property(x => x.Ativo).HasColumnName("ativo").IsRequired();
        e.Property(x => x.UltimoAcessoEmUtc).HasColumnName("ultimo_acesso_em_utc");
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.Email).IsUnique().HasDatabaseName("ux_usuarios_administrativos_email");
        e.HasOne<PerfilAcesso>().WithMany().HasForeignKey(x => x.PerfilAcessoId).OnDelete(DeleteBehavior.Restrict);
    }
}
