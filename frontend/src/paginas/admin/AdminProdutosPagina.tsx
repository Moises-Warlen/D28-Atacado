import { ChangeEvent, FormEvent, useEffect, useState } from 'react';
import { ImagePlus, Layers } from 'lucide-react';
import {
  adicionarImagemProdutoAdminApi,
  adicionarVariacaoProdutoAdminApi,
  alternarAtivoProdutoAdminApi,
  criarCategoriaAdminApi,
  criarProdutoAdminApi,
  listarCategoriasAdminApi,
  listarProdutosAdminApi,
} from '@/servicos/adminServico';
import { Categoria, ProdutoCard } from '@/tipagens/catalogo';
import { formatarMoeda } from '@/utilitarios/formatacao';
import { comprimirImagemParaDataUrl } from '@/utilitarios/imagemUpload';

export function AdminProdutosPagina() {
  const [produtos, setProdutos] = useState<ProdutoCard[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);

  // Nova categoria
  const [nomeCat, setNomeCat] = useState('');

  // Novo produto + foto
  const [nome, setNome] = useState('');
  const [descricao, setDescricao] = useState('');
  const [codigoSku, setCodigoSku] = useState('');
  const [categoriaId, setCategoriaId] = useState('');
  const [precoAtacado, setPrecoAtacado] = useState('19.90');
  const [precoPromocional, setPrecoPromocional] = useState('');
  const [estoque, setEstoque] = useState('20');
  const [fotoUrlNova, setFotoUrlNova] = useState('');
  const [emOferta, setEmOferta] = useState(false);

  // Gerenciar foto e grade de produto existente
  const [produtoSelecionado, setProdutoSelecionado] = useState<ProdutoCard | null>(null);
  const [fotoUrlExtra, setFotoUrlExtra] = useState('');
  const [varCor, setVarCor] = useState('Preto');
  const [varTamanho, setVarTamanho] = useState('G');
  const [varEstoque, setVarEstoque] = useState('15');
  const [salvandoExtra, setSalvandoExtra] = useState(false);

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

  async function selecionarArquivoFoto(e: ChangeEvent<HTMLInputElement>, destino: 'novo' | 'existente') {
    const arquivo = e.target.files?.[0];
    if (!arquivo) return;
    setErro(null);
    try {
      const dataUrl = await comprimirImagemParaDataUrl(arquivo);
      if (destino === 'novo') setFotoUrlNova(dataUrl);
      else setFotoUrlExtra(dataUrl);
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao processar foto.');
    }
  }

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
      const promo = precoPromocional.trim() ? Number(precoPromocional) : null;
      const criado = await criarProdutoAdminApi({
        nome,
        descricao,
        codigoSku,
        categoriaId: categoriaId || null,
        precoAtacado: Number(precoAtacado),
        precoPromocional: promo,
        estoque: Number(estoque),
        destaque: true,
        lancamento: true,
        emOferta: emOferta || promo !== null,
      });

      if (fotoUrlNova.trim()) {
        await adicionarImagemProdutoAdminApi(criado.id, fotoUrlNova.trim(), nome, true);
      }

      setNome('');
      setDescricao('');
      setCodigoSku('');
      setPrecoPromocional('');
      setFotoUrlNova('');
      setEmOferta(false);
      setSucesso('Produto e foto cadastrados com sucesso.');
      await carregar();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao cadastrar produto.');
    }
  }

  async function salvarFotoProdutoExistente(e: FormEvent) {
    e.preventDefault();
    if (!produtoSelecionado || !fotoUrlExtra.trim()) return;
    setErro(null);
    setSucesso(null);
    setSalvandoExtra(true);
    try {
      await adicionarImagemProdutoAdminApi(
        produtoSelecionado.id,
        fotoUrlExtra.trim(),
        produtoSelecionado.nome,
        true
      );
      setFotoUrlExtra('');
      setSucesso(`Foto principal adicionada em "${produtoSelecionado.nome}".`);
      await carregar();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao enviar foto.');
    } finally {
      setSalvandoExtra(false);
    }
  }

  async function salvarVariacaoExistente(e: FormEvent) {
    e.preventDefault();
    if (!produtoSelecionado) return;
    setErro(null);
    setSucesso(null);
    setSalvandoExtra(true);
    try {
      await adicionarVariacaoProdutoAdminApi(
        produtoSelecionado.id,
        varCor,
        varTamanho,
        Number(varEstoque)
      );
      setSucesso(`Variação ${varCor} / ${varTamanho} adicionada em "${produtoSelecionado.nome}".`);
      await carregar();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao adicionar variação.');
    } finally {
      setSalvandoExtra(false);
    }
  }

  return (
    <section>
      <span className="etiqueta-secao">CATÁLOGO, FOTOS E ESTOQUE</span>
      <h1 style={{ fontFamily: 'var(--fonte-titulo)', fontSize: '38px', fontWeight: 900, textTransform: 'uppercase', margin: '6px 0 18px' }}>
        Produtos, Fotos e Categorias
      </h1>

      {erro && <div className="alerta-erro">{erro}</div>}
      {sucesso && <div className="alerta-sucesso">{sucesso}</div>}

      <div className="conta-grade" style={{ marginBottom: '24px' }}>
        <form onSubmit={salvarProduto} className="admin-cartao formulario-pilha">
          <span>CADASTRAR NOVO PRODUTO COM FOTO</span>
          <label className="campo">
            <span>Nome</span>
            <input required value={nome} onChange={(e) => setNome(e.target.value)} placeholder="Ex.: Camiseta Oversized DZ8" />
          </label>
          <div className="formulario-grade-2">
            <label className="campo">
              <span>Código SKU</span>
              <input required value={codigoSku} onChange={(e) => setCodigoSku(e.target.value.toUpperCase())} placeholder="Ex.: DZ8-001" />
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
          <div className="formulario-grade-3">
            <label className="campo">
              <span>Preço atacado (R$)</span>
              <input type="number" step="0.01" min="0.01" required value={precoAtacado} onChange={(e) => setPrecoAtacado(e.target.value)} />
            </label>
            <label className="campo">
              <span>Preço promo (opcional)</span>
              <input type="number" step="0.01" min="0.01" value={precoPromocional} onChange={(e) => setPrecoPromocional(e.target.value)} placeholder="Desconto" />
            </label>
            <label className="campo">
              <span>Estoque inicial</span>
              <input type="number" min="0" required value={estoque} onChange={(e) => setEstoque(e.target.value)} />
            </label>
          </div>

          <div className="formulario-grade-2">
            <label className="campo">
              <span>Enviar foto do celular / PC</span>
              <input type="file" accept="image/*" onChange={(e) => void selecionarArquivoFoto(e, 'novo')} />
            </label>
            <label className="campo">
              <span>Ou colar link da foto (URL)</span>
              <input
                value={fotoUrlNova.startsWith('data:') ? '' : fotoUrlNova}
                onChange={(e) => setFotoUrlNova(e.target.value)}
                placeholder="https://..."
              />
            </label>
          </div>

          {fotoUrlNova && (
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <img
                src={fotoUrlNova}
                alt="Prévia da foto"
                style={{ width: '72px', height: '72px', objectFit: 'cover', border: '1px solid var(--cor-cinza-300)' }}
              />
              <button type="button" className="chip" onClick={() => setFotoUrlNova('')}>
                Remover foto selecionada
              </button>
            </div>
          )}

          <label className="campo">
            <span>Descrição</span>
            <textarea rows={2} value={descricao} onChange={(e) => setDescricao(e.target.value)} />
          </label>

          <label className="checkbox-lgpd">
            <input type="checkbox" checked={emOferta} onChange={(e) => setEmOferta(e.target.checked)} />
            <span>Destacar na seção de Ofertas</span>
          </label>

          <button type="submit" className="botao-escuro">
            SALVAR PRODUTO
          </button>
        </form>

        <div className="formulario-pilha">
          <form onSubmit={salvarCategoria} className="admin-cartao formulario-pilha">
            <span>NOVA CATEGORIA CONFIGURÁVEL</span>
            <label className="campo">
              <span>Nome da categoria</span>
              <input required value={nomeCat} onChange={(e) => setNomeCat(e.target.value)} placeholder="Ex.: Jaquetas" />
            </label>
            <button type="submit" className="botao-escuro">
              ADICIONAR CATEGORIA
            </button>
            <div style={{ marginTop: '8px' }}>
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

          {produtoSelecionado && (
            <div className="admin-cartao formulario-pilha" style={{ borderColor: 'var(--cor-preto-absoluto)' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <span>GERENCIAR FOTO E GRADE: {produtoSelecionado.nome}</span>
                <button type="button" className="chip" onClick={() => setProdutoSelecionado(null)}>
                  Fechar
                </button>
              </div>

              <form onSubmit={salvarFotoProdutoExistente} className="formulario-pilha">
                <label className="campo">
                  <span>Enviar nova foto principal (PC ou celular)</span>
                  <input type="file" accept="image/*" onChange={(e) => void selecionarArquivoFoto(e, 'existente')} />
                </label>
                <label className="campo">
                  <span>Ou colar URL da foto</span>
                  <input
                    value={fotoUrlExtra.startsWith('data:') ? '' : fotoUrlExtra}
                    onChange={(e) => setFotoUrlExtra(e.target.value)}
                    placeholder="https://..."
                  />
                </label>
                {fotoUrlExtra && (
                  <img
                    src={fotoUrlExtra}
                    alt="Prévia"
                    style={{ width: '80px', height: '80px', objectFit: 'cover', border: '1px solid var(--cor-cinza-300)' }}
                  />
                )}
                <button type="submit" className="botao-escuro" disabled={salvandoExtra || !fotoUrlExtra}>
                  <ImagePlus size={15} /> SALVAR FOTO NO PRODUTO
                </button>
              </form>

              <hr style={{ border: 0, borderTop: '1px solid var(--cor-cinza-200)', margin: '6px 0' }} />

              <form onSubmit={salvarVariacaoExistente} className="formulario-pilha">
                <span>ADICIONAR COR / TAMANHO / ESTOQUE</span>
                <div className="formulario-grade-3">
                  <label className="campo">
                    <span>Cor</span>
                    <input required value={varCor} onChange={(e) => setVarCor(e.target.value)} />
                  </label>
                  <label className="campo">
                    <span>Tamanho</span>
                    <input required value={varTamanho} onChange={(e) => setVarTamanho(e.target.value.toUpperCase())} />
                  </label>
                  <label className="campo">
                    <span>Estoque</span>
                    <input type="number" min="0" required value={varEstoque} onChange={(e) => setVarEstoque(e.target.value)} />
                  </label>
                </div>
                <button type="submit" className="chip" disabled={salvandoExtra}>
                  <Layers size={14} /> Adicionar variação
                </button>
              </form>
            </div>
          )}
        </div>
      </div>

      <div className="admin-cartao">
        <span>PRODUTOS CADASTRADOS ({produtos.length})</span>
        <div style={{ overflowX: 'auto', marginTop: '14px' }}>
          <table className="tabela-admin">
            <thead>
              <tr>
                <th>Foto</th>
                <th>SKU</th>
                <th>Produto</th>
                <th>Preço Atacado</th>
                <th>Estoque</th>
                <th>Ações</th>
              </tr>
            </thead>
            <tbody>
              {produtos.map((p) => (
                <tr key={p.id}>
                  <td>
                    {p.imagemPrincipalUrl ? (
                      <img
                        src={p.imagemPrincipalUrl}
                        alt={p.nome}
                        style={{ width: '44px', height: '44px', objectFit: 'cover', border: '1px solid var(--cor-cinza-200)' }}
                      />
                    ) : (
                      <span className="selo-cinza">Sem foto</span>
                    )}
                  </td>
                  <td>{p.codigoSku}</td>
                  <td>
                    <strong>{p.nome}</strong>
                    <br />
                    <small>{p.categoriaNome ?? '—'}</small>
                  </td>
                  <td>
                    {p.precoPromocional ? (
                      <>
                        <s style={{ color: '#737373', fontSize: '11px' }}>{formatarMoeda(p.precoAtacado ?? 0)}</s>
                        <br />
                        <strong>{formatarMoeda(p.precoPromocional)}</strong>
                      </>
                    ) : p.precoAtacado != null ? (
                      formatarMoeda(p.precoAtacado)
                    ) : (
                      '—'
                    )}
                  </td>
                  <td>{p.estoqueDisponivel}</td>
                  <td style={{ display: 'flex', gap: '6px', flexWrap: 'wrap' }}>
                    <button
                      type="button"
                      className="chip ativo"
                      onClick={() => {
                        setProdutoSelecionado(p);
                        setFotoUrlExtra('');
                        window.scrollTo({ top: 0, behavior: 'smooth' });
                      }}
                    >
                      Fotos / Grade
                    </button>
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
