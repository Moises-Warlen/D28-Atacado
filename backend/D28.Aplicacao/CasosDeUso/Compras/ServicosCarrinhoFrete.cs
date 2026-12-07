using System.Globalization;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.DTOs.Compras;
using D28.Dominio.Comum;
using D28.Dominio.Contratos;
using D28.Dominio.Entidades;
using D28.Dominio.ObjetosDeValor;

namespace D28.Aplicacao.CasosDeUso.Compras;

public sealed class ServicoCarrinho(
    IRepositorioCarrinho repositorioCarrinho,
    IRepositorioProduto repositorioProduto,
    IRepositorioCupom repositorioCupom,
    IRepositorioLoja repositorioLoja,
    IUnidadeDeTrabalho unidadeDeTrabalho,
    IServicoDataHora dataHora,
    IContextoUsuarioAtual usuarioAtual)
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public async Task<CarrinhoDto> ObterCarrinhoAsync(string chaveSessao, CancellationToken cancellationToken = default)
    {
        var carrinho = await ObterOuCriarCarrinhoAsync(chaveSessao, salvarSeNovo: true, cancellationToken);
        return await MapearCarrinhoAsync(carrinho, cancellationToken);
    }

    public async Task<CarrinhoDto> AdicionarItemAsync(
        string chaveSessao,
        AdicionarItemCarrinhoEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var produto = await repositorioProduto.ObterPorIdAsync(entrada.ProdutoId, incluirRelacionamentos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Produto não encontrado.");

        if (!produto.Ativo)
            throw new ExcecaoRegraNegocio("Este produto não está disponível para compra no momento.");

        VariacaoProduto? variacao = null;
        if (produto.Variacoes.Count > 0)
        {
            if (!entrada.VariacaoProdutoId.HasValue)
                throw new ExcecaoValidacaoDominio("Selecione a cor e o tamanho desejados.");

            variacao = produto.Variacoes.FirstOrDefault(v => v.Id == entrada.VariacaoProdutoId.Value && v.Ativa)
                ?? throw new ExcecaoNaoEncontrado("Variação selecionada não encontrada ou indisponível.");
        }

        var estoqueDisponivel = variacao?.Estoque ?? produto.Estoque;
        var precoUnitario = produto.ObterPrecoVigente(variacao);
        var imagemPrincipal = produto.Imagens.FirstOrDefault(i => i.Principal)?.Url ?? produto.Imagens.FirstOrDefault()?.Url;

        var carrinho = await ObterOuCriarCarrinhoAsync(chaveSessao, salvarSeNovo: false, cancellationToken);
        carrinho.AdicionarOuSomarItem(
            produto.Id,
            variacao?.Id,
            produto.Nome,
            variacao?.Cor,
            variacao?.Tamanho,
            imagemPrincipal,
            precoUnitario,
            entrada.Quantidade,
            estoqueDisponivel);

        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return await MapearCarrinhoAsync(carrinho, cancellationToken);
    }

    public async Task<CarrinhoDto> AtualizarQuantidadeItemAsync(
        string chaveSessao,
        Guid itemId,
        int novaQuantidade,
        CancellationToken cancellationToken = default)
    {
        var carrinho = await ObterOuCriarCarrinhoAsync(chaveSessao, salvarSeNovo: false, cancellationToken);
        var item = carrinho.Itens.FirstOrDefault(i => i.Id == itemId)
            ?? throw new ExcecaoNaoEncontrado("Item não encontrado no carrinho.");

        var estoqueDisponivel = int.MaxValue;
        if (novaQuantidade > 0)
        {
            var produto = await repositorioProduto.ObterPorIdAsync(item.ProdutoId, incluirRelacionamentos: true, cancellationToken)
                ?? throw new ExcecaoNaoEncontrado("Produto não encontrado.");

            var variacao = item.VariacaoProdutoId.HasValue
                ? produto.Variacoes.FirstOrDefault(v => v.Id == item.VariacaoProdutoId.Value && v.Ativa)
                : null;

            estoqueDisponivel = variacao?.Estoque ?? produto.Estoque;
        }

        carrinho.AlterarQuantidadeItem(itemId, novaQuantidade, estoqueDisponivel);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return await MapearCarrinhoAsync(carrinho, cancellationToken);
    }

    public async Task<CarrinhoDto> RemoverItemAsync(
        string chaveSessao,
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        var carrinho = await ObterOuCriarCarrinhoAsync(chaveSessao, salvarSeNovo: false, cancellationToken);
        carrinho.RemoverItem(itemId);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return await MapearCarrinhoAsync(carrinho, cancellationToken);
    }

    public async Task<CarrinhoDto> AplicarCupomAsync(
        string chaveSessao,
        string codigoCupom,
        CancellationToken cancellationToken = default)
    {
        var carrinho = await ObterOuCriarCarrinhoAsync(chaveSessao, salvarSeNovo: false, cancellationToken);
        var cupom = await repositorioCupom.ObterPorCodigoAsync(codigoCupom, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Cupom não encontrado.");

        cupom.ValidarAplicacao(carrinho.SubtotalProdutos, dataHora.AgoraUtc);
        carrinho.AplicarCupom(cupom.Codigo);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return await MapearCarrinhoAsync(carrinho, cancellationToken);
    }

    public async Task<CarrinhoDto> RemoverCupomAsync(
        string chaveSessao,
        CancellationToken cancellationToken = default)
    {
        var carrinho = await ObterOuCriarCarrinhoAsync(chaveSessao, salvarSeNovo: false, cancellationToken);
        carrinho.AplicarCupom(null);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return await MapearCarrinhoAsync(carrinho, cancellationToken);
    }

    internal async Task<Carrinho> ObterOuCriarCarrinhoAsync(
        string chaveSessao,
        bool salvarSeNovo,
        CancellationToken cancellationToken)
    {
        var chaveNormalizada = string.IsNullOrWhiteSpace(chaveSessao)
            ? (usuarioAtual.UsuarioId?.ToString("N") ?? Guid.NewGuid().ToString("N"))
            : chaveSessao.Trim();

        Carrinho? carrinho = null;
        if (usuarioAtual.EstaAutenticado && usuarioAtual.TipoUsuario == "Cliente" && usuarioAtual.UsuarioId.HasValue)
        {
            carrinho = await repositorioCarrinho.ObterPorClienteIdAsync(usuarioAtual.UsuarioId.Value, cancellationToken);
            if (carrinho is null)
            {
                var porSessao = await repositorioCarrinho.ObterPorChaveSessaoAsync(chaveNormalizada, cancellationToken);
                if (porSessao is not null)
                {
                    porSessao.VincularCliente(usuarioAtual.UsuarioId.Value);
                    carrinho = porSessao;
                }
            }
        }
        else
        {
            carrinho = await repositorioCarrinho.ObterPorChaveSessaoAsync(chaveNormalizada, cancellationToken);
        }

        if (carrinho is not null)
            return carrinho;

        var clienteId = usuarioAtual.EstaAutenticado && usuarioAtual.TipoUsuario == "Cliente"
            ? usuarioAtual.UsuarioId
            : null;

        carrinho = new Carrinho(chaveNormalizada, clienteId);
        await repositorioCarrinho.AdicionarAsync(carrinho, cancellationToken);
        if (salvarSeNovo)
            await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return carrinho;
    }

    private async Task<CarrinhoDto> MapearCarrinhoAsync(Carrinho carrinho, CancellationToken cancellationToken)
    {
        var config = await repositorioLoja.ObterOuCriarConfiguracaoAsync(cancellationToken);
        var subtotal = carrinho.SubtotalProdutos;

        var valorDesconto = 0m;
        var cupomValido = carrinho.CupomCodigo;
        if (!string.IsNullOrWhiteSpace(cupomValido))
        {
            var cupom = await repositorioCupom.ObterPorCodigoAsync(cupomValido, cancellationToken);
            if (cupom is not null)
            {
                try
                {
                    valorDesconto = cupom.CalcularDesconto(subtotal, dataHora.AgoraUtc);
                }
                catch
                {
                    valorDesconto = 0m;
                }
            }
        }

        var faltante = Pedido.CalcularValorFaltanteParaMinimo(subtotal, config.PedidoMinimoAtacado);
        var atingiuMinimo = faltante <= 0m && subtotal > 0m;
        var mensagemMinimo = atingiuMinimo
            ? "Pedido mínimo atingido. Você já pode finalizar sua compra."
            : $"Faltam {faltante.ToString("C", PtBr)} para atingir o pedido mínimo.";

        return new CarrinhoDto(
            carrinho.Id,
            carrinho.ChaveSessao,
            carrinho.Itens.Select(i => new ItemCarrinhoDto(
                i.Id, i.ProdutoId, i.VariacaoProdutoId, i.NomeProduto, i.Cor, i.Tamanho, i.ImagemUrl, i.PrecoUnitario, i.Quantidade, i.Subtotal)).ToList(),
            carrinho.QuantidadeTotalPecas,
            subtotal,
            cupomValido,
            valorDesconto,
            decimal.Round(Math.Max(0m, subtotal - valorDesconto), 2, MidpointRounding.AwayFromZero),
            config.PedidoMinimoAtacado,
            faltante,
            atingiuMinimo,
            mensagemMinimo);
    }
}

public sealed class ServicoFrete(
    IRepositorioFreteEntrega repositorioFrete,
    IServicoConsultaCep servicoCep)
{
    public async Task<EnderecoCepDto> ConsultarCepAsync(string cep, CancellationToken cancellationToken = default)
    {
        var cepValido = new Cep(cep);
        var resultado = await servicoCep.ConsultarAsync(cepValido.Valor, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("CEP não encontrado na base oficial.");

        return resultado;
    }

    public async Task<RespostaCotacaoFreteDto> CotarFreteAsync(
        CotacaoFreteEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var cepLimpo = new Cep(entrada.CepDestino).Valor;
        var enderecoCep = await servicoCep.ConsultarAsync(cepLimpo, cancellationToken);
        var uf = enderecoCep?.Estado?.ToUpperInvariant();

        var regras = await repositorioFrete.ListarRegrasAtivasAsync(cancellationToken);
        var aplicaveis = regras.Where(r => RegraAplicaAoDestino(r, cepLimpo, uf)).ToList();

        var opcoes = aplicaveis.Select(r =>
        {
            var valor = r.CalcularValor(entrada.SubtotalProdutos);
            return new OpcaoFreteDto(r.Id, r.Nome, r.Modalidade, valor, r.PrazoEstimadoDias, valor == 0m);
        }).ToList();

        var aviso = opcoes.Count == 0
            ? "Nenhuma modalidade de frete configurada para este destino. Cadastre regras de frete no Painel Administrativo."
            : null;

        return new RespostaCotacaoFreteDto(
            cepLimpo,
            enderecoCep?.Cidade,
            uf,
            opcoes,
            aviso);
    }

    private static bool RegraAplicaAoDestino(RegraFrete regra, string cepLimpo, string? uf)
    {
        if (!string.IsNullOrWhiteSpace(regra.UfDestino) &&
            !string.Equals(regra.UfDestino, uf, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(regra.CepInicio) && !string.IsNullOrWhiteSpace(regra.CepFim))
        {
            if (string.CompareOrdinal(cepLimpo, regra.CepInicio) < 0 ||
                string.CompareOrdinal(cepLimpo, regra.CepFim) > 0)
            {
                return false;
            }
        }

        return true;
    }
}
