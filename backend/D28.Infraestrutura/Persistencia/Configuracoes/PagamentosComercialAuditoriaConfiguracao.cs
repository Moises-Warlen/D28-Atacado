using D28.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D28.Infraestrutura.Persistencia.Configuracoes;

public sealed class PagamentoConfiguracao : IEntityTypeConfiguration<Pagamento>
{
    public void Configure(EntityTypeBuilder<Pagamento> e)
    {
        e.ToTable("pagamentos");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.PedidoId).HasColumnName("pedido_id").IsRequired();
        e.Property(x => x.Metodo).HasColumnName("metodo").IsRequired();
        e.Property(x => x.Status).HasColumnName("status").IsRequired();
        e.Property(x => x.Provedor).HasColumnName("provedor").HasMaxLength(60).IsRequired();
        e.Property(x => x.ReferenciaExterna).HasColumnName("referencia_externa").HasMaxLength(160);
        e.Property(x => x.Valor).HasColumnName("valor").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.CodigoPixCopiaCola).HasColumnName("codigo_pix_copia_cola").HasMaxLength(1000);
        e.Property(x => x.QrCodePixBase64).HasColumnName("qr_code_pix_base64");
        e.Property(x => x.UltimosQuatroDigitosCartao).HasColumnName("ultimos_quatro_digitos_cartao").HasMaxLength(4);
        e.Property(x => x.BandeiraCartao).HasColumnName("bandeira_cartao").HasMaxLength(40);
        e.Property(x => x.Parcelas).HasColumnName("parcelas").IsRequired();
        e.Property(x => x.ExpiraEmUtc).HasColumnName("expira_em_utc");
        e.Property(x => x.PagoEmUtc).HasColumnName("pago_em_utc");
        e.Property(x => x.MotivoRecusa).HasColumnName("motivo_recusa").HasMaxLength(400);
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.PedidoId).HasDatabaseName("ix_pagamentos_pedido_id");
        e.HasIndex(x => x.ReferenciaExterna).IsUnique().HasFilter("referencia_externa IS NOT NULL").HasDatabaseName("ux_pagamentos_referencia_externa");

        e.HasOne<Pedido>().WithMany().HasForeignKey(x => x.PedidoId).OnDelete(DeleteBehavior.Restrict);

        e.HasMany(x => x.Transacoes)
            .WithOne()
            .HasForeignKey(t => t.PagamentoId)
            .OnDelete(DeleteBehavior.Cascade);

        e.Navigation(x => x.Transacoes).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class TransacaoPagamentoConfiguracao : IEntityTypeConfiguration<TransacaoPagamento>
{
    public void Configure(EntityTypeBuilder<TransacaoPagamento> e)
    {
        e.ToTable("transacoes_pagamento");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.PagamentoId).HasColumnName("pagamento_id").IsRequired();
        e.Property(x => x.EventoExternoId).HasColumnName("evento_externo_id").HasMaxLength(160).IsRequired();
        e.Property(x => x.TipoEvento).HasColumnName("tipo_evento").HasMaxLength(80).IsRequired();
        e.Property(x => x.StatusRetornado).HasColumnName("status_retornado").IsRequired();
        e.Property(x => x.PayloadResumido).HasColumnName("payload_resumido").HasMaxLength(4000);
        e.Property(x => x.Sucesso).HasColumnName("sucesso").IsRequired();
        e.Property(x => x.MensagemErro).HasColumnName("mensagem_erro").HasMaxLength(500);
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.HasIndex(x => new { x.PagamentoId, x.EventoExternoId }).IsUnique().HasDatabaseName("ux_transacoes_pagamento_evento_idempotencia");
    }
}

public sealed class CupomConfiguracao : IEntityTypeConfiguration<Cupom>
{
    public void Configure(EntityTypeBuilder<Cupom> e)
    {
        e.ToTable("cupons");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Codigo).HasColumnName("codigo").HasMaxLength(50).IsRequired();
        e.Property(x => x.Descricao).HasColumnName("descricao").HasMaxLength(300).IsRequired();
        e.Property(x => x.TipoDesconto).HasColumnName("tipo_desconto").IsRequired();
        e.Property(x => x.ValorDesconto).HasColumnName("valor_desconto").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.ValorMinimoProdutos).HasColumnName("valor_minimo_produtos").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.LimiteUsosTotal).HasColumnName("limite_usos_total");
        e.Property(x => x.UsosAtuais).HasColumnName("usos_atuais").IsRequired();
        e.Property(x => x.ValidoDeUtc).HasColumnName("valido_de_utc").IsRequired();
        e.Property(x => x.ValidoAteUtc).HasColumnName("valido_ate_utc").IsRequired();
        e.Property(x => x.Ativo).HasColumnName("ativo").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.Codigo).IsUnique().HasDatabaseName("ux_cupons_codigo");
    }
}

