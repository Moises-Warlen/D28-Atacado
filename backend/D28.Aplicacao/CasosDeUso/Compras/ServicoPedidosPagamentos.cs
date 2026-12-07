using System.Text.Json;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.DTOs.Compras;
using D28.Dominio.Comum;
using D28.Dominio.Contratos;
using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;

namespace D28.Aplicacao.CasosDeUso.Compras;

public sealed class ServicoPedidosPagamentos(
    IRepositorioCliente repositorioCliente,
    IRepositorioCarrinho repositorioCarrinho,
    IRepositorioProduto repositorioProduto,
    IRepositorioCupom repositorioCupom,
    IRepositorioFreteEntrega repositorioFrete,
    IRepositorioPedido repositorioPedido,
    IRepositorioPagamento repositorioPagamento,
    IRepositorioLoja repositorioLoja,
    IUnidadeDeTrabalho unidadeDeTrabalho,
    IGatewayPagamento gatewayPagamento,
    IServicoCotacaoTransportadora cotacaoTransportadora,
    IServicoDataHora dataHora,
    IContextoUsuarioAtual usuarioAtual)
{
    public async Task<PedidoResumoDto> FinalizarCheckoutAsync(
        string chaveSessaoCarrinho,
        CheckoutEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        var clienteId = ExigirClienteAutenticado();
        var cliente = await repositorioCliente.ObterPorIdAsync(clienteId, incluirEnderecos: true, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Cliente não encontrado.");

        var configLoja = await repositorioLoja.ObterOuCriarConfiguracaoAsync(cancellationToken);

        // 1. Verifica bloqueio ou aprovação (quando aprovação prévia estiver ativa na loja)
        if (cliente.Status == StatusCliente.Bloqueado)
            throw new ExcecaoProibido("Sua conta está bloqueada para novas compras.", "CONTA_BLOQUEADA");

        if (configLoja.ExigirAprovacaoClienteParaPrecos)
            cliente.GarantirAprovadoParaCompra();

        // 2. Endereço deve pertencer ao próprio cliente
        var endereco = cliente.Enderecos.FirstOrDefault(e => e.Id == entrada.EnderecoClienteId)
            ?? throw new ExcecaoNaoEncontrado("Endereço de entrega não encontrado na sua conta.");

        // 3. Carregar carrinho
        var carrinho = await repositorioCarrinho.ObterPorClienteIdAsync(clienteId, cancellationToken)
            ?? await repositorioCarrinho.ObterPorChaveSessaoAsync(chaveSessaoCarrinho, cancellationToken)
            ?? throw new ExcecaoRegraNegocio("Seu carrinho está vazio.", "CARRINHO_VAZIO");

        if (carrinho.Itens.Count == 0)
            throw new ExcecaoRegraNegocio("Adicione produtos ao carrinho antes de finalizar o pedido.", "CARRINHO_VAZIO");

        // 4. Recalcular preços e validar estoque direto no banco (impede adulteração pela requisição)
        var itensPedido = new List<ItemPedido>();
        var produtosParaBaixa = new List<(Produto Produto, Guid? VariacaoId, int Quantidade)>();

        foreach (var itemCarrinho in carrinho.Itens)
        {
            var produto = await repositorioProduto.ObterPorIdAsync(itemCarrinho.ProdutoId, incluirRelacionamentos: true, cancellationToken)
                ?? throw new ExcecaoNaoEncontrado($"Produto '{itemCarrinho.NomeProduto}' não está mais disponível.");

            if (!produto.Ativo)
                throw new ExcecaoRegraNegocio($"Produto '{produto.Nome}' foi desativado e não pode ser comprado.");

            VariacaoProduto? variacao = null;
            if (itemCarrinho.VariacaoProdutoId.HasValue)
            {
                variacao = produto.Variacoes.FirstOrDefault(v => v.Id == itemCarrinho.VariacaoProdutoId.Value && v.Ativa)
                    ?? throw new ExcecaoRegraNegocio($"A variação selecionada de '{produto.Nome}' não está mais disponível.");
            }
            else if (produto.Variacoes.Count > 0)
            {
                throw new ExcecaoRegraNegocio($"Selecione cor e tamanho para '{produto.Nome}'.");
            }

            var precoReal = produto.ObterPrecoVigente(variacao);
            itensPedido.Add(new ItemPedido(
                produto.Id,
                produto.Nome,
                precoReal,
                itemCarrinho.Quantidade,
                variacao?.Id,
                variacao?.CodigoSkuVariacao ?? produto.CodigoSku,
                variacao?.Cor,
                variacao?.Tamanho));

            produtosParaBaixa.Add((produto, variacao?.Id, itemCarrinho.Quantidade));
        }

        var subtotalProdutos = decimal.Round(itensPedido.Sum(i => i.Subtotal), 2, MidpointRounding.AwayFromZero);

        // 5. Cupom (se informado ou presente no carrinho)
        var codigoCupom = !string.IsNullOrWhiteSpace(entrada.CupomCodigo) ? entrada.CupomCodigo : carrinho.CupomCodigo;
        Cupom? cupom = null;
        var valorDesconto = 0m;
        if (!string.IsNullOrWhiteSpace(codigoCupom))
        {
            cupom = await repositorioCupom.ObterPorCodigoAsync(codigoCupom, cancellationToken)
                ?? throw new ExcecaoNaoEncontrado("Cupom informado não encontrado.");

            valorDesconto = cupom.CalcularDesconto(subtotalProdutos, dataHora.AgoraUtc);
        }

        // 6. Frete real configurado no painel ou cotado em tempo real via transportadora (frete NUNCA conta para o mínimo)
        var valorFrete = 0m;
        string? modalidadeFrete = null;
        int? prazoDias = null;

        if (entrada.RegraFreteId.HasValue)
        {
            var regras = await repositorioFrete.ListarRegrasAtivasAsync(cancellationToken);
            var regra = regras.FirstOrDefault(r => r.Id == entrada.RegraFreteId.Value)
                ?? throw new ExcecaoNaoEncontrado("Modalidade de frete selecionada não está disponível.");

            valorFrete = regra.CalcularValor(subtotalProdutos);
            modalidadeFrete = $"{regra.Nome} ({regra.Modalidade})";
            prazoDias = regra.PrazoEstimadoDias;
        }
        else if (!string.IsNullOrWhiteSpace(entrada.CodigoServicoFreteExterno))
        {
            var itensCotacao = produtosParaBaixa.Select(x => new ItemCotacaoTransportadoraDto(
                x.Produto.Id.ToString("N")[..12],
                x.Produto.LarguraCm,
                x.Produto.AlturaCm,
                x.Produto.ComprimentoCm,
                decimal.Round(x.Produto.PesoGramas / 1000m, 3),
                x.Produto.ObterPrecoVigente(),
                x.Quantidade)).ToList();

            var opcoesExternas = await cotacaoTransportadora.CotarAsync(endereco.Cep, itensCotacao, cancellationToken);
            var escolhida = opcoesExternas.FirstOrDefault(o =>
                o.CodigoServicoExterno.Equals(entrada.CodigoServicoFreteExterno.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw new ExcecaoNaoEncontrado("Serviço de transportadora selecionado não está mais disponível para este CEP.");

            valorFrete = escolhida.Valor;
            modalidadeFrete = $"{escolhida.Transportadora} — {escolhida.NomeServico}";
            prazoDias = escolhida.PrazoEstimadoDias;
        }

        // 7. Criar agregado Pedido — aplica regra comercial obrigatória do pedido mínimo (R$ 150,00 sem frete)
        var enderecoSnapshot = JsonSerializer.Serialize(new
        {
            endereco.Destinatario,
            endereco.Cep,
            endereco.Logradouro,
            endereco.Numero,
            endereco.Complemento,
            endereco.Bairro,
            endereco.Cidade,
            endereco.Estado
        });

        var pedido = new Pedido(
            clienteId: cliente.Id,
            itens: itensPedido,
            valorMinimoAtacado: configLoja.PedidoMinimoAtacado,
            valorFrete: valorFrete,
            valorDesconto: valorDesconto,
            cupomCodigo: cupom?.Codigo,
            modalidadeFrete: modalidadeFrete,
            prazoEntregaDias: prazoDias,
            enderecoEntregaJson: enderecoSnapshot,
            observacoes: entrada.Observacoes);

        // 8. Baixar estoque após validar todas as invariantes do pedido
        foreach (var (produto, variacaoId, quantidade) in produtosParaBaixa)
            produto.BaixarEstoque(quantidade, variacaoId);

        cupom?.RegistrarUso();

        // 9. Criar cobrança no gateway de pagamento (sem simulação de aprovação)
        var pagamento = new Pagamento(
            pedido.Id,
            entrada.MetodoPagamento,
            gatewayPagamento.NomeProvedor,
            pedido.ValorTotal,
            entrada.Parcelas);

        var cobranca = await gatewayPagamento.CriarCobrancaAsync(new SolicitacaoCobrancaGateway(
            pedido.Id,
            pedido.NumeroPedido,
            pedido.ValorTotal,
            entrada.MetodoPagamento,
            entrada.Parcelas,
            cliente.Email,
            cliente.NomeCompleto,
            cliente.Documento,
            entrada.TokenCartao,
            entrada.UltimosQuatroDigitosCartao,
            entrada.BandeiraCartao), cancellationToken);

        pagamento.RegistrarCobrancaGerada(
            cobranca.ReferenciaExterna,
            cobranca.CodigoPixCopiaCola,
            cobranca.QrCodePixBase64,
            cobranca.ExpiraEmUtc,
            entrada.UltimosQuatroDigitosCartao,
            entrada.BandeiraCartao);

        if (cobranca.StatusInicial == StatusPagamento.Recusado)
        {
            pagamento.ProcessarEventoWebhook(
                $"init-recusado-{pedido.Id:N}",
                "charge.rejected",
                StatusPagamento.Recusado,
                motivoRecusa: cobranca.Mensagem);
        }

        await repositorioPedido.AdicionarAsync(pedido, cancellationToken);
        await repositorioPagamento.AdicionarAsync(pagamento, cancellationToken);

        carrinho.Limpar();

        await repositorioLoja.AdicionarLogAuditoriaAsync(new LogAuditoria(
            cliente.Id, "Cliente", "PEDIDO_CRIADO", nameof(Pedido), pedido.Id.ToString(),
            $"Pedido {pedido.NumeroPedido} criado no total de R$ {pedido.ValorTotal:N2}.",
            usuarioAtual.EnderecoIp, usuarioAtual.CorrelacaoId), cancellationToken);

        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return MapearPedido(pedido, pagamento, null);
    }

    public async Task<IReadOnlyList<PedidoResumoDto>> ListarMeusPedidosAsync(CancellationToken cancellationToken = default)
    {
        var clienteId = ExigirClienteAutenticado();
        var pedidos = await repositorioPedido.ListarPorClienteAsync(clienteId, cancellationToken);

        var lista = new List<PedidoResumoDto>(pedidos.Count);
        foreach (var pedido in pedidos)
        {
            var pag = await repositorioPagamento.ObterPorPedidoIdAsync(pedido.Id, cancellationToken);
            var rastr = await repositorioFrete.ObterRastreamentoPorPedidoIdAsync(pedido.Id, cancellationToken);
            lista.Add(MapearPedido(pedido, pag, rastr));
        }

        return lista;
    }

    public async Task<PedidoResumoDto> ObterPedidoPorIdAsync(Guid pedidoId, CancellationToken cancellationToken = default)
    {
        var pedido = await repositorioPedido.ObterPorIdAsync(pedidoId, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Pedido não encontrado.");

        // Segurança: impede que um cliente acesse pedido de outro cliente
        if (!usuarioAtual.EhAdministrador)
        {
            var clienteId = ExigirClienteAutenticado();
            if (pedido.ClienteId != clienteId)
                throw new ExcecaoProibido("Você não tem permissão para consultar este pedido.", "ACESSO_PEDIDO_TERCEIRO");
        }

        var pag = await repositorioPagamento.ObterPorPedidoIdAsync(pedido.Id, cancellationToken);
        var rastr = await repositorioFrete.ObterRastreamentoPorPedidoIdAsync(pedido.Id, cancellationToken);
        return MapearPedido(pedido, pag, rastr);
    }

    public async Task<bool> ProcessarWebhookPagamentoAsync(
        string payloadBruto,
        string? assinaturaCabecalho,
        WebhookPagamentoEntradaDto entrada,
        CancellationToken cancellationToken = default)
    {
        if (!gatewayPagamento.ValidarAssinaturaWebhook(payloadBruto, assinaturaCabecalho))
            throw new ExcecaoNaoAutorizado("Assinatura do webhook de pagamento inválida.", "ASSINATURA_WEBHOOK_INVALIDA");

        var pagamento = await repositorioPagamento.ObterPorReferenciaExternaAsync(entrada.ReferenciaExterna, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Pagamento referenciado no webhook não foi encontrado.");

        var processado = pagamento.ProcessarEventoWebhook(
            entrada.EventoExternoId,
            entrada.TipoEvento,
            entrada.NovoStatus,
            payloadBruto.Length > 3500 ? payloadBruto[..3500] : payloadBruto,
            entrada.MotivoRecusa);

        if (!processado)
            return false; // Evento duplicado ignorado de forma idempotente

        var pedido = await repositorioPedido.ObterPorIdAsync(pagamento.PedidoId, cancellationToken);
        if (pedido is not null && entrada.NovoStatus == StatusPagamento.Aprovado && pedido.Status == StatusPedido.AguardandoPagamento)
        {
            pedido.ConfirmarPagamento($"Webhook:{pagamento.Provedor}");
        }

        await repositorioLoja.AdicionarLogAuditoriaAsync(new LogAuditoria(
            null, "Webhook", $"PAGAMENTO_{entrada.NovoStatus.ToString().ToUpperInvariant()}", nameof(Pagamento), pagamento.Id.ToString(),
            $"Evento {entrada.EventoExternoId} processado para referência {entrada.ReferenciaExterna}.",
            usuarioAtual.EnderecoIp, usuarioAtual.CorrelacaoId), cancellationToken);

        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return true;
    }

    private Guid ExigirClienteAutenticado()
    {
        if (!usuarioAtual.EstaAutenticado || usuarioAtual.TipoUsuario != "Cliente" || !usuarioAtual.UsuarioId.HasValue)
            throw new ExcecaoNaoAutorizado("Autenticação de cliente obrigatória.");

        return usuarioAtual.UsuarioId.Value;
    }

    public static PedidoResumoDto MapearPedido(Pedido p, Pagamento? pag, RastreamentoEntrega? rastr) => new(
        p.Id,
        p.NumeroPedido,
        p.ClienteId,
        p.Status,
        p.ValorSubtotalProdutos,
        p.ValorDesconto,
        p.ValorFrete,
        p.ValorTotal,
        p.CupomCodigo,
        p.ModalidadeFrete,
        p.PrazoEntregaDias,
        p.EnderecoEntregaJson,
        p.CriadoEmUtc,
        p.Itens.Select(i => new ItemPedidoDto(
            i.Id, i.ProdutoId, i.VariacaoProdutoId, i.CodigoSku, i.NomeProduto, i.Cor, i.Tamanho, i.PrecoUnitario, i.Quantidade, i.Subtotal)).ToList(),
        pag is null ? null : new PagamentoResumoDto(
            pag.Id, pag.Metodo, pag.Status, pag.Provedor, pag.ReferenciaExterna, pag.Valor,
            pag.CodigoPixCopiaCola, pag.QrCodePixBase64, pag.UltimosQuatroDigitosCartao, pag.BandeiraCartao,
            pag.Parcelas, pag.ExpiraEmUtc, pag.PagoEmUtc, pag.MotivoRecusa),
        rastr is null ? null : new RastreamentoResumoDto(
            rastr.Id, rastr.Transportadora, rastr.CodigoRastreamento, rastr.UrlRastreamento, rastr.Status, rastr.PrevisaoEntregaUtc,
            rastr.Eventos.OrderByDescending(e => e.OcorridoEmUtc).Select(e => new EventoRastreamentoDto(e.Id, e.Descricao, e.Local, e.OcorridoEmUtc)).ToList()));
}
