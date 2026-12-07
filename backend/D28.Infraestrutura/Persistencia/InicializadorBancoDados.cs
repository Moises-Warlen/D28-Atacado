using D28.Aplicacao.Contratos;
using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace D28.Infraestrutura.Persistencia;

public static class InicializadorBancoDados
{
    public static async Task GarantirDadosBaseAsync(
        D28DbContext contexto,
        IServicoHashSenha servicoHash,
        IConfiguration configuracao,
        bool ambienteDesenvolvimento,
        ILogger? registrador = null,
        CancellationToken cancellationToken = default)
    {
        // 1. Configuração padrão da loja (sempre garantida)
        if (!await contexto.ConfiguracoesLoja.AnyAsync(cancellationToken))
        {
            await contexto.ConfiguracoesLoja.AddAsync(ConfiguracaoLoja.CriarPadrao(), cancellationToken);
        }

        // 2. Perfis de acesso administrativos (RBAC)
        var perfilAdmin = await GarantirPerfilAsync(contexto, "Administrador", PerfilAdministrativo.Administrador,
            "Acesso total à plataforma D28 Atacado.",
            ["dashboard.visualizar", "produtos.gerenciar", "categorias.gerenciar", "clientes.visualizar", "clientes.aprovar", "pedidos.gerenciar", "cupons.gerenciar", "banners.gerenciar", "frete.gerenciar", "configuracoes.editar", "usuarios.gerenciar", "auditoria.visualizar"],
            cancellationToken);

        await GarantirPerfilAsync(contexto, "Gerente", PerfilAdministrativo.Gerente,
            "Gestão comercial, aprovação de clientes, produtos, pedidos e promoções.",
            ["dashboard.visualizar", "produtos.gerenciar", "categorias.gerenciar", "clientes.visualizar", "clientes.aprovar", "pedidos.gerenciar", "cupons.gerenciar", "banners.gerenciar", "frete.gerenciar"],
            cancellationToken);

        await GarantirPerfilAsync(contexto, "Operador", PerfilAdministrativo.Operador,
            "Operação diária de pedidos, separação, rastreamento e consulta de catálogo.",
            ["dashboard.visualizar", "pedidos.gerenciar", "clientes.visualizar"],
            cancellationToken);

        // 3. Usuário Administrador inicial via variáveis de ambiente (nunca hardcoded em produção)
        var emailAdmin = configuracao["AdminInicial:Email"] ?? Environment.GetEnvironmentVariable("D28_ADMIN_INICIAL_EMAIL");
        var senhaAdmin = configuracao["AdminInicial:Senha"] ?? Environment.GetEnvironmentVariable("D28_ADMIN_INICIAL_SENHA");

        if (!string.IsNullOrWhiteSpace(emailAdmin) &&
            !string.IsNullOrWhiteSpace(senhaAdmin) &&
            !await contexto.UsuariosAdministrativos.AnyAsync(u => u.Email == emailAdmin.Trim().ToLowerInvariant(), cancellationToken))
        {
            var admin = new UsuarioAdministrativo(
                "Administrador D28",
                emailAdmin,
                servicoHash.GerarHash(senhaAdmin),
                perfilAdmin.Id,
                PerfilAdministrativo.Administrador);

            await contexto.UsuariosAdministrativos.AddAsync(admin, cancellationToken);
            registrador?.LogInformation("Usuário administrador inicial configurado para {Email}.", admin.Email);
        }

        // 4. Dados demonstrativos de catálogo (somente em desenvolvimento ou quando explicitamente habilitado)
        var semearDemo = ambienteDesenvolvimento ||
            string.Equals(configuracao["SemearDadosDemonstrativos"], "true", StringComparison.OrdinalIgnoreCase);

        if (semearDemo && !await contexto.Categorias.AnyAsync(cancellationToken))
        {
            await SemearCatalogoDemonstrativoAsync(contexto, cancellationToken);
        }

        await contexto.SaveChangesAsync(cancellationToken);
    }

    private static async Task<PerfilAcesso> GarantirPerfilAsync(
        D28DbContext contexto,
        string nome,
        PerfilAdministrativo codigo,
        string descricao,
        IEnumerable<string> permissoes,
        CancellationToken cancellationToken)
    {
        var existente = await contexto.PerfisAcesso.FirstOrDefaultAsync(p => p.Codigo == codigo, cancellationToken);
        if (existente is not null)
            return existente;

        var novo = new PerfilAcesso(nome, codigo, descricao, permissoes);
        await contexto.PerfisAcesso.AddAsync(novo, cancellationToken);
        return novo;
    }