public sealed class PromocaoConfiguracao : IEntityTypeConfiguration<Promocao>
{
    public void Configure(EntityTypeBuilder<Promocao> e)
    {
        e.ToTable("promocoes");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(160).IsRequired();
        e.Property(x => x.Descricao).HasColumnName("descricao").HasMaxLength(500).IsRequired();
        e.Property(x => x.TipoDesconto).HasColumnName("tipo_desconto").IsRequired();
        e.Property(x => x.ValorDesconto).HasColumnName("valor_desconto").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.CategoriaId).HasColumnName("categoria_id");
        e.Property(x => x.ValidaDeUtc).HasColumnName("valida_de_utc").IsRequired();
        e.Property(x => x.ValidaAteUtc).HasColumnName("valida_ate_utc").IsRequired();
        e.Property(x => x.Ativa).HasColumnName("ativa").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);

        e.HasOne<Categoria>().WithMany().HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.SetNull);
    }
}

public sealed class RegraFreteConfiguracao : IEntityTypeConfiguration<RegraFrete>
{
    public void Configure(EntityTypeBuilder<RegraFrete> e)
    {
        e.ToTable("fretes_regras");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(140).IsRequired();
        e.Property(x => x.Modalidade).HasColumnName("modalidade").HasMaxLength(80).IsRequired();
        e.Property(x => x.TipoCalculo).HasColumnName("tipo_calculo").IsRequired();
        e.Property(x => x.UfDestino).HasColumnName("uf_destino").HasMaxLength(2);
        e.Property(x => x.CepInicio).HasColumnName("cep_inicio").HasMaxLength(8);
        e.Property(x => x.CepFim).HasColumnName("cep_fim").HasMaxLength(8);
        e.Property(x => x.ValorFixo).HasColumnName("valor_fixo").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.ValorMinimoFreteGratis).HasColumnName("valor_minimo_frete_gratis").HasPrecision(12, 2);
        e.Property(x => x.PrazoEstimadoDias).HasColumnName("prazo_estimado_dias").IsRequired();
        e.Property(x => x.Ordem).HasColumnName("ordem").IsRequired();
        e.Property(x => x.Ativa).HasColumnName("ativa").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);
    }
}

public sealed class RastreamentoEntregaConfiguracao : IEntityTypeConfiguration<RastreamentoEntrega>
{
    public void Configure(EntityTypeBuilder<RastreamentoEntrega> e)
    {
        e.ToTable("rastreamentos_entrega");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.PedidoId).HasColumnName("pedido_id").IsRequired();
        e.Property(x => x.Transportadora).HasColumnName("transportadora").HasMaxLength(120).IsRequired();
        e.Property(x => x.CodigoRastreamento).HasColumnName("codigo_rastreamento").HasMaxLength(120).IsRequired();
        e.Property(x => x.UrlRastreamento).HasColumnName("url_rastreamento").HasMaxLength(500);
        e.Property(x => x.Status).HasColumnName("status").IsRequired();
        e.Property(x => x.PrevisaoEntregaUtc).HasColumnName("previsao_entrega_utc");
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);

        e.HasIndex(x => x.PedidoId).IsUnique().HasDatabaseName("ux_rastreamentos_entrega_pedido_id");
        e.HasIndex(x => x.CodigoRastreamento).HasDatabaseName("ix_rastreamentos_entrega_codigo");

        e.HasOne<Pedido>().WithOne().HasForeignKey<RastreamentoEntrega>(x => x.PedidoId).OnDelete(DeleteBehavior.Restrict);

        e.HasMany(x => x.Eventos)
            .WithOne()
            .HasForeignKey(ev => ev.RastreamentoEntregaId)
            .OnDelete(DeleteBehavior.Cascade);

        e.Navigation(x => x.Eventos).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class EventoRastreamentoConfiguracao : IEntityTypeConfiguration<EventoRastreamento>
{
    public void Configure(EntityTypeBuilder<EventoRastreamento> e)
    {
        e.ToTable("eventos_rastreamento");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.RastreamentoEntregaId).HasColumnName("rastreamento_entrega_id").IsRequired();
        e.Property(x => x.Descricao).HasColumnName("descricao").HasMaxLength(400).IsRequired();
        e.Property(x => x.Local).HasColumnName("local").HasMaxLength(180);
        e.Property(x => x.OcorridoEmUtc).HasColumnName("ocorrido_em_utc").IsRequired();
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
    }
}

