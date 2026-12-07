import { useEffect, useMemo, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ArrowLeft, Lock, PackageCheck } from 'lucide-react';
import { obterProdutoPorSlugApi } from '@/servicos/catalogoServico';
import { ProdutoDetalhe } from '@/tipagens/catalogo';
import { CartaoProduto } from '@/componentes/catalogo/CartaoProduto';
import { formatarMoeda } from '@/utilitarios/formatacao';
import { useAutenticacao } from '@/hooks/useAutenticacao';
import logoOficial from '@/recursos/logo-d28.jpeg';

export function ProdutoDetalhePagina() {
  const { slug = '' } = useParams();
  const { cliente } = useAutenticacao();

  const [produto, setProduto] = useState<ProdutoDetalhe | null>(null);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState<string | null>(null);
  const [imagemAtiva, setImagemAtiva] = useState<string | null>(null);
  const [corSelecionada, setCorSelecionada] = useState<string>('');
  const [tamanhoSelecionado, setTamanhoSelecionado] = useState<string>('');

  useEffect(() => {
    let ativo = true;
    setCarregando(true);
    setErro(null);

    obterProdutoPorSlugApi(slug)
      .then((dados) => {
        if (!ativo) return;
        setProduto(dados);
        setImagemAtiva(dados.imagens[0]?.url ?? null);
        const primeira = dados.variacoes[0];
        setCorSelecionada(primeira?.cor ?? '');
        setTamanhoSelecionado(primeira?.tamanho ?? '');
      })
      .catch((e: unknown) => {
        if (ativo) setErro(e instanceof Error ? e.message : 'Produto não encontrado.');
      })
      .finally(() => {
        if (ativo) setCarregando(false);
      });

    return () => {
      ativo = false;
    };
  }, [slug, cliente?.status]);

  const cores = useMemo(
    () => Array.from(new Set(produto?.variacoes.map((v) => v.cor) ?? [])),
    [produto]
  );

  const tamanhosDaCor = useMemo(
    () =>
      produto?.variacoes.filter((v) => !corSelecionada || v.cor === corSelecionada) ?? [],
    [produto, corSelecionada]
  );

  const variacaoAtual = useMemo(
    () =>
      produto?.variacoes.find(
        (v) => v.cor === corSelecionada && v.tamanho === tamanhoSelecionado
      ) ?? null,
    [produto, corSelecionada, tamanhoSelecionado]
  );

  if (carregando) {
    return (
      <div className="conteiner secao-loja">
        <p className="texto-estado">Carregando detalhes do produto...</p>
      </div>
    );
  }

  if (erro || !produto) {
    return (
      <div className="conteiner secao-loja">
        <div className="cartao-informativo">
          <h1>Produto não encontrado</h1>
          <p>{erro ?? 'O item solicitado não está disponível no catálogo.'}</p>
          <Link to="/catalogo" className="botao-escuro">
            <ArrowLeft size={15} /> VOLTAR AO CATÁLOGO
          </Link>
        </div>
      </div>
    );
  }

  const precoExibido = variacaoAtual?.precoFinalAtacado ?? produto.precoVigente;
  const estoqueExibido = variacaoAtual?.estoque ?? produto.estoqueDisponivel;

  return (
    <div className="conteiner secao-loja">
      <Link to="/catalogo" className="link-voltar">
        <ArrowLeft size={15} /> Voltar para o catálogo
      </Link>

      <div className="produto-detalhe-grade">
        <div className="produto-galeria">
          <div className="produto-foto-principal">
            {imagemAtiva ? (
              <img src={imagemAtiva} alt={produto.nome} />
            ) : (
              <div className="cartao-produto-placeholder" style={{ minHeight: '420px' }}>
                <img src={logoOficial} alt="D28 Atacado" />
                <span>{produto.categoriaNome ?? 'D28 ATACADO'}</span>
              </div>
            )}
          </div>

          {produto.imagens.length > 1 && (
            <div className="produto-miniaturas">
              {produto.imagens.map((img) => (
                <button
                  key={img.id}
                  type="button"
                  className={imagemAtiva === img.url ? 'miniatura ativa' : 'miniatura'}
                  onClick={() => setImagemAtiva(img.url)}
                >
                  <img src={img.url} alt={img.textoAlternativo} />
                </button>
              ))}
            </div>
          )}
        </div>

        <div className="produto-detalhe-info">
          <div className="cartao-produto-meta">
            <span>{produto.categoriaNome ?? 'Atacado'}</span>
            <span>SKU {variacaoAtual?.codigoSkuVariacao ?? produto.codigoSku}</span>
          </div>

          <h1>{produto.nome}</h1>

          {produto.ehDemonstrativo && (
            <span className="selo-cinza" style={{ alignSelf: 'flex-start' }}>
              DADO DEMONSTRATIVO DE DESENVOLVIMENTO
            </span>
          )}

          <div className="bloco-preco-detalhe">
            {produto.precoOcultoPorAprovacao || precoExibido == null ? (
              <div className="caixa-aprovacao-necessaria">
                <Lock size={18} />
                <div>
                  <strong>Preços exclusivos para clientes aprovados no atacado</strong>
                  <p>
                    Faça login com sua conta aprovada ou solicite seu cadastro atacado D28 para
                    visualizar valores e montar seu pedido.
                  </p>
                  <div style={{ display: 'flex', gap: '10px', flexWrap: 'wrap', marginTop: '12px' }}>
                    <Link to="/entrar" className="botao-escuro">
                      ENTRAR NA CONTA
                    </Link>
                    <Link to="/cadastro" className="chip">
                      SOLICITAR CADASTRO
                    </Link>
                  </div>
                </div>
              </div>
            ) : (
              <div>
                {produto.precoPromocional && produto.precoAtacado && (
                  <s className="preco-antigo">{formatarMoeda(produto.precoAtacado)}</s>
                )}
                <strong className="preco-vigente" style={{ fontSize: '32px' }}>
                  {formatarMoeda(precoExibido)}
                </strong>
                <small>Preço de atacado por peça • Pedido mínimo de R$ 150,00 em produtos</small>
              </div>
            )}
          </div>

          {cores.length > 0 && (
            <div className="seletor-variacao">
              <label>Cor: <strong>{corSelecionada}</strong></label>
              <div className="filtros-chips">
                {cores.map((cor) => (
                  <button
                    key={cor}
                    type="button"
                    className={corSelecionada === cor ? 'chip ativo' : 'chip'}
                    onClick={() => {
                      setCorSelecionada(cor);
                      const primeiroTam = produto.variacoes.find((v) => v.cor === cor)?.tamanho ?? '';
                      setTamanhoSelecionado(primeiroTam);
                    }}
                  >
                    {cor}
                  </button>
                ))}
              </div>
            </div>
          )}

          {tamanhosDaCor.length > 0 && (
            <div className="seletor-variacao">
              <label>Tamanho: <strong>{tamanhoSelecionado}</strong></label>
              <div className="filtros-chips">
                {tamanhosDaCor.map((v) => (
                  <button
                    key={v.id}
                    type="button"
                    disabled={v.estoque <= 0}
                    className={tamanhoSelecionado === v.tamanho ? 'chip ativo' : 'chip'}
                    onClick={() => setTamanhoSelecionado(v.tamanho)}
                  >
                    {v.tamanho} ({v.estoque})
                  </button>
                ))}
              </div>
            </div>
          )}

          <div className="estoque-status">
            <PackageCheck size={16} />
            <span>
              {estoqueExibido > 0
                ? `${estoqueExibido} unidade(s) em estoque para esta seleção`
                : 'Sem estoque disponível nesta variação'}
            </span>
          </div>

          {!produto.precoOcultoPorAprovacao && (
            <Link to="/sacola" className="botao-escuro" style={{ width: '100%' }}>
              IR PARA A SACOLA (CARRINHO PERSISTIDO NA FASE 5)
            </Link>
          )}

          <div className="descricao-produto">
            <h3>Descrição do Produto</h3>
            <p>{produto.descricao}</p>
          </div>
        </div>
      </div>

      {produto.relacionados.length > 0 && (
        <section style={{ marginTop: '64px' }}>
          <div className="secao-cabecalho">
            <div>
              <span className="etiqueta-secao">COMBINE SEU PEDIDO</span>
              <h2>
                PRODUTOS <em>RELACIONADOS</em>
              </h2>
            </div>
          </div>
          <div className="grade-produtos">
            {produto.relacionados.map((rel) => (
              <CartaoProduto key={rel.id} produto={rel} />
            ))}
          </div>
        </section>
      )}
    </div>
  );
}
