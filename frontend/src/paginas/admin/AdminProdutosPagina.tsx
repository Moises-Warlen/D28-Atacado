import { FormEvent, useEffect, useState } from 'react';
import {
  alternarAtivoProdutoAdminApi,
  criarCategoriaAdminApi,
  criarProdutoAdminApi,
  listarCategoriasAdminApi,
  listarProdutosAdminApi,
} from '@/servicos/adminServico';
import { Categoria, ProdutoCard } from '@/tipagens/catalogo';
import { formatarMoeda } from '@/utilitarios/formatacao';

export function AdminProdutosPagina() {
  const [produtos, setProdutos] = useState<ProdutoCard[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);

  const [nomeCat, setNomeCat] = useState('');
  const [nome, setNome] = useState('');
  const [descricao, setDescricao] = useState('');
  const [codigoSku, setCodigoSku] = useState('');
  const [categoriaId, setCategoriaId] = useState('');
  const [precoAtacado, setPrecoAtacado] = useState('49.90');
  const [estoque, setEstoque] = useState('20');

  async function carregar() {
    try {
      const [p, c] = await Promise.all([listarProdutosAdminApi(), listarCategoriasAdminApi()]);
      setProdutos(p.itens);
      setCategorias(c);
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : 'Erro ao carregar catálogo.');
    }
  }

  useEffect(() => {
    void carregar();
  }, []);

  async function salvarCategoria(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setSucesso(null);
    try {
      await criarCategoriaAdminApi(nomeCat, '');
      setNomeCat('');
      setSucesso('Categoria criada com sucesso.');
      await carregar();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao criar categoria.');
    }
  }

  async function salvarProduto(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setSucesso(null);
    try {
      await criarProdutoAdminApi({
        nome,
        descricao,
        codigoSku,
        categoriaId: categoriaId || null,
        precoAtacado: Number(precoAtacado),
        estoque: Number(estoque),
        destaque: true,
        lancamento: true,
      });
      setNome('');
      setDescricao('');
      setCodigoSku('');
      setSucesso('Produto cadastrado com sucesso.');
      await carregar();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao cadastrar produto.');
    }
  }

  return (
    <section>
      <span className="etiqueta-secao">CATÁLOGO E ESTOQUE</span>
      <h1 style={{ fontFamily: 'var(--fonte-titulo)', fontSize: '38px', fontWeight: 900, textTransform: 'uppercase', margin: '6px 0 18px' }}>
        Produtos e Categorias
      </h1>

      {erro && <div className="alerta-erro">{erro}</div>}
      {sucesso && <div className="alerta-sucesso">{sucesso}</div>}

      <div className="conta-grade" style={{ marginBottom: '24px' }}>
        <form onSubmit={salvarProduto} className="admin-cartao formulario-pilha">
          <span>CADASTRAR NOVO PRODUTO</span>
          <label className="campo">
            <span>Nome</span>
            <input required value={nome} onChange={(e) => setNome(e.target.value)} />
          </label>
          <div className="formulario-grade-2">
            <label className="campo">
              <span>Código SKU</span>
              <input required value={codigoSku} onChange={(e) => setCodigoSku(e.target.value.toUpperCase())} />
            </label>
            <label className="campo">
              <span>Categoria</span>
              <select value={categoriaId} onChange={(e) => setCategoriaId(e.target.value)}>
                <option value="">Sem categoria</option>
                {categorias.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.nome}
                  </option>
                ))}
              </select>
            </label>
          </div>
          <div className="formulario-grade-2">
            <label className="campo">
              <span>Preço atacado (R$)</span>
              <input type="number" step="0.01" min="0.01" required value={precoAtacado} onChange={(e) => setPrecoAtacado(e.target.value)} />
            </label>
            <label className="campo">
              <span>Estoque inicial</span>
              <input type="number" min="0" required value={estoque} onChange={(e) => setEstoque(e.target.value)} />
            </label>
          </div>
          <label className="campo">
            <span>Descrição</span>
            <textarea rows={2} value={descricao} onChange={(e) => setDescricao(e.target.value)} />
          </label>
          <button type="submit" className="botao-escuro">
            SALVAR PRODUTO
          </button>
        </form>

        <form onSubmit={salvarCategoria} className="admin-cartao formulario-pilha">
          <span>NOVA CATEGORIA CONFIGURÁVEL</span>
          <label className="campo">
            <span>Nome da categoria</span>
            <input required value={nomeCat} onChange={(e) => setNomeCat(e.target.value)} placeholder="Ex.: Jaquetas" />
          </label>
          <button type="submit" className="botao-escuro">
            ADICIONAR CATEGORIA
          </button>
          <div style={{ marginTop: '12px' }}>
            <span>CATEGORIAS ATUAIS ({categorias.length})</span>
            <div className="filtros-chips" style={{ marginTop: '10px', marginBottom: 0 }}>
              {categorias.map((c) => (
                <span key={c.id} className="selo-cinza">
                  {c.nome}
                </span>
              ))}
            </div>
          </div>
        </form>
      </div>

      <div className="admin-cartao">
        <span>PRODUTOS CADASTRADOS ({produtos.length})</span>
        <div style={{ overflowX: 'auto', marginTop: '14px' }}>
          <table className="tabela-admin">
            <thead>
              <tr>
                <th>SKU</th>
                <th>Produto</th>
                <th>Categoria</th>
                <th>Preço Atacado</th>
                <th>Estoque</th>
                <th>Ações</th>
              </tr>
            </thead>
            <tbody>
              {produtos.map((p) => (
                <tr key={p.id}>
                  <td>{p.codigoSku}</td>
                  <td>{p.nome}</td>
                  <td>{p.categoriaNome ?? '—'}</td>
                  <td>{p.precoAtacado != null ? formatarMoeda(p.precoAtacado) : '—'}</td>
                  <td>{p.estoqueDisponivel}</td>
                  <td style={{ display: 'flex', gap: '6px' }}>
                    <button
                      type="button"
                      className="chip"
                      onClick={() => void alternarAtivoProdutoAdminApi(p.id, true).then(carregar)}
                    >
                      Ativar
                    </button>
                    <button
                      type="button"
                      className="chip"
                      onClick={() => void alternarAtivoProdutoAdminApi(p.id, false).then(carregar)}
                    >
                      Desativar
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </section>
  );
}