public sealed class BannerConfiguracao : IEntityTypeConfiguration<Banner>
{
    public void Configure(EntityTypeBuilder<Banner> e)
    {
        e.ToTable("banners");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Titulo).HasColumnName("titulo").HasMaxLength(160).IsRequired();
        e.Property(x => x.Subtitulo).HasColumnName("subtitulo").HasMaxLength(300);
        e.Property(x => x.TextoBotao).HasColumnName("texto_botao").HasMaxLength(60);
        e.Property(x => x.LinkDestino).HasColumnName("link_destino").HasMaxLength(400);
        e.Property(x => x.ImagemDesktopUrl).HasColumnName("imagem_desktop_url").HasMaxLength(600).IsRequired();
        e.Property(x => x.ImagemMobileUrl).HasColumnName("imagem_mobile_url").HasMaxLength(600);
        e.Property(x => x.Ordem).HasColumnName("ordem").IsRequired();
        e.Property(x => x.Ativo).HasColumnName("ativo").IsRequired();
        e.Property(x => x.ValidoDeUtc).HasColumnName("valido_de_utc");
        e.Property(x => x.ValidoAteUtc).HasColumnName("valido_ate_utc");
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);
    }
}

public sealed class ConfiguracaoLojaConfiguracao : IEntityTypeConfiguration<ConfiguracaoLoja>
{
    public void Configure(EntityTypeBuilder<ConfiguracaoLoja> e)
    {
        e.ToTable("configuracoes_loja");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.NomeLoja).HasColumnName("nome_loja").HasMaxLength(140).IsRequired();
        e.Property(x => x.CnpjLoja).HasColumnName("cnpj_loja").HasMaxLength(20);
        e.Property(x => x.EmailContato).HasColumnName("email_contato").HasMaxLength(200);
        e.Property(x => x.TelefoneContato).HasColumnName("telefone_contato").HasMaxLength(30);
        e.Property(x => x.WhatsAppContato).HasColumnName("whatsapp_contato").HasMaxLength(30);
        e.Property(x => x.InstagramUrl).HasColumnName("instagram_url").HasMaxLength(250);
        e.Property(x => x.PedidoMinimoAtacado).HasColumnName("pedido_minimo_atacado").HasPrecision(12, 2).IsRequired();
        e.Property(x => x.ExigirAprovacaoClienteParaPrecos).HasColumnName("exigir_aprovacao_cliente_para_precos").IsRequired();
        e.Property(x => x.PermitirCadastroPf).HasColumnName("permitir_cadastro_pf").IsRequired();
        e.Property(x => x.PermitirCadastroPj).HasColumnName("permitir_cadastro_pj").IsRequired();
        e.Property(x => x.DocumentoExigidoPf).HasColumnName("documento_exigido_pf").IsRequired();
        e.Property(x => x.DocumentoExigidoPj).HasColumnName("documento_exigido_pj").IsRequired();
        e.Property(x => x.ProvedorPagamentoAtivo).HasColumnName("provedor_pagamento_ativo").HasMaxLength(60).IsRequired();
        e.Property(x => x.PoliticaPrivacidadeTexto).HasColumnName("politica_privacidade_texto");
        e.Property(x => x.TermosUsoTexto).HasColumnName("termos_uso_texto");
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        e.Ignore(x => x.EventosDominio);
    }
}

public sealed class LogAuditoriaConfiguracao : IEntityTypeConfiguration<LogAuditoria>
{
    public void Configure(EntityTypeBuilder<LogAuditoria> e)
    {
        e.ToTable("logs_auditoria");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        e.Property(x => x.TipoUsuario).HasColumnName("tipo_usuario").HasMaxLength(40).IsRequired();
        e.Property(x => x.Acao).HasColumnName("acao").HasMaxLength(120).IsRequired();
        e.Property(x => x.Entidade).HasColumnName("entidade").HasMaxLength(100).IsRequired();
        e.Property(x => x.EntidadeId).HasColumnName("entidade_id").HasMaxLength(80);
        e.Property(x => x.Detalhes).HasColumnName("detalhes").HasMaxLength(4000);
        e.Property(x => x.EnderecoIp).HasColumnName("endereco_ip").HasMaxLength(64);
        e.Property(x => x.CorrelacaoId).HasColumnName("correlacao_id").HasMaxLength(80);
        e.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        e.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");

        e.HasIndex(x => x.CriadoEmUtc).HasDatabaseName("ix_logs_auditoria_criado_em_utc");
        e.HasIndex(x => new { x.Entidade, x.EntidadeId }).HasDatabaseName("ix_logs_auditoria_entidade");
    }
}
