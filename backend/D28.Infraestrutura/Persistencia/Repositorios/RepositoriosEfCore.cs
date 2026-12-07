using D28.Dominio.Contratos;
using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;
using Microsoft.EntityFrameworkCore;

namespace D28.Infraestrutura.Persistencia.Repositorios;

public sealed class RepositorioCategoria(D28DbContext contexto) : IRepositorioCategoria
{
    public Task<Categoria?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        contexto.Categorias.Include(c => c.Subcategorias).FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<Categoria?> ObterPorSlugAsync(string slug, CancellationToken cancellationToken = default) =>
        contexto.Categorias.Include(c => c.Subcategorias).FirstOrDefaultAsync(c => c.Slug == slug.Trim().ToLowerInvariant(), cancellationToken);

    public async Task<IReadOnlyList<Categoria>> ListarAtivasAsync(CancellationToken cancellationToken = default) =>
        await contexto.Categorias
            .Where(c => c.Ativa)
            .OrderBy(c => c.OrdemExibicao)
            .ThenBy(c => c.Nome)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Categoria>> ListarTodasAsync(CancellationToken cancellationToken = default) =>
        await contexto.Categorias
            .OrderBy(c => c.OrdemExibicao)
            .ThenBy(c => c.Nome)
            .ToListAsync(cancellationToken);

    public async Task AdicionarAsync(Categoria categoria, CancellationToken cancellationToken = default) =>
        await contexto.Categorias.AddAsync(categoria, cancellationToken);

    public void Remover(Categoria categoria) => contexto.Categorias.Remove(categoria);
}

public sealed class RepositorioProduto(D28DbContext contexto) : IRepositorioProduto
{
    public Task<Produto?> ObterPorIdAsync(Guid id, bool incluirRelacionamentos = true, CancellationToken cancellationToken = default)
    {
        var consulta = contexto.Produtos.AsQueryable();
        if (incluirRelacionamentos)
        {
            consulta = consulta
                .Include(p => p.Imagens.OrderBy(i => i.Ordem))
                .Include(p => p.Variacoes);
        }

        return consulta.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public Task<Produto?> ObterPorSlugAsync(string slug, CancellationToken cancellationToken = default) =>
        contexto.Produtos
            .Include(p => p.Imagens.OrderBy(i => i.Ordem))
            .Include(p => p.Variacoes)
            .FirstOrDefaultAsync(p => p.Slug == slug.Trim().ToLowerInvariant(), cancellationToken);

    public Task<bool> ExisteSkuAsync(string codigoSku, Guid? ignorarProdutoId = null, CancellationToken cancellationToken = default)
    {
        var sku = codigoSku.Trim().ToUpperInvariant();
        return contexto.Produtos.AnyAsync(
            p => p.CodigoSku == sku && (!ignorarProdutoId.HasValue || p.Id != ignorarProdutoId.Value),
            cancellationToken);
    }

    public async Task<(IReadOnlyList<Produto> Itens, int Total)> ListarPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        string? busca = null,
        Guid? categoriaId = null,
        bool? apenasAtivos = true,
        bool? apenasDestaque = null,
        bool? apenasLancamento = null,
        bool? apenasMaisVendido = null,
        bool? apenasOferta = null,
        CancellationToken cancellationToken = default)
    {
        var consulta = contexto.Produtos
            .Include(p => p.Imagens.OrderBy(i => i.Ordem))
            .Include(p => p.Variacoes)
            .AsQueryable();

        if (apenasAtivos.HasValue)
            consulta = consulta.Where(p => p.Ativo == apenasAtivos.Value);
        if (categoriaId.HasValue)
            consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);
        if (apenasDestaque == true)
            consulta = consulta.Where(p => p.Destaque);
        if (apenasLancamento == true)
            consulta = consulta.Where(p => p.Lancamento);
        if (apenasMaisVendido == true)
            consulta = consulta.Where(p => p.MaisVendido);
        if (apenasOferta == true)
            consulta = consulta.Where(p => p.EmOferta);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLowerInvariant();
            consulta = consulta.Where(p =>
                p.Nome.ToLower().Contains(termo) ||
                p.Descricao.ToLower().Contains(termo) ||
                p.CodigoSku.ToLower().Contains(termo));
        }

        var total = await consulta.CountAsync(cancellationToken);
        var itens = await consulta
            .OrderByDescending(p => p.Destaque)
            .ThenByDescending(p => p.CriadoEmUtc)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);

        return (itens, total);
    }

    public async Task<IReadOnlyList<Produto>> ListarComEstoqueBaixoAsync(CancellationToken cancellationToken = default) =>
        await contexto.Produtos
            .Include(p => p.Variacoes)
            .Where(p => p.Ativo && (
                p.Estoque <= p.EstoqueMinimoAlerta ||
                p.Variacoes.Any(v => v.Ativa && v.Estoque <= v.EstoqueMinimoAlerta)))
            .OrderBy(p => p.Estoque)
            .ToListAsync(cancellationToken);

    public async Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default) =>
        await contexto.Produtos.AddAsync(produto, cancellationToken);

    public void Remover(Produto produto) => contexto.Produtos.Remove(produto);
}

