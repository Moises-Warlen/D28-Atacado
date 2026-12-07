using D28.Aplicacao.CasosDeUso.Compras;
using D28.Aplicacao.Comum;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.DTOs.Administracao;
using D28.Aplicacao.DTOs.Catalogo;
using D28.Aplicacao.DTOs.Clientes;
using D28.Aplicacao.DTOs.Compras;
using D28.Dominio.Comum;
using D28.Dominio.Contratos;
using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;

namespace D28.Aplicacao.CasosDeUso.Administracao;

public sealed class ServicoAdministracao(
    IRepositorioCategoria repositorioCategoria,
    IRepositorioProduto repositorioProduto,
    IRepositorioCliente repositorioCliente,
    IRepositorioPedido repositorioPedido,
    IRepositorioPagamento repositorioPagamento,
    IRepositorioCupom repositorioCupom,
    IRepositorioFreteEntrega repositorioFrete,
    IRepositorioUsuarioAdministrativo repositorioAdmin,
    IRepositorioLoja repositorioLoja,
    IUnidadeDeTrabalho unidadeDeTrabalho,
    IServicoHashSenha servicoHash,
    IContextoUsuarioAtual usuarioAtual)
{
    public async Task<DashboardAdminDto> ObterDashboardAsync(
        DateTime? deUtc = null,
        DateTime? ateUtc = null,
        CancellationToken cancellationToken = default)
    {
        var inicio = deUtc ?? DateTime.UtcNow.AddDays(-30);
        var fim = ateUtc ?? DateTime.UtcNow.AddDays(1);

        var (pedidos, totalPedidos) = await repositorioPedido.ListarPaginadoAsync(1, 5000, cancellationToken: cancellationToken);
        var (clientes, totalClientes) = await repositorioCliente.ListarPaginadoAsync(1, 1, cancellationToken: cancellationToken);
        var (_, clientesAguardando) = await repositorioCliente.ListarPaginadoAsync(1, 1, StatusCliente.AguardandoAprovacao, cancellationToken: cancellationToken);
        var (_, totalProdutos) = await repositorioProduto.ListarPaginadoAsync(1, 1, apenasAtivos: null, cancellationToken: cancellationToken);
        var produtosEstoqueBaixo = await repositorioProduto.ListarComEstoqueBaixoAsync(cancellationToken);
        var config = await repositorioLoja.ObterOuCriarConfiguracaoAsync(cancellationToken);

        _ = clientes; // apenas contagem usada

        var vendasValidas = pedidos.Where(p => p.Status != StatusPedido.Cancelado && p.Status != StatusPedido.AguardandoPagamento).ToList();
        var totalVendas = vendasValidas.Sum(p => p.ValorTotal);
        var faturamentoPeriodo = vendasValidas
            .Where(p => p.CriadoEmUtc >= inicio && p.CriadoEmUtc <= fim)
            .Sum(p => p.ValorTotal);
        var pedidosPendentes = pedidos.Count(p => p.Status is StatusPedido.AguardandoPagamento or StatusPedido.PagamentoAprovado or StatusPedido.EmPreparacao);

        return new DashboardAdminDto(
            TotalVendasAprovadas: decimal.Round(totalVendas, 2),
            FaturamentoPeriodo: decimal.Round(faturamentoPeriodo, 2),
            PedidosRealizados: totalPedidos,
            PedidosPendentes: pedidosPendentes,
            ClientesCadastrados: totalClientes,
            ClientesAguardandoAprovacao: clientesAguardando,
            ProdutosCadastrados: totalProdutos,
            ProdutosComEstoqueBaixo: produtosEstoqueBaixo.Count,
            PedidoMinimoConfigurado: config.PedidoMinimoAtacado);
    }

    // Categorias
    public async Task<IReadOnlyList<CategoriaDto>> ListarCategoriasAsync(CancellationToken cancellationToken = default)
    {
        var lista = await repositorioCategoria.ListarTodasAsync(cancellationToken);
        return lista.Select(c => new CategoriaDto(c.Id, c.Nome, c.Slug, c.Descricao, c.CategoriaPaiId, c.OrdemExibicao, c.Ativa)).ToList();
    }

    public async Task<CategoriaDto> CriarCategoriaAsync(SalvarCategoriaEntradaDto entrada, CancellationToken cancellationToken = default)
    {
        var categoria = new Categoria(entrada.Nome, entrada.Descricao, entrada.CategoriaPaiId, entrada.OrdemExibicao, entrada.SlugCustomizado);
        if (!entrada.Ativa) categoria.Desativar();

        await repositorioCategoria.AdicionarAsync(categoria, cancellationToken);
        await AuditarAsync("CATEGORIA_CRIADA", nameof(Categoria), categoria.Id.ToString(), categoria.Nome, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return new CategoriaDto(categoria.Id, categoria.Nome, categoria.Slug, categoria.Descricao, categoria.CategoriaPaiId, categoria.OrdemExibicao, categoria.Ativa);
    }

    public async Task<CategoriaDto> AtualizarCategoriaAsync(Guid id, SalvarCategoriaEntradaDto entrada, CancellationToken cancellationToken = default)
    {
        var categoria = await repositorioCategoria.ObterPorIdAsync(id, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Categoria não encontrada.");

        categoria.Atualizar(entrada.Nome, entrada.Descricao, entrada.CategoriaPaiId, entrada.OrdemExibicao, entrada.SlugCustomizado);
        if (entrada.Ativa) categoria.Ativar(); else categoria.Desativar();

        await AuditarAsync("CATEGORIA_ATUALIZADA", nameof(Categoria), categoria.Id.ToString(), categoria.Nome, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return new CategoriaDto(categoria.Id, categoria.Nome, categoria.Slug, categoria.Descricao, categoria.CategoriaPaiId, categoria.OrdemExibicao, categoria.Ativa);
    }

    public async Task ExcluirCategoriaAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var categoria = await repositorioCategoria.ObterPorIdAsync(id, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Categoria não encontrada.");

        repositorioCategoria.Remover(categoria);
        await AuditarAsync("CATEGORIA_EXCLUIDA", nameof(Categoria), id.ToString(), categoria.Nome, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }

    // Produtos
    public async Task<PaginaResultado<ProdutoCardDto>> ListarProdutosAdminAsync(
        FiltroPaginacao paginacao,
        string? busca = null,
        CancellationToken cancellationToken = default)
    {
        var categorias = await repositorioCategoria.ListarTodasAsync(cancellationToken);
        var mapa = categorias.ToDictionary(c => c.Id, c => c.Nome);
        var (itens, total) = await repositorioProduto.ListarPaginadoAsync(
            paginacao.PaginaNormalizada, paginacao.TamanhoNormalizado, busca, apenasAtivos: null, cancellationToken: cancellationToken);

        return new PaginaResultado<ProdutoCardDto>(
            itens.Select(p => MapearProdutoAdmin(p, mapa)).ToList(),
            paginacao.PaginaNormalizada,
            paginacao.TamanhoNormalizado,
            total);
    }

    public async Task<Guid> CriarProdutoAsync(SalvarProdutoEntradaDto entrada, CancellationToken cancellationToken = default)
    {
        if (await repositorioProduto.ExisteSkuAsync(entrada.CodigoSku, cancellationToken: cancellationToken))
            throw new ExcecaoConflito($"Já existe um produto cadastrado com o SKU '{entrada.CodigoSku}'.");

        var produto = new Produto(entrada.Nome, entrada.Descricao, entrada.PrecoAtacado, entrada.Estoque, entrada.CodigoSku, entrada.CategoriaId, entrada.EhDemonstrativo);
        produto.AtualizarDados(
            entrada.Nome, entrada.Descricao, entrada.CodigoSku, entrada.CategoriaId,
            entrada.PrecoAtacado, entrada.PrecoPromocional,
            entrada.Destaque, entrada.Lancamento, entrada.MaisVendido, entrada.EmOferta);

        await repositorioProduto.AdicionarAsync(produto, cancellationToken);
        await AuditarAsync("PRODUTO_CRIADO", nameof(Produto), produto.Id.ToString(), $"{produto.CodigoSku} - {produto.Nome}", cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return produto.Id;
    }

    public async Task AtualizarProdutoAsync(Guid id, SalvarProdutoEntradaDto entrada, CancellationToken cancellationToken = default)
    {
        var produto = await repositorioProduto.ObterPorIdAsync(id, incluirRelacionamentos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Produto não encontrado.");

        if (await repositorioProduto.ExisteSkuAsync(entrada.CodigoSku, ignorarProdutoId: id, cancellationToken: cancellationToken))
            throw new ExcecaoConflito($"Já existe outro produto cadastrado com o SKU '{entrada.CodigoSku}'.");

        produto.AtualizarDados(
            entrada.Nome, entrada.Descricao, entrada.CodigoSku, entrada.CategoriaId,
            entrada.PrecoAtacado, entrada.PrecoPromocional,
            entrada.Destaque, entrada.Lancamento, entrada.MaisVendido, entrada.EmOferta);

        if (produto.Variacoes.Count == 0)
            produto.AtualizarEstoque(entrada.Estoque);

        await AuditarAsync("PRODUTO_ATUALIZADO", nameof(Produto), produto.Id.ToString(), produto.Nome, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task AlterarAtivoProdutoAsync(Guid id, bool ativo, CancellationToken cancellationToken = default)
    {
        var produto = await repositorioProduto.ObterPorIdAsync(id, incluirRelacionamentos: false, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Produto não encontrado.");

        if (ativo) produto.Ativar(); else produto.Desativar();
        await AuditarAsync(ativo ? "PRODUTO_ATIVADO" : "PRODUTO_DESATIVADO", nameof(Produto), id.ToString(), produto.Nome, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task<VariacaoProdutoDto> AdicionarVariacaoAsync(
        Guid produtoId,
        AdicionarVariacaoEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var produto = await repositorioProduto.ObterPorIdAsync(produtoId, incluirRelacionamentos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Produto não encontrado.");

        var v = produto.AdicionarVariacao(
            entrada.Cor, entrada.Tamanho, entrada.Estoque, entrada.CodigoSkuVariacao,
            entrada.PrecoAdicional, entrada.CodigoCorHex, entrada.EstoqueMinimoAlerta);

        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return new VariacaoProdutoDto(v.Id, v.CodigoSkuVariacao, v.Cor, v.CodigoCorHex, v.Tamanho, produto.ObterPrecoVigente(v), v.Estoque, v.Ativa);
    }

    public async Task AtualizarEstoqueVariacaoAsync(Guid produtoId, Guid variacaoId, int novoEstoque, CancellationToken cancellationToken = default)
    {
        var produto = await repositorioProduto.ObterPorIdAsync(produtoId, incluirRelacionamentos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Produto não encontrado.");

        var variacao = produto.Variacoes.FirstOrDefault(v => v.Id == variacaoId)
            ?? throw new ExcecaoNaoEncontrado("Variação não encontrada.");

        variacao.AtualizarEstoque(novoEstoque);
        produto.AtualizarEstoque(produto.ObterEstoqueDisponivelTotal());
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task<ImagemProdutoDto> AdicionarImagemProdutoAsync(
        Guid produtoId,
        AdicionarImagemProdutoEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var produto = await repositorioProduto.ObterPorIdAsync(produtoId, incluirRelacionamentos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Produto não encontrado.");

        var img = produto.AdicionarImagem(entrada.Url, entrada.TextoAlternativo, entrada.Ordem, entrada.Principal);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return new ImagemProdutoDto(img.Id, img.Url, img.TextoAlternativo, img.Ordem, img.Principal);
    }

    public async Task AtualizarPromocaoProdutoAsync(
        Guid produtoId,
        AtualizarPromocaoProdutoEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var produto = await repositorioProduto.ObterPorIdAsync(produtoId, incluirRelacionamentos: false, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Produto não encontrado.");

        produto.AtualizarDados(
            produto.Nome,
            produto.Descricao,
            produto.CodigoSku,
            produto.CategoriaId,
            produto.PrecoAtacado,
            entrada.PrecoPromocional,
            produto.Destaque,
            produto.Lancamento,
            produto.MaisVendido,
            entrada.EmOferta);

        await AuditarAsync("PRODUTO_PROMOCAO_ATUALIZADA", nameof(Produto), produto.Id.ToString(),
            $"Promo: {entrada.PrecoPromocional?.ToString("N2") ?? "removida"} | Oferta: {entrada.EmOferta}", cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task DesativarCupomAsync(Guid cupomId, CancellationToken cancellationToken = default)
    {
        var cupom = await repositorioCupom.ObterPorIdAsync(cupomId, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Cupom não encontrado.");

        cupom.Desativar();
        await AuditarAsync("CUPOM_DESATIVADO", nameof(Cupom), cupom.Id.ToString(), cupom.Codigo, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }

    // Pedidos e Rastreamento
    public async Task<PaginaResultado<PedidoResumoDto>> ListarPedidosAdminAsync(
        FiltroPaginacao paginacao,
        StatusPedido? status = null,
        string? busca = null,
        CancellationToken cancellationToken = default)
    {
        var (itens, total) = await repositorioPedido.ListarPaginadoAsync(
            paginacao.PaginaNormalizada, paginacao.TamanhoNormalizado, status, busca, cancellationToken);

        var dtos = new List<PedidoResumoDto>(itens.Count);
        foreach (var p in itens)
        {
            var pag = await repositorioPagamento.ObterPorPedidoIdAsync(p.Id, cancellationToken);
            var rastr = await repositorioFrete.ObterRastreamentoPorPedidoIdAsync(p.Id, cancellationToken);
            dtos.Add(ServicoPedidosPagamentos.MapearPedido(p, pag, rastr));
        }

        return new PaginaResultado<PedidoResumoDto>(dtos, paginacao.PaginaNormalizada, paginacao.TamanhoNormalizado, total);
    }

    public async Task<PedidoResumoDto> AlterarStatusPedidoAsync(
        Guid pedidoId,
        AlterarStatusPedidoEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var pedido = await repositorioPedido.ObterPorIdAsync(pedidoId, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Pedido não encontrado.");

        var responsavel = usuarioAtual.Email ?? "Admin";
        if (entrada.NovoStatus == StatusPedido.Cancelado)
            pedido.Cancelar(entrada.Observacao ?? "Cancelado pela administração.", responsavel);
        else
            pedido.AlterarStatus(entrada.NovoStatus, responsavel, entrada.Observacao);

        await AuditarAsync("PEDIDO_STATUS_ALTERADO", nameof(Pedido), pedido.Id.ToString(),
            $"Pedido {pedido.NumeroPedido} -> {entrada.NovoStatus}", cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        var pag = await repositorioPagamento.ObterPorPedidoIdAsync(pedido.Id, cancellationToken);
        var rastr = await repositorioFrete.ObterRastreamentoPorPedidoIdAsync(pedido.Id, cancellationToken);
        return ServicoPedidosPagamentos.MapearPedido(pedido, pag, rastr);
    }

    public async Task<RastreamentoResumoDto> RegistrarRastreamentoAsync(
        Guid pedidoId,
        RegistrarRastreamentoEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var pedido = await repositorioPedido.ObterPorIdAsync(pedidoId, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Pedido não encontrado.");

        var existente = await repositorioFrete.ObterRastreamentoPorPedidoIdAsync(pedidoId, cancellationToken);
        if (existente is not null)
            throw new ExcecaoConflito("Este pedido já possui um rastreamento cadastrado.");

        var rastr = new RastreamentoEntrega(pedido.Id, entrada.Transportadora, entrada.CodigoRastreamento, entrada.UrlRastreamento, entrada.PrevisaoEntregaUtc);
        rastr.RegistrarEvento(StatusEntrega.Postado, "Objeto registrado para envio.", "Expedição D28");

        if (pedido.Status is StatusPedido.PagamentoAprovado or StatusPedido.EmPreparacao)
            pedido.AlterarStatus(StatusPedido.Enviado, usuarioAtual.Email ?? "Admin", $"Rastreamento {rastr.CodigoRastreamento}");

        await repositorioFrete.AdicionarRastreamentoAsync(rastr, cancellationToken);
        await AuditarAsync("RASTREAMENTO_REGISTRADO", nameof(RastreamentoEntrega), rastr.Id.ToString(), rastr.CodigoRastreamento, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return new RastreamentoResumoDto(rastr.Id, rastr.Transportadora, rastr.CodigoRastreamento, rastr.UrlRastreamento, rastr.Status, rastr.PrevisaoEntregaUtc,
            rastr.Eventos.Select(e => new EventoRastreamentoDto(e.Id, e.Descricao, e.Local, e.OcorridoEmUtc)).ToList());
    }

    // Gestão comercial: Configurações, Cupons, Frete, Banners, Usuários Admin
    public async Task<ConfiguracaoLojaDto> ObterConfiguracaoLojaAsync(CancellationToken cancellationToken = default)
    {
        var cfg = await repositorioLoja.ObterOuCriarConfiguracaoAsync(cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return MapearConfig(cfg);
    }

    public async Task<ConfiguracaoLojaDto> AtualizarConfiguracaoLojaAsync(ConfiguracaoLojaDto entrada, CancellationToken cancellationToken = default)
    {
        var cfg = await repositorioLoja.ObterOuCriarConfiguracaoAsync(cancellationToken);
        cfg.AtualizarInformacoesInstitucionais(entrada.NomeLoja, entrada.CnpjLoja, entrada.EmailContato, entrada.TelefoneContato, entrada.WhatsAppContato, entrada.InstagramUrl);
        cfg.AtualizarPedidoMinimo(entrada.PedidoMinimoAtacado);
        cfg.AtualizarPoliticaCadastro(entrada.ExigirAprovacaoClienteParaPrecos, entrada.PermitirCadastroPf, entrada.PermitirCadastroPj, entrada.DocumentoExigidoPf, entrada.DocumentoExigidoPj);

        await AuditarAsync("CONFIGURACAO_LOJA_ATUALIZADA", nameof(ConfiguracaoLoja), cfg.Id.ToString(),
            $"Pedido mínimo: R$ {cfg.PedidoMinimoAtacado:N2}", cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return MapearConfig(cfg);
    }

    public async Task<Guid> CriarCupomAsync(CriarCupomEntradaDto entrada, CancellationToken cancellationToken = default)
    {
        if (await repositorioCupom.ObterPorCodigoAsync(entrada.Codigo, cancellationToken) is not null)
            throw new ExcecaoConflito($"Já existe um cupom com o código '{entrada.Codigo}'.");

        var cupom = new Cupom(entrada.Codigo, entrada.Descricao, entrada.TipoDesconto, entrada.ValorDesconto,
            entrada.ValorMinimoProdutos, entrada.ValidoDeUtc, entrada.ValidoAteUtc, entrada.LimiteUsosTotal);

        await repositorioCupom.AdicionarAsync(cupom, cancellationToken);
        await AuditarAsync("CUPOM_CRIADO", nameof(Cupom), cupom.Id.ToString(), cupom.Codigo, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return cupom.Id;
    }

    public Task<IReadOnlyList<Cupom>> ListarCuponsAsync(CancellationToken cancellationToken = default) =>
        repositorioCupom.ListarTodosAsync(cancellationToken);

    public async Task<Guid> CriarRegraFreteAsync(CriarRegraFreteEntradaDto entrada, CancellationToken cancellationToken = default)
    {
        var regra = new RegraFrete(entrada.Nome, entrada.Modalidade, entrada.TipoCalculo, entrada.ValorFixo,
            entrada.PrazoEstimadoDias, entrada.UfDestino, entrada.CepInicio, entrada.CepFim, entrada.ValorMinimoFreteGratis, entrada.Ordem);

        await repositorioFrete.AdicionarRegraAsync(regra, cancellationToken);
        await AuditarAsync("REGRA_FRETE_CRIADA", nameof(RegraFrete), regra.Id.ToString(), regra.Nome, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return regra.Id;
    }

    public Task<IReadOnlyList<RegraFrete>> ListarRegrasFreteAsync(CancellationToken cancellationToken = default) =>
        repositorioFrete.ListarTodasRegrasAsync(cancellationToken);

    public async Task<Guid> CriarBannerAsync(CriarBannerEntradaDto entrada, CancellationToken cancellationToken = default)
    {
        var banner = new Banner(entrada.Titulo, entrada.ImagemDesktopUrl, entrada.Subtitulo, entrada.TextoBotao, entrada.LinkDestino, entrada.ImagemMobileUrl, entrada.Ordem);
        await repositorioLoja.AdicionarBannerAsync(banner, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return banner.Id;
    }

    public async Task<UsuarioAdminResumoDto> CriarUsuarioAdminAsync(CriarUsuarioAdminEntradaDto entrada, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entrada.Senha) || entrada.Senha.Length < 8)
            throw new ExcecaoValidacaoDominio("A senha administrativa deve possuir no mínimo 8 caracteres.");

        if (await repositorioAdmin.ObterPorEmailAsync(entrada.Email, cancellationToken) is not null)
            throw new ExcecaoConflito("Já existe um usuário administrativo com este e-mail.");

        var perfil = await repositorioAdmin.ObterPerfilPorCodigoAsync(entrada.Perfil, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado($"Perfil '{entrada.Perfil}' não configurado no banco.");

        var usuario = new UsuarioAdministrativo(entrada.NomeCompleto, entrada.Email, servicoHash.GerarHash(entrada.Senha), perfil.Id, entrada.Perfil);
        await repositorioAdmin.AdicionarAsync(usuario, cancellationToken);
        await AuditarAsync("USUARIO_ADMIN_CRIADO", nameof(UsuarioAdministrativo), usuario.Id.ToString(), $"{usuario.Email} ({usuario.Perfil})", cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return new UsuarioAdminResumoDto(usuario.Id, usuario.NomeCompleto, usuario.Email, usuario.Perfil, usuario.Ativo,
            perfil.Permissoes.Select(p => p.ChavePermissao).ToList());
    }

    private Task AuditarAsync(string acao, string entidade, string entidadeId, string? detalhes, CancellationToken cancellationToken) =>
        repositorioLoja.AdicionarLogAuditoriaAsync(new LogAuditoria(
            usuarioAtual.UsuarioId, "Admin", acao, entidade, entidadeId, detalhes, usuarioAtual.EnderecoIp, usuarioAtual.CorrelacaoId), cancellationToken);

    private static ConfiguracaoLojaDto MapearConfig(ConfiguracaoLoja c) => new(
        c.NomeLoja, c.CnpjLoja, c.EmailContato, c.TelefoneContato, c.WhatsAppContato, c.InstagramUrl,
        c.PedidoMinimoAtacado, c.ExigirAprovacaoClienteParaPrecos, c.PermitirCadastroPf, c.PermitirCadastroPj,
        c.DocumentoExigidoPf, c.DocumentoExigidoPj, c.ProvedorPagamentoAtivo);

    private static ProdutoCardDto MapearProdutoAdmin(Produto p, IReadOnlyDictionary<Guid, string> categorias) => new(
        p.Id, p.Nome, p.Slug, p.CodigoSku, p.CategoriaId,
        p.CategoriaId.HasValue && categorias.TryGetValue(p.CategoriaId.Value, out var cat) ? cat : null,
        p.PrecoAtacado, p.PrecoPromocional, p.ObterPrecoVigente(), false,
        p.ObterEstoqueDisponivelTotal(), p.Destaque, p.Lancamento, p.MaisVendido, p.EmOferta, p.EhDemonstrativo,
        p.Imagens.FirstOrDefault(i => i.Principal)?.Url ?? p.Imagens.FirstOrDefault()?.Url,
        p.Variacoes.Select(v => v.Cor).Distinct().ToList(),
        p.Variacoes.Select(v => v.Tamanho).Distinct().ToList());
}
