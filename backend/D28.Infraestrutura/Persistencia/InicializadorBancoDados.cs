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
        // 1. Configuração padrão da loja (DZ8 Atacado — cadastro aberto sem aprovação obrigatória por padrão)
        var configExistente = await contexto.ConfiguracoesLoja.FirstOrDefaultAsync(cancellationToken);
        if (configExistente is null)
        {
            await contexto.ConfiguracoesLoja.AddAsync(ConfiguracaoLoja.CriarPadrao(), cancellationToken);
        }
        else
        {
            if (string.Equals(configExistente.NomeLoja, "D28 Atacado", StringComparison.OrdinalIgnoreCase))
            {
                configExistente.AtualizarInformacoesInstitucionais(
                    "DZ8 Atacado",
                    configExistente.CnpjLoja,
                    configExistente.EmailContato,
                    configExistente.TelefoneContato,
                    configExistente.WhatsAppContato,
                    configExistente.InstagramUrl);
            }

            var exigirAprovacaoConfig = configuracao["RegrasComerciais:ExigirAprovacaoClienteParaPrecos"];
            var semClientesAinda = !await contexto.Clientes.AnyAsync(cancellationToken);
            if (semClientesAinda &&
                configExistente.ExigirAprovacaoClienteParaPrecos &&
                !string.Equals(exigirAprovacaoConfig, "true", StringComparison.OrdinalIgnoreCase))
            {
                configExistente.AtualizarPoliticaCadastro(
                    exigirAprovacaoClienteParaPrecos: false,
                    configExistente.PermitirCadastroPf,
                    configExistente.PermitirCadastroPj,
                    configExistente.DocumentoExigidoPf,
                    configExistente.DocumentoExigidoPj);
            }
        }

        // 2. Perfis de acesso administrativos (RBAC)
        var perfilAdmin = await GarantirPerfilAsync(contexto, "Administrador", PerfilAdministrativo.Administrador,
            "Acesso total à plataforma DZ8 Atacado.",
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

        // 3. Usuário Administrador inicial via variáveis de ambiente (nunca hardcoded no código)
        var emailBruto = configuracao["AdminInicial:Email"]
            ?? configuracao["DZ8_ADMIN_INICIAL_EMAIL"]
            ?? configuracao["D28_ADMIN_INICIAL_EMAIL"]
            ?? Environment.GetEnvironmentVariable("DZ8_ADMIN_INICIAL_EMAIL")
            ?? Environment.GetEnvironmentVariable("D28_ADMIN_INICIAL_EMAIL");

        var senhaBruta = configuracao["AdminInicial:Senha"]
            ?? configuracao["DZ8_ADMIN_INICIAL_SENHA"]
            ?? configuracao["D28_ADMIN_INICIAL_SENHA"]
            ?? Environment.GetEnvironmentVariable("DZ8_ADMIN_INICIAL_SENHA")
            ?? Environment.GetEnvironmentVariable("D28_ADMIN_INICIAL_SENHA");

        var emailAdmin = ExtrairPrimeiroTokenLimpo(emailBruto)?.ToLowerInvariant();
        var senhaAdmin = ExtrairPrimeiroTokenLimpo(senhaBruta);

        if (!string.IsNullOrWhiteSpace(emailAdmin) && !string.IsNullOrWhiteSpace(senhaAdmin))
        {
            var adminExistente = await contexto.UsuariosAdministrativos
                .FirstOrDefaultAsync(u => u.Email == emailAdmin, cancellationToken);

            if (adminExistente is null)
            {
                var admin = new UsuarioAdministrativo(
                    "Administrador DZ8",
                    emailAdmin,
                    servicoHash.GerarHash(senhaAdmin),
                    perfilAdmin.Id,
                    PerfilAdministrativo.Administrador);

                await contexto.UsuariosAdministrativos.AddAsync(admin, cancellationToken);
                registrador?.LogInformation("Usuário administrador inicial criado para {Email}.", admin.Email);
            }
            else if (!servicoHash.Verificar(senhaAdmin, adminExistente.SenhaHash))
            {
                adminExistente.AtualizarSenhaHash(servicoHash.GerarHash(senhaAdmin));
                registrador?.LogInformation("Senha do administrador inicial sincronizada para {Email}.", adminExistente.Email);
            }
        }

        // 4. Catálogo demonstrativo completo DZ8 (sempre marcado com EhDemonstrativo = true)
        var semearDemo = ambienteDesenvolvimento ||
            string.Equals(configuracao["SemearDadosDemonstrativos"], "true", StringComparison.OrdinalIgnoreCase);

        if (semearDemo)
        {
            await GarantirCatalogoDemonstrativoCompletoAsync(contexto, cancellationToken);
        }

        await contexto.SaveChangesAsync(cancellationToken);
    }

    private static string? ExtrairPrimeiroTokenLimpo(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        var limpo = valor.Trim().Trim('"', '\'');
        var indiceEspaco = limpo.IndexOfAny([' ', '\t', '\r', '\n']);
        return indiceEspaco > 0 ? limpo[..indiceEspaco].Trim() : limpo;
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

    private static async Task<Categoria> GarantirCategoriaAsync(
        D28DbContext contexto,
        string nome,
        string descricao,
        int ordem,
        CancellationToken cancellationToken)
    {
        var slug = new Dominio.ObjetosDeValor.Slug(nome).Valor;
        var existente = await contexto.Categorias.FirstOrDefaultAsync(c => c.Slug == slug, cancellationToken);
        if (existente is not null)
            return existente;

        var nova = new Categoria(nome, descricao, ordemExibicao: ordem);
        await contexto.Categorias.AddAsync(nova, cancellationToken);
        return nova;
    }

    private static async Task GarantirProdutoDemoAsync(
        D28DbContext contexto,
        string sku,
        string nome,
        string descricao,
        Guid categoriaId,
        decimal precoAtacado,
        decimal? precoPromocional,
        bool destaque,
        bool lancamento,
        bool maisVendido,
        bool emOferta,
        (string Cor, string Hex, string[] Tamanhos, int EstoqueCada)[] grade,
        CancellationToken cancellationToken)
    {
        if (await contexto.Produtos.AnyAsync(p => p.CodigoSku == sku, cancellationToken))
            return;

        var produto = new Produto(nome, descricao, precoAtacado, 0, sku, categoriaId, ehDemonstrativo: true);
        produto.AtualizarDados(nome, descricao, sku, categoriaId, precoAtacado, precoPromocional, destaque, lancamento, maisVendido, emOferta);
        produto.AdicionarImagem(ResolverFotoDemonstrativa(sku, nome), nome, ordem: 0, principal: true);

        foreach (var (cor, hex, tamanhos, estoque) in grade)
        {
            foreach (var tam in tamanhos)
                produto.AdicionarVariacao(cor, tam, estoque, codigoCorHex: hex);
        }

        await contexto.Produtos.AddAsync(produto, cancellationToken);
    }

    private static async Task GarantirCatalogoDemonstrativoCompletoAsync(D28DbContext contexto, CancellationToken cancellationToken)
    {
        var catCamisetas = await GarantirCategoriaAsync(contexto, "Camisetas", "Camisetas tradicionais, oversized, dry fit e manga longa.", 1, cancellationToken);
        var catOversized = await GarantirCategoriaAsync(contexto, "Oversized", "Modelagem oversized streetwear para revenda no atacado.", 2, cancellationToken);
        var catFeminino = await GarantirCategoriaAsync(contexto, "Feminino", "Baby look e cropped oversized feminino atacado.", 3, cancellationToken);
        var catPlusSize = await GarantirCategoriaAsync(contexto, "Plus Size", "Grade completa do G1 ao G5 no atacado.", 4, cancellationToken);
        var catMoletons = await GarantirCategoriaAsync(contexto, "Moletons", "Moletons canguru e streetwear flanelados.", 5, cancellationToken);
        var catShorts = await GarantirCategoriaAsync(contexto, "Shorts e Bermudas", "Shorts tactel, linho e bermudas urbanas.", 6, cancellationToken);
        var catInfantil = await GarantirCategoriaAsync(contexto, "Infantil", "Linha infantil básica para atacado.", 7, cancellationToken);
        var catAcessorios = await GarantirCategoriaAsync(contexto, "Acessórios", "Bonés, carteiras, cintos e complementos DZ8.", 8, cancellationToken);

        // Atualiza eventuais nomes antigos D28 -> DZ8 em itens demonstrativos
        var demosAntigos = await contexto.Produtos
            .Where(p => p.EhDemonstrativo && p.Nome.Contains("D28"))
            .ToListAsync(cancellationToken);
        foreach (var prod in demosAntigos)
        {
            prod.AtualizarDados(
                prod.Nome.Replace("D28", "DZ8"),
                prod.Descricao.Replace("D28", "DZ8"),
                prod.CodigoSku, prod.CategoriaId, prod.PrecoAtacado, prod.PrecoPromocional,
                prod.Destaque, prod.Lancamento, prod.MaisVendido, prod.EmOferta);
        }

        string[] pGg = ["P", "M", "G", "GG"];
        string[] plus = ["G1", "G2", "G3", "G4", "G5"];
        string[] infantil = ["4", "6", "8", "10", "12"];

        await GarantirProdutoDemoAsync(contexto, "DZ8-CAM-TRAD", "Camiseta Tradicional Algodão DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Camiseta básica tradicional em malha algodão leve para alta rotatividade no atacado.",
            catCamisetas.Id, 11.90m, null, destaque: true, lancamento: false, maisVendido: true, emOferta: true,
            [("Preto", "#111111", pGg, 30), ("Branco", "#FFFFFF", pGg, 25), ("Cinza Mescla", "#A3A3A3", pGg, 20)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-CAM-OVER", "Camiseta Oversized Street DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Modelagem oversized urbana com gola reforçada e caimento solto.",
            catOversized.Id, 15.90m, null, destaque: true, lancamento: true, maisVendido: true, emOferta: false,
            [("Preto", "#111111", pGg, 28), ("Branco", "#FFFFFF", pGg, 22), ("Cinza Chumbo", "#404040", pGg, 18)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-REG-OVER", "Regata Oversized Urbana DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Regata oversized com cava ampla e acabamento reforçado.",
            catOversized.Id, 14.50m, null, destaque: true, lancamento: true, maisVendido: false, emOferta: false,
            [("Preto", "#111111", pGg, 20), ("Branco", "#FFFFFF", pGg, 18)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-CAM-DRY", "Camiseta Dry Fit Performance DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Tecido dry fit respirável de secagem rápida, ideal para treino e dia a dia.",
            catCamisetas.Id, 15.50m, null, destaque: false, lancamento: true, maisVendido: true, emOferta: false,
            [("Preto", "#111111", pGg, 25), ("Cinza Grafite", "#262626", pGg, 20), ("Branco", "#FFFFFF", pGg, 15)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-FEM-BABY", "Camiseta Baby Look Essential DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Baby look feminina com corte acinturado e toque macio.",
            catFeminino.Id, 14.90m, null, destaque: true, lancamento: false, maisVendido: true, emOferta: false,
            [("Preto", "#111111", pGg, 22), ("Branco", "#FFFFFF", pGg, 20), ("Cinza Claro", "#D4D4D4", pGg, 16)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-FEM-CROP", "Cropped Oversized Feminino DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Cropped oversized estilo streetwear para compor grade feminina.",
            catFeminino.Id, 13.90m, 12.90m, destaque: true, lancamento: true, maisVendido: false, emOferta: true,
            [("Preto", "#111111", ["P", "M", "G"], 24), ("Branco", "#FFFFFF", ["P", "M", "G"], 20)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-PLUS-G1G5", "Camiseta Plus Size Premium DZ8 G1 ao G5 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Grade especial Plus Size com ótimo caimento do G1 ao G5.",
            catPlusSize.Id, 18.90m, null, destaque: true, lancamento: false, maisVendido: true, emOferta: false,
            [("Preto", "#111111", plus, 18), ("Branco", "#FFFFFF", plus, 15), ("Cinza Chumbo", "#404040", plus, 14)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-CAM-MLUV", "Camiseta Manga Longa Algodão / UV DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Manga longa versátil disponível para revenda o ano inteiro.",
            catCamisetas.Id, 17.90m, null, destaque: false, lancamento: true, maisVendido: false, emOferta: false,
            [("Preto", "#111111", pGg, 20), ("Branco", "#FFFFFF", pGg, 18), ("Cinza Grafite", "#262626", pGg, 15)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-MOL-CANG", "Moletom Canguru Adulto Heavy DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Moletom canguru com capuz, bolso frontal e interior flanelado.",
            catMoletons.Id, 38.90m, 35.90m, destaque: true, lancamento: true, maisVendido: true, emOferta: true,
            [("Preto", "#111111", pGg, 16), ("Cinza Mescla", "#A3A3A3", pGg, 14), ("Grafite", "#262626", pGg, 12)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-SHR-TACT", "Short Tactel Street DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Short tactel com elástico na cintura, cordão ajustável e bolsos laterais.",
            catShorts.Id, 15.90m, null, destaque: true, lancamento: true, maisVendido: true, emOferta: false,
            [("Preto", "#111111", pGg, 25), ("Cinza Chumbo", "#404040", pGg, 20)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-BER-LINH", "Short Linho Urban DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Short em tecido linho leve com acabamento moderno para o atacado.",
            catShorts.Id, 17.90m, 16.90m, destaque: false, lancamento: true, maisVendido: false, emOferta: true,
            [("Preto", "#111111", ["M", "G", "GG"], 18), ("Cinza Claro", "#D4D4D4", ["M", "G", "GG"], 16)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-INF-CAM", "Camiseta Infantil Básica DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Camiseta infantil confortável em algodão para grade infantojuvenil.",
            catInfantil.Id, 10.50m, 9.90m, destaque: false, lancamento: false, maisVendido: false, emOferta: true,
            [("Preto", "#111111", infantil, 20), ("Branco", "#FFFFFF", infantil, 20)], cancellationToken);

        await GarantirProdutoDemoAsync(contexto, "DZ8-ACE-CINT", "Cinto Dupla Face & Carteira Kit DZ8 (Demonstração)",
            "Item demonstrativo DZ8 Atacado. Acessório de giro rápido para aumentar o ticket médio no atacado.",
            catAcessorios.Id, 8.90m, null, destaque: false, lancamento: false, maisVendido: true, emOferta: true,
            [("Preto", "#111111", ["UNICO"], 40)], cancellationToken);

        // Garante fotos demonstrativas em todos os produtos demonstrativos que ainda não possuem imagem
        var produtosDemoSemFoto = await contexto.Produtos
            .Include(p => p.Imagens)
            .Where(p => p.EhDemonstrativo)
            .ToListAsync(cancellationToken);

        foreach (var prod in produtosDemoSemFoto)
        {
            if (prod.Imagens.Count > 0)
                continue;

            var urlFoto = ResolverFotoDemonstrativa(prod.CodigoSku, prod.Nome);
            prod.AdicionarImagem(urlFoto, prod.Nome, ordem: 0, principal: true);
        }
    }

    private static string ResolverFotoDemonstrativa(string sku, string nome)
    {
        var texto = $"{sku} {nome}".ToLowerInvariant();
        if (texto.Contains("cropped") || texto.Contains("baby look"))
            return "/produtos-demo/cropped-feminino.jpg";
        if (texto.Contains("moletom") || texto.Contains("jaqueta"))
            return "/produtos-demo/moletom-canguru.svg";
        if (texto.Contains("short") || texto.Contains("bermuda") || texto.Contains("conjunto"))
            return "/produtos-demo/short-tactel.svg";
        if (texto.Contains("calca") || texto.Contains("calça") || texto.Contains("cargo"))
            return "/produtos-demo/calca-cargo.svg";
        if (texto.Contains("cinto") || texto.Contains("carteira") || texto.Contains("acess"))
            return "/produtos-demo/kit-acessorios.svg";
        if (texto.Contains("tradicional") || texto.Contains("infantil") || texto.Contains("dry"))
            return "/produtos-demo/camiseta-tradicional.jpg";

        return "/produtos-demo/camiseta-oversized.jpg";
    }
}