public sealed class RepositorioCliente(D28DbContext contexto) : IRepositorioCliente
{
    public Task<Cliente?> ObterPorIdAsync(Guid id, bool incluirEnderecos = true, CancellationToken cancellationToken = default)
    {
        var consulta = contexto.Clientes.AsQueryable();
        if (incluirEnderecos)
            consulta = consulta.Include(c => c.Enderecos);

        return consulta.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public Task<Cliente?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default) =>
        contexto.Clientes
            .Include(c => c.Enderecos)
            .FirstOrDefaultAsync(c => c.Email == email.Trim().ToLowerInvariant(), cancellationToken);

    public Task<bool> ExisteEmailAsync(string email, Guid? ignorarClienteId = null, CancellationToken cancellationToken = default)
    {
        var normalizado = email.Trim().ToLowerInvariant();
        return contexto.Clientes.AnyAsync(
            c => c.Email == normalizado && (!ignorarClienteId.HasValue || c.Id != ignorarClienteId.Value),
            cancellationToken);
    }

    public Task<bool> ExisteDocumentoAsync(string documentoLimpo, Guid? ignorarClienteId = null, CancellationToken cancellationToken = default) =>
        contexto.Clientes.AnyAsync(
            c => c.Documento == documentoLimpo && (!ignorarClienteId.HasValue || c.Id != ignorarClienteId.Value),
            cancellationToken);

    public async Task<(IReadOnlyList<Cliente> Itens, int Total)> ListarPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        StatusCliente? status = null,
        string? busca = null,
        CancellationToken cancellationToken = default)
    {
        var consulta = contexto.Clientes.Include(c => c.Enderecos).AsQueryable();

        if (status.HasValue)
            consulta = consulta.Where(c => c.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLowerInvariant();
            consulta = consulta.Where(c =>
                c.NomeCompleto.ToLower().Contains(termo) ||
                c.Email.ToLower().Contains(termo) ||
                (c.Documento != null && c.Documento.Contains(termo)));
        }

        var total = await consulta.CountAsync(cancellationToken);
        var itens = await consulta
            .OrderByDescending(c => c.CriadoEmUtc)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);

        return (itens, total);
    }

    public async Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken = default) =>
        await contexto.Clientes.AddAsync(cliente, cancellationToken);
}

public sealed class RepositorioUsuarioAdministrativo(D28DbContext contexto) : IRepositorioUsuarioAdministrativo
{
    public Task<UsuarioAdministrativo?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        contexto.UsuariosAdministrativos.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<UsuarioAdministrativo?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default) =>
        contexto.UsuariosAdministrativos.FirstOrDefaultAsync(u => u.Email == email.Trim().ToLowerInvariant(), cancellationToken);

    public async Task<IReadOnlyList<UsuarioAdministrativo>> ListarTodosAsync(CancellationToken cancellationToken = default) =>
        await contexto.UsuariosAdministrativos.OrderBy(u => u.NomeCompleto).ToListAsync(cancellationToken);

    public Task<PerfilAcesso?> ObterPerfilPorCodigoAsync(PerfilAdministrativo codigo, CancellationToken cancellationToken = default) =>
        contexto.PerfisAcesso.Include(p => p.Permissoes).FirstOrDefaultAsync(p => p.Codigo == codigo, cancellationToken);

    public async Task AdicionarAsync(UsuarioAdministrativo usuario, CancellationToken cancellationToken = default) =>
        await contexto.UsuariosAdministrativos.AddAsync(usuario, cancellationToken);

    public async Task AdicionarPerfilAsync(PerfilAcesso perfil, CancellationToken cancellationToken = default) =>
        await contexto.PerfisAcesso.AddAsync(perfil, cancellationToken);
}

public sealed class RepositorioCarrinho(D28DbContext contexto) : IRepositorioCarrinho
{
    public Task<Carrinho?> ObterPorClienteIdAsync(Guid clienteId, CancellationToken cancellationToken = default) =>
        contexto.Carrinhos.Include(c => c.Itens).FirstOrDefaultAsync(c => c.ClienteId == clienteId, cancellationToken);

    public Task<Carrinho?> ObterPorChaveSessaoAsync(string chaveSessao, CancellationToken cancellationToken = default) =>
        contexto.Carrinhos.Include(c => c.Itens).FirstOrDefaultAsync(c => c.ChaveSessao == chaveSessao.Trim(), cancellationToken);

    public async Task AdicionarAsync(Carrinho carrinho, CancellationToken cancellationToken = default) =>
        await contexto.Carrinhos.AddAsync(carrinho, cancellationToken);

