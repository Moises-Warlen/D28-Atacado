import { FormEvent, useEffect, useState } from 'react';
import {
  atualizarPromocaoProdutoAdminApi,
  criarCupomAdminApi,
  CupomAdmin,
  desativarCupomAdminApi,
  listarCuponsAdminApi,
  listarProdutosAdminApi,
} from '@/servicos/adminServico';
import { ProdutoCard } from '@/tipagens/catalogo';
import { formatarMoeda } from '@/utilitarios/formatacao';

export function AdminDescontosPagina() {
  const [cupons, setCupons] = useState<CupomAdmin[]>([]);
  const [produtos, setProdutos] = useState<ProdutoCard[]>([]);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);

  // Form cupom
  const [codigo, setCodigo] = useState('');
  const [descricao, setDescricao] = useState('');
  const [tipoDesconto, setTipoDesconto] = useState<'Percentual' | 'ValorFixo'>('Percentual');
  const [valorDesconto, setValorDesconto] = useState('10');
  const [valorMinimoProdutos, setValorMinimoProdutos] = useState('150');
  const [diasValidade, setDiasValidade] = useState('30');
  const [limiteUsos, setLimiteUsos] = useState('');

  // Form desconto direto em produto
  const [produtoPromoId, setProdutoPromoId] = useState('');
  const [precoPromoValor, setPrecoPromoValor] = useState('');

  async function carregar() {
    try {
      const [c, p] = await Promise.all([listarCuponsAdminApi(), listarProdutosAdminApi()]);
      setCupons(c);
      setProdutos(p.itens);
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : 'Erro ao carregar cupons e produtos.');
    }
  }

  useEffect(() => {
    void carregar();
  }, []);

  async function salvarCupom(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setSucesso(null);
    try {
      const agora = new Date();
      const fim = new Date(agora.getTime() + Math.max(1, Number(diasValidade)) * 24 * 60 * 60 * 1000);
      await criarCupomAdminApi({
        codigo: codigo.trim().toUpperCase(),
        descricao: descricao.trim() || `Cupom ${codigo.trim().toUpperCase()}`,
        tipoDesconto,
        valorDesconto: Number(valorDesconto),
        valorMinimoProdutos: Number(valorMinimoProdutos),
        validoDeUtc: agora.toISOString(),
        validoAteUtc: fim.toISOString(),
        limiteUsosTotal: limiteUsos.trim() ? Number(limiteUsos) : null,
      });
      setCodigo('');
      setDescricao('');
      setSucesso('Cupom de desconto criado com sucesso!');
      await carregar();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Não foi possível criar o cupom.');
    }
  }

  async function aplicarPromocaoProduto(e: FormEvent) {
    e.preventDefault();
    if (!produtoPromoId) return;
    setErro(null);
    setSucesso(null);
    try {
      const valor = precoPromoValor.trim() ? Number(precoPromoValor) : null;
      await atualizarPromocaoProdutoAdminApi(produtoPromoId, valor, valor !== null);
      setPrecoPromoValor('');
      setSucesso(valor !== null ? 'Preço promocional aplicado ao produto!' : 'Promoção removida do produto.');
      await carregar();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao atualizar promoção do produto.');
    }
  }

  return (
    <section>
      <span className="etiqueta-secao">PROMOÇÕES E CAMPANHAS • DZ8 ATACADO</span>
      <h1 style={{ fontFamily: 'var(--fonte-titulo)', fontSize: '38px', fontWeight: 900, textTransform: 'uppercase', margin: '6px 0 18px' }}>
        Cupons e Descontos
      </h1>

      {erro && <div className="alerta-erro">{erro}</div>}
      {sucesso && <div className="alerta-sucesso">{sucesso}</div>}

      <div className="conta-grade" style={{ marginBottom: '24px' }}>
        <form onSubmit={salvarCupom} className="admin-cartao formulario-pilha">
          <span>CRIAR CUPOM DE DESCONTO PARA A SACOLA</span>
          <div className="formulario-grade-2">
            <label className="campo">
              <span>Código do cupom</span>
              <input required value={codigo} onChange={(e) => setCodigo(e.target.value.toUpperCase())} placeholder="Ex.: DZ810" />
            </label>
            <label className="campo">
              <span>Tipo de desconto</span>
              <select value={tipoDesconto} onChange={(e) => setTipoDesconto(e.target.value as typeof tipoDesconto)}>
                <option value="Percentual">Percentual (%)</option>
                <option value="ValorFixo">Valor Fixo (R$)</option>
              </select>
            </label>
          </div>

          <div className="formulario-grade-3">
            <label className="campo">
              <span>{tipoDesconto === 'Percentual' ? 'Desconto (%)' : 'Desconto (R$)'}</span>
              <input type="number" step="0.01" min="0.01" required value={valorDesconto} onChange={(e) => setValorDesconto(e.target.value)} />
            </label>
            <label className="campo">
              <span>Pedido mínimo (R$)</span>
              <input type="number" step="0.01" min="0" required value={valorMinimoProdutos} onChange={(e) => setValorMinimoProdutos(e.target.value)} />
            </label>
            <label className="campo">
              <span>Validade (dias)</span>
              <input type="number" min="1" required value={diasValidade} onChange={(e) => setDiasValidade(e.target.value)} />
            </label>
          </div>

          <div className="formulario-grade-2">
            <label className="campo">
              <span>Descrição</span>
              <input value={descricao} onChange={(e) => setDescricao(e.target.value)} placeholder="Ex.: 10% OFF no atacado" />
            </label>
            <label className="campo">
              <span>Limite de usos (opcional)</span>
              <input type="number" min="1" value={limiteUsos} onChange={(e) => setLimiteUsos(e.target.value)} placeholder="Ilimitado" />
            </label>
          </div>

          <button type="submit" className="botao-escuro">
            CRIAR CUPOM DE DESCONTO
          </button>
        </form>

        <form onSubmit={aplicarPromocaoProduto} className="admin-cartao formulario-pilha">
          <span>APLICAR DESCONTO DIRETO EM PRODUTO (OFERTA)</span>
          <label className="campo">
            <span>Escolha o produto</span>
            <select required value={produtoPromoId} onChange={(e) => setProdutoPromoId(e.target.value)}>
              <option value="">Selecione um produto...</option>
              {produtos.map((p) => (
                <option key={p.id} value={p.id}>
                  {p.nome} — Atual: {formatarMoeda(p.precoAtacado ?? 0)}
                  {p.precoPromocional ? ` (Promo: ${formatarMoeda(p.precoPromocional)})` : ''}
                </option>
              ))}
            </select>
          </label>
          <label className="campo">
            <span>Novo preço promocional (R$) — deixe vazio para remover desconto</span>
            <input
              type="number"
              step="0.01"
              min="0.01"
              value={precoPromoValor}
              onChange={(e) => setPrecoPromoValor(e.target.value)}
              placeholder="Ex.: 12.90"
            />
          </label>
          <button type="submit" className="botao-escuro">
            APLICAR PREÇO PROMOCIONAL
          </button>
        </form>
      </div>

      <section className="admin-cartao" style={{ overflowX: 'auto' }}>
        <span>CUPONS CADASTRADOS ({cupons.length})</span>
        {cupons.length === 0 ? (
          <p>Nenhum cupom cadastrado ainda. Crie o primeiro cupom acima!</p>
        ) : (
          <table className="tabela-admin" style={{ marginTop: '12px' }}>
            <thead>
              <tr>
                <th>Código</th>
                <th>Desconto</th>
                <th>Mínimo</th>
                <th>Usos</th>
                <th>Status</th>
                <th>Ação</th>
              </tr>
            </thead>
            <tbody>
              {cupons.map((c) => (
                <tr key={c.id}>
                  <td>
                    <strong>{c.codigo}</strong>
                    <br />
                    <small>{c.descricao}</small>
                  </td>
                  <td>
                    {c.tipoDesconto === 'Percentual'
                      ? `${c.valorDesconto}%`
                      : formatarMoeda(c.valorDesconto)}
                  </td>
                  <td>{formatarMoeda(c.valorMinimoProdutos)}</td>
                  <td>
                    {c.usosAtuais} / {c.limiteUsosTotal ?? '∞'}
                  </td>
                  <td>
                    <span className="selo-cinza">{c.ativo ? 'Ativo' : 'Inativo'}</span>
                  </td>
                  <td>
                    {c.ativo && (
                      <button
                        type="button"
                        className="chip"
                        onClick={async () => {
                          await desativarCupomAdminApi(c.id);
                          setSucesso(`Cupom ${c.codigo} desativado.`);
                          await carregar();
                        }}
                      >
                        Desativar
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>
    </section>
  );
}
