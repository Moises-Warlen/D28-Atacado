using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace D28.Infraestrutura.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class EstruturaInicialD28Atacado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "banners",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    titulo = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    subtitulo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    texto_botao = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    link_destino = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    imagem_desktop_url = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                    imagem_mobile_url = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: true),
                    ordem = table.Column<int>(type: "integer", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    valido_de_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    valido_ate_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_banners", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    descricao = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                    categoria_pai_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ordem_exibicao = table.Column<int>(type: "integer", nullable: false),
                    ativa = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.id);
                    table.ForeignKey(
                        name: "FK_categorias_categorias_categoria_pai_id",
                        column: x => x.categoria_pai_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome_completo = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    tipo_pessoa = table.Column<int>(type: "integer", nullable: false),
                    documento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    whatsapp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    senha_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    motivo_status = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    aprovado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    aprovado_por_usuario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    token_recuperacao_senha_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    token_recuperacao_expira_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    consentimento_lgpd_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "configuracoes_loja",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome_loja = table.Column<string>(type: "character varying(140)", maxLength: 140, nullable: false),
                    cnpj_loja = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email_contato = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    telefone_contato = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    whatsapp_contato = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    instagram_url = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    pedido_minimo_atacado = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    exigir_aprovacao_cliente_para_precos = table.Column<bool>(type: "boolean", nullable: false),
                    permitir_cadastro_pf = table.Column<bool>(type: "boolean", nullable: false),
                    permitir_cadastro_pj = table.Column<bool>(type: "boolean", nullable: false),
                    documento_exigido_pf = table.Column<int>(type: "integer", nullable: false),
                    documento_exigido_pj = table.Column<int>(type: "integer", nullable: false),
                    provedor_pagamento_ativo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    politica_privacidade_texto = table.Column<string>(type: "text", nullable: true),
                    termos_uso_texto = table.Column<string>(type: "text", nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuracoes_loja", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cupons",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    descricao = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    tipo_desconto = table.Column<int>(type: "integer", nullable: false),
                    valor_desconto = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    valor_minimo_produtos = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    limite_usos_total = table.Column<int>(type: "integer", nullable: true),
                    usos_atuais = table.Column<int>(type: "integer", nullable: false),
                    valido_de_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    valido_ate_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cupons", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fretes_regras",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(140)", maxLength: 140, nullable: false),
                    modalidade = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    tipo_calculo = table.Column<int>(type: "integer", nullable: false),
                    uf_destino = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    cep_inicio = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    cep_fim = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    valor_fixo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    valor_minimo_frete_gratis = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    prazo_estimado_dias = table.Column<int>(type: "integer", nullable: false),
                    ordem = table.Column<int>(type: "integer", nullable: false),
                    ativa = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fretes_regras", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "logs_auditoria",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tipo_usuario = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    acao = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    entidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    entidade_id = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    detalhes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    endereco_ip = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    correlacao_id = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_logs_auditoria", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "perfis_acesso",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    descricao = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_perfis_acesso", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "produtos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    slug = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    descricao = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    codigo_sku = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    categoria_id = table.Column<Guid>(type: "uuid", nullable: true),
                    preco_atacado = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    preco_promocional = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    estoque = table.Column<int>(type: "integer", nullable: false),
                    estoque_minimo_alerta = table.Column<int>(type: "integer", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    destaque = table.Column<bool>(type: "boolean", nullable: false),
                    lancamento = table.Column<bool>(type: "boolean", nullable: false),
                    mais_vendido = table.Column<bool>(type: "boolean", nullable: false),
                    em_oferta = table.Column<bool>(type: "boolean", nullable: false),
                    eh_demonstrativo = table.Column<bool>(type: "boolean", nullable: false),
                    peso_gramas = table.Column<int>(type: "integer", nullable: false),
                    altura_cm = table.Column<int>(type: "integer", nullable: false),
                    largura_cm = table.Column<int>(type: "integer", nullable: false),
                    comprimento_cm = table.Column<int>(type: "integer", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_produtos", x => x.id);
                    table.ForeignKey(
                        name: "FK_produtos_categorias_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "promocoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    tipo_desconto = table.Column<int>(type: "integer", nullable: false),
                    valor_desconto = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    categoria_id = table.Column<Guid>(type: "uuid", nullable: true),
                    valida_de_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    valida_ate_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ativa = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_promocoes", x => x.id);
                    table.ForeignKey(
                        name: "FK_promocoes_categorias_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "carrinhos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cliente_id = table.Column<Guid>(type: "uuid", nullable: true),
                    chave_sessao = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    cupom_codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_carrinhos", x => x.id);
                    table.ForeignKey(
                        name: "FK_carrinhos_clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "enderecos_cliente",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cliente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rotulo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    destinatario = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    cep = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    logradouro = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    numero = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    complemento = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    bairro = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    cidade = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    estado = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    principal = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enderecos_cliente", x => x.id);
                    table.ForeignKey(
                        name: "FK_enderecos_cliente_clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pedidos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    numero_pedido = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    cliente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    valor_minimo_aplicado = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    valor_subtotal_produtos = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    valor_desconto = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    valor_frete = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    valor_total = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    cupom_codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    modalidade_frete = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    prazo_entrega_dias = table.Column<int>(type: "integer", nullable: true),
                    endereco_entrega_json = table.Column<string>(type: "jsonb", nullable: false),
                    observacoes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pedidos", x => x.id);
                    table.ForeignKey(
                        name: "FK_pedidos_clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "permissoes_perfil",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    perfil_acesso_id = table.Column<Guid>(type: "uuid", nullable: false),
                    chave_permissao = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permissoes_perfil", x => x.id);
                    table.ForeignKey(
                        name: "FK_permissoes_perfil_perfis_acesso_perfil_acesso_id",
                        column: x => x.perfil_acesso_id,
                        principalTable: "perfis_acesso",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuarios_administrativos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome_completo = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    senha_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    perfil_acesso_id = table.Column<Guid>(type: "uuid", nullable: false),
                    perfil = table.Column<int>(type: "integer", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    ultimo_acesso_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios_administrativos", x => x.id);
                    table.ForeignKey(
                        name: "FK_usuarios_administrativos_perfis_acesso_perfil_acesso_id",
                        column: x => x.perfil_acesso_id,
                        principalTable: "perfis_acesso",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "estoques_movimentacoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    variacao_produto_id = table.Column<Guid>(type: "uuid", nullable: true),
                    quantidade_delta = table.Column<int>(type: "integer", nullable: false),
                    estoque_anterior = table.Column<int>(type: "integer", nullable: false),
                    estoque_atual = table.Column<int>(type: "integer", nullable: false),
                    motivo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    referencia_pedido_id = table.Column<Guid>(type: "uuid", nullable: true),
                    usuario_responsavel_id = table.Column<Guid>(type: "uuid", nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estoques_movimentacoes", x => x.id);
                    table.ForeignKey(
                        name: "FK_estoques_movimentacoes_produtos_produto_id",
                        column: x => x.produto_id,
                        principalTable: "produtos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "imagens_produto",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    url = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                    texto_alternativo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ordem = table.Column<int>(type: "integer", nullable: false),
                    principal = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imagens_produto", x => x.id);
                    table.ForeignKey(
                        name: "FK_imagens_produto_produtos_produto_id",
                        column: x => x.produto_id,
                        principalTable: "produtos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "variacoes_produto",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo_sku_variacao = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: false),
                    cor = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    codigo_cor_hex = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    tamanho = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    preco_adicional = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    estoque = table.Column<int>(type: "integer", nullable: false),
                    estoque_minimo_alerta = table.Column<int>(type: "integer", nullable: false),
                    ativa = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_variacoes_produto", x => x.id);
                    table.ForeignKey(
                        name: "FK_variacoes_produto_produtos_produto_id",
                        column: x => x.produto_id,
                        principalTable: "produtos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "itens_carrinho",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    carrinho_id = table.Column<Guid>(type: "uuid", nullable: false),
                    produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    variacao_produto_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nome_produto = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    cor = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    tamanho = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: true),
                    imagem_url = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: true),
                    preco_unitario = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    quantidade = table.Column<int>(type: "integer", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_itens_carrinho", x => x.id);
                    table.ForeignKey(
                        name: "FK_itens_carrinho_carrinhos_carrinho_id",
                        column: x => x.carrinho_id,
                        principalTable: "carrinhos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_itens_carrinho_produtos_produto_id",
                        column: x => x.produto_id,
                        principalTable: "produtos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "historico_status_pedido",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pedido_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_anterior = table.Column<int>(type: "integer", nullable: false),
                    status_novo = table.Column<int>(type: "integer", nullable: false),
                    observacao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    responsavel = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_historico_status_pedido", x => x.id);
                    table.ForeignKey(
                        name: "FK_historico_status_pedido_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedidos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "itens_pedido",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pedido_id = table.Column<Guid>(type: "uuid", nullable: false),
                    produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    variacao_produto_id = table.Column<Guid>(type: "uuid", nullable: true),
                    codigo_sku = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: false),
                    nome_produto = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    cor = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    tamanho = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: true),
                    preco_unitario = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    quantidade = table.Column<int>(type: "integer", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_itens_pedido", x => x.id);
                    table.ForeignKey(
                        name: "FK_itens_pedido_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedidos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_itens_pedido_produtos_produto_id",
                        column: x => x.produto_id,
                        principalTable: "produtos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pagamentos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pedido_id = table.Column<Guid>(type: "uuid", nullable: false),
                    metodo = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    provedor = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    referencia_externa = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    valor = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    codigo_pix_copia_cola = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    qr_code_pix_base64 = table.Column<string>(type: "text", nullable: true),
                    ultimos_quatro_digitos_cartao = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    bandeira_cartao = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    parcelas = table.Column<int>(type: "integer", nullable: false),
                    expira_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    pago_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    motivo_recusa = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pagamentos", x => x.id);
                    table.ForeignKey(
                        name: "FK_pagamentos_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedidos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "rastreamentos_entrega",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pedido_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transportadora = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    codigo_rastreamento = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    url_rastreamento = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    previsao_entrega_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rastreamentos_entrega", x => x.id);
                    table.ForeignKey(
                        name: "FK_rastreamentos_entrega_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedidos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "transacoes_pagamento",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pagamento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    evento_externo_id = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    tipo_evento = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    status_retornado = table.Column<int>(type: "integer", nullable: false),
                    payload_resumido = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    sucesso = table.Column<bool>(type: "boolean", nullable: false),
                    mensagem_erro = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transacoes_pagamento", x => x.id);
                    table.ForeignKey(
                        name: "FK_transacoes_pagamento_pagamentos_pagamento_id",
                        column: x => x.pagamento_id,
                        principalTable: "pagamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "eventos_rastreamento",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    rastreamento_entrega_id = table.Column<Guid>(type: "uuid", nullable: false),
                    descricao = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    local = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: true),
                    ocorrido_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    criado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eventos_rastreamento", x => x.id);
                    table.ForeignKey(
                        name: "FK_eventos_rastreamento_rastreamentos_entrega_rastreamento_ent~",
                        column: x => x.rastreamento_entrega_id,
                        principalTable: "rastreamentos_entrega",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_carrinhos_cliente_id",
                table: "carrinhos",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ux_carrinhos_chave_sessao",
                table: "carrinhos",
                column: "chave_sessao",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_categorias_categoria_pai_id",
                table: "categorias",
                column: "categoria_pai_id");

            migrationBuilder.CreateIndex(
                name: "ux_categorias_slug",
                table: "categorias",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clientes_status",
                table: "clientes",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ux_clientes_documento",
                table: "clientes",
                column: "documento",
                unique: true,
                filter: "documento IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_clientes_email",
                table: "clientes",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_cupons_codigo",
                table: "cupons",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_enderecos_cliente_cliente_id",
                table: "enderecos_cliente",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_estoques_movimentacoes_produto_id",
                table: "estoques_movimentacoes",
                column: "produto_id");

            migrationBuilder.CreateIndex(
                name: "IX_eventos_rastreamento_rastreamento_entrega_id",
                table: "eventos_rastreamento",
                column: "rastreamento_entrega_id");

            migrationBuilder.CreateIndex(
                name: "ix_historico_status_pedido_pedido_id",
                table: "historico_status_pedido",
                column: "pedido_id");

            migrationBuilder.CreateIndex(
                name: "ix_imagens_produto_produto_id",
                table: "imagens_produto",
                column: "produto_id");

            migrationBuilder.CreateIndex(
                name: "ix_itens_carrinho_carrinho_id",
                table: "itens_carrinho",
                column: "carrinho_id");

            migrationBuilder.CreateIndex(
                name: "IX_itens_carrinho_produto_id",
                table: "itens_carrinho",
                column: "produto_id");

            migrationBuilder.CreateIndex(
                name: "ix_itens_pedido_pedido_id",
                table: "itens_pedido",
                column: "pedido_id");

            migrationBuilder.CreateIndex(
                name: "IX_itens_pedido_produto_id",
                table: "itens_pedido",
                column: "produto_id");

            migrationBuilder.CreateIndex(
                name: "ix_logs_auditoria_criado_em_utc",
                table: "logs_auditoria",
                column: "criado_em_utc");

            migrationBuilder.CreateIndex(
                name: "ix_logs_auditoria_entidade",
                table: "logs_auditoria",
                columns: new[] { "entidade", "entidade_id" });

            migrationBuilder.CreateIndex(
                name: "ix_pagamentos_pedido_id",
                table: "pagamentos",
                column: "pedido_id");

            migrationBuilder.CreateIndex(
                name: "ux_pagamentos_referencia_externa",
                table: "pagamentos",
                column: "referencia_externa",
                unique: true,
                filter: "referencia_externa IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_cliente_id",
                table: "pedidos",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_criado_em_utc",
                table: "pedidos",
                column: "criado_em_utc");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_status",
                table: "pedidos",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ux_pedidos_numero_pedido",
                table: "pedidos",
                column: "numero_pedido",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_perfis_acesso_codigo",
                table: "perfis_acesso",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_permissoes_perfil_chave",
                table: "permissoes_perfil",
                columns: new[] { "perfil_acesso_id", "chave_permissao" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_produtos_ativo",
                table: "produtos",
                column: "ativo");

            migrationBuilder.CreateIndex(
                name: "ix_produtos_categoria_id",
                table: "produtos",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "ux_produtos_codigo_sku",
                table: "produtos",
                column: "codigo_sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_produtos_slug",
                table: "produtos",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_promocoes_categoria_id",
                table: "promocoes",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "ix_rastreamentos_entrega_codigo",
                table: "rastreamentos_entrega",
                column: "codigo_rastreamento");

            migrationBuilder.CreateIndex(
                name: "ux_rastreamentos_entrega_pedido_id",
                table: "rastreamentos_entrega",
                column: "pedido_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_transacoes_pagamento_evento_idempotencia",
                table: "transacoes_pagamento",
                columns: new[] { "pagamento_id", "evento_externo_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_administrativos_perfil_acesso_id",
                table: "usuarios_administrativos",
                column: "perfil_acesso_id");

            migrationBuilder.CreateIndex(
                name: "ux_usuarios_administrativos_email",
                table: "usuarios_administrativos",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_variacoes_produto_cor_tamanho",
                table: "variacoes_produto",
                columns: new[] { "produto_id", "cor", "tamanho" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_variacoes_produto_sku",
                table: "variacoes_produto",
                column: "codigo_sku_variacao",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "banners");

            migrationBuilder.DropTable(
                name: "configuracoes_loja");

            migrationBuilder.DropTable(
                name: "cupons");

            migrationBuilder.DropTable(
                name: "enderecos_cliente");

            migrationBuilder.DropTable(
                name: "estoques_movimentacoes");

            migrationBuilder.DropTable(
                name: "eventos_rastreamento");

            migrationBuilder.DropTable(
                name: "fretes_regras");

            migrationBuilder.DropTable(
                name: "historico_status_pedido");

            migrationBuilder.DropTable(
                name: "imagens_produto");

            migrationBuilder.DropTable(
                name: "itens_carrinho");

            migrationBuilder.DropTable(
                name: "itens_pedido");

            migrationBuilder.DropTable(
                name: "logs_auditoria");

            migrationBuilder.DropTable(
                name: "permissoes_perfil");

            migrationBuilder.DropTable(
                name: "promocoes");

            migrationBuilder.DropTable(
                name: "transacoes_pagamento");

            migrationBuilder.DropTable(
                name: "usuarios_administrativos");

            migrationBuilder.DropTable(
                name: "variacoes_produto");

            migrationBuilder.DropTable(
                name: "rastreamentos_entrega");

            migrationBuilder.DropTable(
                name: "carrinhos");

            migrationBuilder.DropTable(
                name: "pagamentos");

            migrationBuilder.DropTable(
                name: "perfis_acesso");

            migrationBuilder.DropTable(
                name: "produtos");

            migrationBuilder.DropTable(
                name: "pedidos");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "clientes");
        }
    }
}