    public void Remover(Carrinho carrinho) => contexto.Carrinhos.Remove(carrinho);
}

public sealed class RepositorioPagamento(D28DbContext contexto) : IRepositorioPagamento
{
    public Task<Pagamento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        contexto.Pagamentos.Include(p => p.Transacoes).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Pagamento?> ObterPorPedidoIdAsync(Guid pedidoId, CancellationToken cancellationToken = default) =>
        contexto.Pagamentos.Include(p => p.Transacoes).OrderByDescending(p => p.CriadoEmUtc)
            .FirstOrDefaultAsync(p => p.PedidoId == pedidoId, cancellationToken);

    public Task<Pagamento?> ObterPorReferenciaExternaAsync(string referenciaExterna, CancellationToken cancellationToken = default) =>
        contexto.Pagamentos.Include(p => p.Transacoes)
            .FirstOrDefaultAsync(p => p.ReferenciaExterna == referenciaExterna.Trim(), cancellationToken);

    public async Task AdicionarAsync(Pagamento pagamento, CancellationToken cancellationToken = default) =>
        await contexto.Pagamentos.AddAsync(pagamento, cancellationToken);
}

public sealed class RepositorioCupom(D28DbContext contexto) : IRepositorioCupom
{
    public Task<Cupom?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
        contexto.Cupons.FirstOrDefaultAsync(c => c.Codigo == codigo.Trim().ToUpperInvariant(), cancellationToken);

    public Task<Cupom?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        contexto.Cupons.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Cupom>> ListarTodosAsync(CancellationToken cancellationToken = default) =>
        await contexto.Cupons.OrderByDescending(c => c.CriadoEmUtc).ToListAsync(cancellationToken);

    public async Task AdicionarAsync(Cupom cupom, CancellationToken cancellationToken = default) =>
        await contexto.Cupons.AddAsync(cupom, cancellationToken);
}

public sealed class RepositorioFreteEntrega(D28DbContext contexto) : IRepositorioFreteEntrega
{
    public async Task<IReadOnlyList<RegraFrete>> ListarRegrasAtivasAsync(CancellationToken cancellationToken = default) =>
        await contexto.RegrasFrete.Where(r => r.Ativa).OrderBy(r => r.Ordem).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<RegraFrete>> ListarTodasRegrasAsync(CancellationToken cancellationToken = default) =>
        await contexto.RegrasFrete.OrderBy(r => r.Ordem).ToListAsync(cancellationToken);

    public async Task AdicionarRegraAsync(RegraFrete regra, CancellationToken cancellationToken = default) =>
        await contexto.RegrasFrete.AddAsync(regra, cancellationToken);

    public Task<RastreamentoEntrega?> ObterRastreamentoPorPedidoIdAsync(Guid pedidoId, CancellationToken cancellationToken = default) =>
        contexto.RastreamentosEntrega.Include(r => r.Eventos)
            .FirstOrDefaultAsync(r => r.PedidoId == pedidoId, cancellationToken);

    public async Task AdicionarRastreamentoAsync(RastreamentoEntrega rastreamento, CancellationToken cancellationToken = default) =>
        await contexto.RastreamentosEntrega.AddAsync(rastreamento, cancellationToken);
}

public sealed class RepositorioLoja(D28DbContext contexto) : IRepositorioLoja
{
    public async Task<ConfiguracaoLoja> ObterOuCriarConfiguracaoAsync(CancellationToken cancellationToken = default)
    {
        var existente = await contexto.ConfiguracoesLoja.FirstOrDefaultAsync(cancellationToken);
        if (existente is not null)
            return existente;

        var padrao = ConfiguracaoLoja.CriarPadrao();
        await contexto.ConfiguracoesLoja.AddAsync(padrao, cancellationToken);
        return padrao;
    }

    public async Task<IReadOnlyList<Banner>> ListarBannersAtivosAsync(CancellationToken cancellationToken = default)
    {
        var agora = DateTime.UtcNow;
        return await contexto.Banners
            .Where(b => b.Ativo &&
                (!b.ValidoDeUtc.HasValue || b.ValidoDeUtc <= agora) &&
                (!b.ValidoAteUtc.HasValue || b.ValidoAteUtc >= agora))
            .OrderBy(b => b.Ordem)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Banner>> ListarTodosBannersAsync(CancellationToken cancellationToken = default) =>
        await contexto.Banners.OrderBy(b => b.Ordem).ToListAsync(cancellationToken);

    public async Task AdicionarBannerAsync(Banner banner, CancellationToken cancellationToken = default) =>
        await contexto.Banners.AddAsync(banner, cancellationToken);

    public async Task AdicionarLogAuditoriaAsync(LogAuditoria log, CancellationToken cancellationToken = default) =>
        await contexto.LogsAuditoria.AddAsync(log, cancellationToken);
}
