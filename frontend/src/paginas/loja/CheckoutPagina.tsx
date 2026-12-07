import { FormEvent, useEffect, useState } from 'react';
import { Link, Navigate } from 'react-router-dom';
import { CheckCircle2, CreditCard, QrCode, Truck } from 'lucide-react';
import { useAutenticacao } from '@/hooks/useAutenticacao';
import { useCarrinho } from '@/hooks/useCarrinho';
import { adicionarEnderecoApi } from '@/servicos/clientesServico';
import { consultarCepApi, cotarFreteApi, finalizarCheckoutApi } from '@/servicos/comprasServico';
import { MetodoPagamento, OpcaoFrete, PedidoResumo } from '@/tipagens/compras';
import { formatarMoeda } from '@/utilitarios/formatacao';

export function CheckoutPagina() {
  const { cliente, carregando, recarregarPerfil } = useAutenticacao();
  const { carrinho, recarregarCarrinho } = useCarrinho();

  const [enderecoId, setEnderecoId] = useState<string>('');
  const [mostrarNovoEndereco, setMostrarNovoEndereco] = useState(false);
  const [novoCep, setNovoCep] = useState('');
  const [novoLogradouro, setNovoLogradouro] = useState('');
  const [novoNumero, setNovoNumero] = useState('');
  const [novoBairro, setNovoBairro] = useState('');
  const [novaCidade, setNovaCidade] = useState('');
  const [novoEstado, setNovoEstado] = useState('');
  const [buscandoCep, setBuscandoCep] = useState(false);
  const [salvandoEndereco, setSalvandoEndereco] = useState(false);
  const [opcoesFrete, setOpcoesFrete] = useState<OpcaoFrete[]>([]);
  const [avisoFrete, setAvisoFrete] = useState<string | null>(null);
  const [freteSelecionadoChave, setFreteSelecionadoChave] = useState<string>('');
  const [metodoPagamento, setMetodoPagamento] = useState<MetodoPagamento>('Pix');
  const [parcelas, setParcelas] = useState(1);
  const [observacoes, setObservacoes] = useState('');

  const [enviando, setEnviando] = useState(false);
  const [erro, setErro] = useState<string | null>(null);
  const [pedidoConfirmado, setPedidoConfirmado] = useState<PedidoResumo | null>(null);

  useEffect(() => {
    if (cliente && cliente.enderecos.length > 0 && !enderecoId) {
      const principal = cliente.enderecos.find((e) => e.principal) ?? cliente.enderecos[0];
      setEnderecoId(principal.id);
    }
  }, [cliente, enderecoId]);

  useEffect(() => {
    const end = cliente?.enderecos.find((e) => e.id === enderecoId);
    if (!end || !carrinho) return;

    cotarFreteApi(end.cep, carrinho.subtotalProdutos)
      .then((resp) => {
        setOpcoesFrete(resp.opcoes);
        setAvisoFrete(resp.aviso ?? null);
        if (resp.opcoes.length > 0) {
          const primeira = resp.opcoes[0];
          setFreteSelecionadoChave(primeira.regraFreteId ?? primeira.codigoServicoExterno ?? '');
        } else {
          setFreteSelecionadoChave('');
        }
      })
      .catch(() => {
        setOpcoesFrete([]);
        setAvisoFrete('Não foi possível cotar frete no momento.');
      });
  }, [enderecoId, cliente, carrinho]);

  if (carregando) {
    return (
      <div className="conteiner secao-loja">
        <p className="texto-estado">Preparando checkout...</p>
      </div>
    );
  }

  if (!cliente) return <Navigate to="/entrar" replace />;

  if (pedidoConfirmado) {
    return (
      <div className="conteiner secao-loja">
        <section className="cartao-informativo">
          <CheckCircle2 size={34} />
          <span className="etiqueta-secao" style={{ display: 'block', marginTop: '12px' }}>
            PEDIDO REGISTRADO COM SUCESSO
          </span>
          <h1>Pedido {pedidoConfirmado.numeroPedido}</h1>
          <p>
            Status do pedido: <strong>{pedidoConfirmado.status}</strong> • Total:{' '}
            <strong>{formatarMoeda(pedidoConfirmado.valorTotal)}</strong>
          </p>

          {pedidoConfirmado.pagamento && (
            <div className="admin-cartao" style={{ marginBottom: '20px' }}>
              <span>PAGAMENTO ({pedidoConfirmado.pagamento.metodo})</span>
              <strong style={{ fontSize: '22px' }}>{pedidoConfirmado.pagamento.status}</strong>
              <p>Provedor: {pedidoConfirmado.pagamento.provedor}</p>
              {pedidoConfirmado.pagamento.codigoPixCopiaCola && (
                <div style={{ marginTop: '12px' }}>
                  <label className="campo">
                    <span>Código Pix Copia e Cola</span>
                    <textarea readOnly rows={3} value={pedidoConfirmado.pagamento.codigoPixCopiaCola} />
                  </label>
                </div>
              )}
            </div>
          )}

          <div style={{ display: 'flex', gap: '12px', flexWrap: 'wrap' }}>
            <Link to="/minha-conta" className="botao-escuro">
              ACOMPANHAR MEUS PEDIDOS
            </Link>
            <Link to="/catalogo" className="chip">
              VOLTAR À LOJA
            </Link>
          </div>
        </section>
      </div>
    );
  }

  if (!carrinho || !carrinho.atingiuPedidoMinimo) {
    return <Navigate to="/sacola" replace />;
  }

  const freteSelecionado = opcoesFrete.find(
    (o) => (o.regraFreteId ?? o.codigoServicoExterno ?? '') === freteSelecionadoChave
  );
  const valorFrete = freteSelecionado?.valor ?? 0;
  const totalFinal = carrinho.totalComDescontoSemFrete + valorFrete;

  async function finalizarPedido(e: FormEvent) {
    e.preventDefault();
    if (!enderecoId) {
      setErro('Selecione ou cadastre um endereço de entrega na sua conta.');
      return;
    }

    setErro(null);
    setEnviando(true);
    try {
      const criado = await finalizarCheckoutApi({
        enderecoClienteId: enderecoId,
        regraFreteId: freteSelecionado?.regraFreteId ?? null,
        codigoServicoFreteExterno: freteSelecionado?.codigoServicoExterno ?? null,
        metodoPagamento,
        parcelas: metodoPagamento === 'CartaoCredito' ? parcelas : 1,
        cupomCodigo: carrinho!.cupomCodigo ?? null,
        observacoes: observacoes.trim() || null,
      });
      setPedidoConfirmado(criado);
      await recarregarCarrinho();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao finalizar pedido.');
    } finally {
      setEnviando(false);
    }
  }

  return (
    <div className="conteiner secao-loja">
      <div className="secao-cabecalho">
        <div>
          <span className="etiqueta-secao">FINALIZAÇÃO SEGURA ATACADO</span>
          <h1>CHECKOUT DZ8</h1>
        </div>
        <Link to="/sacola" className="link-sublinhado">
          Voltar para a sacola
        </Link>
      </div>

      {erro && <div className="alerta-erro">{erro}</div>}

      <form onSubmit={finalizarPedido} className="sacola-grade">
        <div className="formulario-pilha">
          <section className="admin-cartao">
            <span>1. IDENTIFICAÇÃO DO CLIENTE</span>
            <p style={{ marginTop: '8px', color: 'var(--cor-preto-carvao)' }}>
              <strong>{cliente.nomeCompleto}</strong> • {cliente.email} • WhatsApp {cliente.whatsApp}
            </p>
          </section>

          <section className="admin-cartao">
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '12px' }}>
              <span>2. ENDEREÇO DE ENTREGA</span>
              <button
                type="button"
                className="chip"
                onClick={() => setMostrarNovoEndereco((v) => !v)}
              >
                {mostrarNovoEndereco ? 'Fechar' : '+ Novo endereço por CEP'}
              </button>
            </div>

            {mostrarNovoEndereco && (
              <div className="formulario-pilha" style={{ marginTop: '14px', padding: '14px', border: '1px solid var(--cor-cinza-200)' }}>
                <div className="formulario-grade-2">
                  <label className="campo">
                    <span>CEP</span>
                    <div style={{ display: 'flex', gap: '8px' }}>
                      <input
                        value={novoCep}
                        onChange={(e) => setNovoCep(e.target.value)}
                        placeholder="00000-000"
                        style={{ flex: 1 }}
                      />
                      <button
                        type="button"
                        className="chip"
                        disabled={buscandoCep}
                        onClick={async () => {
                          const digitos = novoCep.replace(/\D/g, '');
                          if (digitos.length !== 8) {
                            setErro('Informe um CEP válido com 8 dígitos.');
                            return;
                          }
                          setErro(null);
                          setBuscandoCep(true);
                          try {
                            const dados = await consultarCepApi(digitos);
                            setNovoLogradouro(dados.logradouro);
                            setNovoBairro(dados.bairro);
                            setNovaCidade(dados.cidade);
                            setNovoEstado(dados.estado.toUpperCase());
                          } catch (ex: unknown) {
                            setErro(ex instanceof Error ? ex.message : 'CEP não encontrado.');
                          } finally {
                            setBuscandoCep(false);
                          }
                        }}
                      >
                        {buscandoCep ? '...' : 'Buscar CEP'}
                      </button>
                    </div>
                  </label>
                  <label className="campo">
                    <span>Logradouro</span>
                    <input value={novoLogradouro} onChange={(e) => setNovoLogradouro(e.target.value)} />
                  </label>
                </div>
                <div className="formulario-grade-3">
                  <label className="campo">
                    <span>Número</span>
                    <input value={novoNumero} onChange={(e) => setNovoNumero(e.target.value)} />
                  </label>
                  <label className="campo">
                    <span>Bairro</span>
                    <input value={novoBairro} onChange={(e) => setNovoBairro(e.target.value)} />
                  </label>
                  <label className="campo">
                    <span>Cidade / UF</span>
                    <div style={{ display: 'flex', gap: '6px' }}>
                      <input value={novaCidade} onChange={(e) => setNovaCidade(e.target.value)} placeholder="Cidade" style={{ flex: 1 }} />
                      <input maxLength={2} value={novoEstado} onChange={(e) => setNovoEstado(e.target.value.toUpperCase())} placeholder="UF" style={{ width: '56px' }} />
                    </div>
                  </label>
                </div>
                <button
                  type="button"
                  className="botao-escuro"
                  disabled={salvandoEndereco}
                  onClick={async () => {
                    setErro(null);
                    setSalvandoEndereco(true);
                    try {
                      const criado = await adicionarEnderecoApi({
                        rotulo: `Entrega ${novaCidade || novoCep}`,
                        destinatario: cliente.nomeCompleto,
                        cep: novoCep,
                        logradouro: novoLogradouro,
                        numero: novoNumero,
                        bairro: novoBairro,
                        cidade: novaCidade,
                        estado: novoEstado,
                        principal: false,
                      });
                      await recarregarPerfil();
                      setEnderecoId(criado.id);
                      setMostrarNovoEndereco(false);
                    } catch (ex: unknown) {
                      setErro(ex instanceof Error ? ex.message : 'Erro ao salvar endereço.');
                    } finally {
                      setSalvandoEndereco(false);
                    }
                  }}
                >
                  {salvandoEndereco ? 'SALVANDO...' : 'SALVAR ENDEREÇO E CALCULAR FRETE'}
                </button>
              </div>
            )}

            {cliente.enderecos.length === 0 ? (
              <p>Nenhum endereço cadastrado. Clique em "+ Novo endereço por CEP" acima para informar o destino.</p>
            ) : (
              <div className="formulario-pilha" style={{ marginTop: '12px' }}>
                {cliente.enderecos.map((end) => (
                  <label key={end.id} className="opcao-radio-cartao">
                    <input
                      type="radio"
                      name="endereco"
                      checked={enderecoId === end.id}
                      onChange={() => setEnderecoId(end.id)}
                    />
                    <div>
                      <strong>{end.rotulo}</strong>
                      <p>
                        {end.logradouro}, {end.numero} — {end.bairro}, {end.cidade}/{end.estado} • CEP {end.cep}
                      </p>
                    </div>
                  </label>
                ))}
              </div>
            )}
          </section>

          <section className="admin-cartao">
            <span style={{ display: 'inline-flex', alignItems: 'center', gap: '6px' }}>
              <Truck size={14} /> 3. MODALIDADE DE FRETE
            </span>
            {opcoesFrete.length > 0 ? (
              <div className="formulario-pilha" style={{ marginTop: '12px' }}>
                {opcoesFrete.map((op) => {
                  const chave = op.regraFreteId ?? op.codigoServicoExterno ?? op.nome;
                  return (
                    <label key={chave} className="opcao-radio-cartao">
                      <input
                        type="radio"
                        name="frete"
                        checked={freteSelecionadoChave === chave}
                        onChange={() => setFreteSelecionadoChave(chave)}
                      />
                      <div style={{ flex: 1, display: 'flex', justifyContent: 'space-between', gap: '12px' }}>
                        <div>
                          <strong>{op.nome}</strong> ({op.modalidade})
                          <p>Prazo estimado: {op.prazoEstimadoDias} dia(s) útil(eis)</p>
                        </div>
                        <strong>{op.freteGratis ? 'GRÁTIS' : formatarMoeda(op.valor)}</strong>
                      </div>
                    </label>
                  );
                })}
              </div>
            ) : (
              <p style={{ marginTop: '8px' }}>
                {avisoFrete ?? 'Nenhuma modalidade configurada para o CEP selecionado.'}
              </p>
            )}
          </section>

          <section className="admin-cartao">
            <span>4. FORMA DE PAGAMENTO</span>
            <div className="filtros-chips" style={{ marginTop: '12px', marginBottom: '12px' }}>
              <button
                type="button"
                className={metodoPagamento === 'Pix' ? 'chip ativo' : 'chip'}
                onClick={() => setMetodoPagamento('Pix')}
              >
                <QrCode size={14} /> Pix
              </button>
              <button
                type="button"
                className={metodoPagamento === 'CartaoCredito' ? 'chip ativo' : 'chip'}
                onClick={() => setMetodoPagamento('CartaoCredito')}
              >
                <CreditCard size={14} /> Cartão de Crédito
              </button>
              <button
                type="button"
                className={metodoPagamento === 'CartaoDebito' ? 'chip ativo' : 'chip'}
                onClick={() => setMetodoPagamento('CartaoDebito')}
              >
                <CreditCard size={14} /> Cartão de Débito
              </button>
            </div>

            {metodoPagamento === 'CartaoCredito' && (
              <label className="campo" style={{ maxWidth: '220px' }}>
                <span>Parcelas</span>
                <select value={parcelas} onChange={(e) => setParcelas(Number(e.target.value))}>
                  {[1, 2, 3, 4, 5, 6].map((n) => (
                    <option key={n} value={n}>
                      {n}x de {formatarMoeda(totalFinal / n)}
                    </option>
                  ))}
                </select>
              </label>
            )}

            <label className="campo" style={{ marginTop: '12px' }}>
              <span>Observações do pedido (opcional)</span>
              <textarea
                rows={2}
                value={observacoes}
                onChange={(e) => setObservacoes(e.target.value)}
                placeholder="Ex.: preferência de horário de entrega ou transportadora..."
              />
            </label>
          </section>
        </div>

        <aside className="admin-cartao resumo-sacola">
          <span>RESUMO FINAL</span>

          <div style={{ margin: '14px 0', display: 'flex', flexDirection: 'column', gap: '8px' }}>
            {carrinho.itens.map((item) => (
              <div key={item.id} className="linha-resumo" style={{ fontSize: '12px' }}>
                <span>
                  {item.quantidade}x {item.nomeProduto} {item.tamanho ? `(${item.tamanho})` : ''}
                </span>
                <span>{formatarMoeda(item.subtotal)}</span>
              </div>
            ))}
          </div>

          <div className="linha-resumo">
            <span>Produtos</span>
            <span>{formatarMoeda(carrinho.subtotalProdutos)}</span>
          </div>
          {carrinho.valorDesconto > 0 && (
            <div className="linha-resumo">
              <span>Descontos ({carrinho.cupomCodigo})</span>
              <span>- {formatarMoeda(carrinho.valorDesconto)}</span>
            </div>
          )}
          <div className="linha-resumo">
            <span>Frete</span>
            <span>{formatarMoeda(valorFrete)}</span>
          </div>
          <div className="linha-resumo total">
            <span>Total do Pedido</span>
            <strong>{formatarMoeda(totalFinal)}</strong>
          </div>

          <button type="submit" className="botao-escuro" disabled={enviando} style={{ width: '100%', marginTop: '18px' }}>
            {enviando ? 'PROCESSANDO PEDIDO...' : 'CONFIRMAR E GERAR PAGAMENTO'}
          </button>
        </aside>
      </form>
    </div>
  );
}