    private static async Task SemearCatalogoDemonstrativoAsync(D28DbContext contexto, CancellationToken cancellationToken)
    {
        var catCamisetas = new Categoria("Camisetas", "Camisetas urbanas e oversized para atacado.", ordemExibicao: 1);
        var catCalcas = new Categoria("Calças", "Calças cargo e streetwear para revenda.", ordemExibicao: 2);
        var catBermudas = new Categoria("Bermudas", "Bermudas urbanas em sarja e moletom.", ordemExibicao: 3);
        var catConjuntos = new Categoria("Conjuntos", "Conjuntos coordenados de alta saída.", ordemExibicao: 4);
        var catMoletons = new Categoria("Moletons", "Moletons canguru e careca gramatura pesada.", ordemExibicao: 5);
        var catJaquetas = new Categoria("Jaquetas", "Jaquetas corta-vento e streetwear.", ordemExibicao: 6);
        var catAcessorios = new Categoria("Acessórios", "Bonés, shoulder bags e complementos D28.", ordemExibicao: 7);

        await contexto.Categorias.AddRangeAsync(
            [catCamisetas, catCalcas, catBermudas, catConjuntos, catMoletons, catJaquetas, catAcessorios],
            cancellationToken);

        var p1 = new Produto(
            "Camiseta Oversized Heavy D28 (Demonstração)",
            "Item demonstrativo de catálogo. Malha algodão fio 30.1 penteado com modelagem oversized urbana.",
            precoAtacado: 49.90m,
            estoque: 0,
            codigoSku: "DEMO-CAM-001",
            categoriaId: catCamisetas.Id,
            ehDemonstrativo: true);
        p1.AtualizarDados(p1.Nome, p1.Descricao, p1.CodigoSku, catCamisetas.Id, 49.90m, null, destaque: true, lancamento: true, maisVendido: true, emOferta: false);
        p1.AdicionarVariacao("Preto", "P", 18, codigoCorHex: "#111111");
        p1.AdicionarVariacao("Preto", "M", 25, codigoCorHex: "#111111");
        p1.AdicionarVariacao("Preto", "G", 20, codigoCorHex: "#111111");
        p1.AdicionarVariacao("Branco", "M", 15, codigoCorHex: "#FFFFFF");
        p1.AdicionarVariacao("Cinza Chumbo", "G", 12, codigoCorHex: "#404040");

        var p2 = new Produto(
            "Calça Cargo Streetwear D28 (Demonstração)",
            "Item demonstrativo de catálogo. Sarja resistente com bolsos laterais funcionais e regulagem na barra.",
            precoAtacado: 89.90m,
            estoque: 0,
            codigoSku: "DEMO-CAL-002",
            categoriaId: catCalcas.Id,
            ehDemonstrativo: true);
        p2.AtualizarDados(p2.Nome, p2.Descricao, p2.CodigoSku, catCalcas.Id, 89.90m, 79.90m, destaque: true, lancamento: true, maisVendido: false, emOferta: true);
        p2.AdicionarVariacao("Preto", "40", 14, codigoCorHex: "#111111");
        p2.AdicionarVariacao("Preto", "42", 16, codigoCorHex: "#111111");
        p2.AdicionarVariacao("Cinza Grafite", "42", 10, codigoCorHex: "#262626");

        var p3 = new Produto(
            "Moletom Canguru Essential D28 (Demonstração)",
            "Item demonstrativo de catálogo. Moletom 3 cabos peluciado, capuz estruturado e acabamento premium.",
            precoAtacado: 99.90m,
            estoque: 0,
            codigoSku: "DEMO-MOL-003",
            categoriaId: catMoletons.Id,
            ehDemonstrativo: true);
        p3.AtualizarDados(p3.Nome, p3.Descricao, p3.CodigoSku, catMoletons.Id, 99.90m, null, destaque: true, lancamento: false, maisVendido: true, emOferta: false);
        p3.AdicionarVariacao("Preto", "M", 12, codigoCorHex: "#111111");
        p3.AdicionarVariacao("Preto", "G", 15, codigoCorHex: "#111111");
        p3.AdicionarVariacao("Cinza Mescla", "GG", 8, codigoCorHex: "#A3A3A3");

        var p4 = new Produto(
            "Conjunto Urban Tactel D28 (Demonstração)",
            "Item demonstrativo de catálogo. Conjunto leve de alta rotatividade no atacado urbano.",
            precoAtacado: 119.90m,
            estoque: 0,
            codigoSku: "DEMO-CNJ-004",
            categoriaId: catConjuntos.Id,
            ehDemonstrativo: true);
        p4.AtualizarDados(p4.Nome, p4.Descricao, p4.CodigoSku, catConjuntos.Id, 119.90m, 109.90m, destaque: true, lancamento: true, maisVendido: true, emOferta: true);
        p4.AdicionarVariacao("Preto", "M", 10, codigoCorHex: "#111111");
        p4.AdicionarVariacao("Preto", "G", 14, codigoCorHex: "#111111");

        await contexto.Produtos.AddRangeAsync([p1, p2, p3, p4], cancellationToken);
    }
}
