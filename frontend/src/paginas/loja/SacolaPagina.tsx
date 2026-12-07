import { FormEvent, useState } from 'react';
import { Link } from 'react-router-dom';
import { Minus, Plus, ShoppingBag, Tag, Trash2, Truck } from 'lucide-react';
import { useCarrinho } from '@/hooks/useCarrinho';
import { useAutenticacao } from '@/hooks/useAutenticacao';
import { cotarFreteApi } from '@/servicos/comprasServico';
import { RespostaCotacaoFrete } from '@/tipagens/compras';
import { formatarMoeda } from '@/utilitarios/formatacao';

export function SacolaPagina() {
  const { carrinho, carregando, atualizarQuantidade, removerItem, aplicarCupom, removerCupom } = useCarrinho();
  const { estaAutenticado, cliente } = useAutenticacao();

  const [codigoCupom, setCodigoCupom] = useState('');
  const [cepFrete, setCepFrete] = useState('');
  const [cotacaoFrete, setCotacaoFrete] = useState<RespostaCotacaoFrete | null>(null);
  const [cotandoFrete, setCotandoFrete] = useState(false);
  const [erro, setErro] = useState<string | null>(null);
  const [mensagem, setMensagem] = useState<string | null>(null);

  async function calcularFreteSacola(e: FormEvent) {
    e.preventDefault();
    const digitos = cepFrete.replace(/\D/g, '');
    if (digitos.length !== 8) {
      setErro('Informe um CEP válido com 8 dígitos para calcular o frete.');
      return;
    }
    setErro(null);
    setCotandoFrete(true);
    try {
      const resp = await cotarFreteApi(digitos, carrinho?.subtotalProdutos ?? 0);
      setCotacaoFrete(resp);
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Não foi possível calcular o frete.');
    } finally {
      setCotandoFrete(false);
    }
  }

  async function alterarQtd(itemId: string, novaQtd: number) {
    setErro(null);
    try {
      await atualizarQuantidade(itemId, novaQtd);
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : 'Não foi possível atualizar a quantidade.');
    }
  }

  async function enviarCupom(e: FormEvent) {
    e.preventDefault();
    if (!codigoCupom.trim()) return;
    setErro(null);
    setMensagem(null);
    try {
      await aplicarCupom(codigoCupom.trim());
      setMensagem('Cupom aplicado com sucesso.');
      setCodigoCupom('');
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Cupom inválido.');
    }
  }

  const pedidoMinimo = carrinho?.pedidoMinimoAtacado ?? 150;
  const subtotal = carrinho?.subtotalProdutos ?? 0;
  const progressoPercentual = Math.min(100, Math.round((subtotal / Math.max(1, pedidoMinimo)) * 100));

  return (
    <div className="conteiner secao-loja">
      <div className="secao-cabecalho">
        <div>
          <span className="etiqueta-secao">SACOLA ATACADO D28</span>
          <h1>MINHA SACOLA</h1>
        </div>
        <Link to="/catalogo" className="link-sublinhado">
          Continuar escolhendo peças
        </Link>
      </div>

      {erro && <div className="alerta-erro">{erro}</div>}
      {mensagem && <div className="alerta-sucesso">{mensagem}</div>}

      <section className="barra-progresso-minimo" aria-live="polite">
        <div className="barra-progresso-topo">
          <strong>
            {carrinho?.mensagemPedidoMinimo ??
              `Faltam ${formatarMoeda(pedidoMinimo)} para atingir o pedido mínimo.`}
          </strong>
          <span>
            {formatarMoeda(subtotal)} / {formatarMoeda(pedidoMinimo)}
          </span>
        </div>
        <div className="barra-trilho">
          <div className="barra-preenchimento" style={{ width: `${progressoPercentual}%` }} />
        </div>
        <small>O valor mínimo de atacado considera apenas produtos (o frete não entra no cálculo).</small>
      </section>

      {carregando ? (
        <p className="texto-estado">Carregando itens da sacola...</p>
      ) : !carrinho || carrinho.itens.length === 0 ? (
        <div className="estado-vazio">
          <ShoppingBag size={36} style={{ margin: '0 auto 12px' }} />
          <p>Sua sacola está vazia. Explore o catálogo D28 e monte seu pedido de atacado.</p>
          <Link to="/catalogo" className="botao-escuro">
            EXPLORAR CATÁLOGO
          </Link>
        </div>
      ) : (
        <div className="sacola-grade">
          <div className="sacola-lista">
            {carrinho.itens.map((item) => (
              <article key={item.id} className="item-sacola">
                <div className="item-sacola-info">
                  <h3>{item.nomeProduto}</h3>
                  <small>
                    {item.cor ? `Cor: ${item.cor}` : ''} {item.tamanho ? `• Tamanho: ${item.tamanho}` : ''}
                  </small>
                  <strong>{formatarMoeda(item.precoUnitario)} / peça</strong>
                </div>

                <div className="item-sacola-controles">
                  <div className="controle-qtd">
                    <button
                      type="button"
                      aria-label="Diminuir quantidade"
                      onClick={() => void alterarQtd(item.id, item.quantidade - 1)}
                    >
                      <Minus size={14} />
                    </button>
                    <span>{item.quantidade}</span>
                    <button
                      type="button"
                      aria-label="Aumentar quantidade"
                      onClick={() => void alterarQtd(item.id, item.quantidade + 1)}
                    >
                      <Plus size={14} />
                    </button>
                  </div>

                  <strong>{formatarMoeda(item.subtotal)}</strong>

                  <button
                    type="button"
                    className="botao-icone-lixeira"
                    aria-label="Remover item"
                    onClick={() => void removerItem(item.id)}
                  >
                    <Trash2 size={16} />
                  </button>
                </div>
              </article>
            ))}
          </div>

          <aside className="admin-cartao resumo-sacola">
            <span>RESUMO DO PEDIDO</span>

            <form onSubmit={enviarCupom} style={{ display: 'flex', gap: '8px', margin: '14px 0' }}>
              <input
                type="text"
                value={codigoCupom}
                onChange={(e) => setCodigoCupom(e.target.value.toUpperCase())}
                placeholder="Cupom de desconto"
                style={{ flex: 1, padding: '10px', border: '1px solid var(--cor-cinza-300)' }}
              />
              <button type="submit" className="chip">
                <Tag size={14} /> Aplicar
              </button>
            </form>

            {carrinho.cupomCodigo && (
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', fontSize: '12px', marginBottom: '12px' }}>
                <span>Cupom ativo: <strong>{carrinho.cupomCodigo}</strong></span>
                <button type="button" className="link-sublinhado" style={{ border: 0, background: 'none', cursor: 'pointer' }} onClick={() => void removerCupom()}>
                  Remover
                </button>
              </div>
            )}

            <div className="linha-resumo">
              <span>Produtos ({carrinho.quantidadeTotalPecas} peças)</span>
              <span>{formatarMoeda(carrinho.subtotalProdutos)}</span>
            </div>

            {carrinho.valorDesconto > 0 && (
              <div className="linha-resumo">
                <span>Desconto</span>
                <span>- {formatarMoeda(carrinho.valorDesconto)}</span>
              </div>
            )}

            <div className="linha-resumo total">
              <span>Subtotal (sem frete)</span>
              <strong>{formatarMoeda(carrinho.totalComDescontoSemFrete)}</strong>
            </div>

            <form onSubmit={calcularFreteSacola} style={{ marginTop: '14px', paddingTop: '14px', borderTop: '1px solid var(--cor-cinza-200)' }}>
              <span style={{ display: 'inline-flex', alignItems: 'center', gap: '6px', marginBottom: '8px' }}>
                <Truck size={14} /> CALCULAR FRETE PELO CEP
              </span>
              <div style={{ display: 'flex', gap: '8px' }}>
                <input
                  type="text"
                  value={cepFrete}
                  onChange={(e) => setCepFrete(e.target.value)}
                  placeholder="00000-000"
                  style={{ flex: 1, padding: '10px', border: '1px solid var(--cor-cinza-300)' }}
                />
                <button type="submit" className="chip" disabled={cotandoFrete}>
                  {cotandoFrete ? '...' : 'Calcular'}
                </button>
              </div>
              {cotacaoFrete && (
                <div style={{ marginTop: '10px', fontSize: '12px' }}>
                  {cotacaoFrete.cidade && (
                    <p style={{ margin: '0 0 6px', fontWeight: 600 }}>
                      Destino: {cotacaoFrete.cidade}/{cotacaoFrete.estado}
                    </p>
                  )}
                  {cotacaoFrete.opcoes.length > 0 ? (
                    cotacaoFrete.opcoes.map((op) => (
                      <div key={op.regraFreteId ?? op.codigoServicoExterno ?? op.nome} className="linha-resumo" style={{ fontSize: '12px' }}>
                        <span>
                          {op.nome} ({op.prazoEstimadoDias}d)
                        </span>
                        <strong>{op.freteGratis ? 'GRÁTIS' : formatarMoeda(op.valor)}</strong>
                      </div>
                    ))
                  ) : (
                    <p style={{ margin: 0, color: 'var(--cor-cinza-600)' }}>
                      {cotacaoFrete.aviso ?? 'Nenhuma modalidade configurada para este CEP.'}
                    </p>
                  )}
                </div>
              )}
            </form>

            {!carrinho.atingiuPedidoMinimo ? (
              <button type="button" className="botao-escuro" disabled style={{ width: '100%', opacity: 0.45, cursor: 'not-allowed', marginTop: '16px' }}>
                FALTAM {formatarMoeda(carrinho.valorFaltanteParaMinimo)} PARA FINALIZAR
              </button>
            ) : !estaAutenticado ? (
              <Link to="/entrar" className="botao-escuro" style={{ width: '100%', marginTop: '16px' }}>
                ENTRAR PARA FINALIZAR COMPRA
              </Link>
            ) : !cliente?.podeVisualizarPrecosAtacado ? (
              <Link to="/minha-conta" className="botao-escuro" style={{ width: '100%', marginTop: '16px' }}>
                CADASTRO AGUARDANDO APROVAÇÃO
              </Link>
            ) : (
              <Link to="/checkout" className="botao-escuro" style={{ width: '100%', marginTop: '16px' }}>
                IR PARA O CHECKOUT
              </Link>
            )}
          </aside>
        </div>
      )}
    </div>
  );
}
