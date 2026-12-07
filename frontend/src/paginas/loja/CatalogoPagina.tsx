import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { listarCategoriasApi, listarProdutosApi } from '@/servicos/catalogoServico';
import { Categoria, PaginaResultado, ProdutoCard } from '@/tipagens/catalogo';
import { CartaoProduto } from '@/componentes/catalogo/CartaoProduto';
import { useAutenticacao } from '@/hooks/useAutenticacao';

export function CatalogoPagina() {
  const [params, setParams] = useSearchParams();
  const { cliente } = useAutenticacao();

  const categoria = params.get('categoria') ?? '';
  const busca = params.get('busca') ?? '';
  const pagina = Math.max(1, Number(params.get('pagina') ?? '1') || 1);
  const destaque = params.get('destaque') === 'true';

  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [resultado, setResultado] = useState<PaginaResultado<ProdutoCard> | null>(null);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState<string | null>(null);

  useEffect(() => {
    listarCategoriasApi()
      .then(setCategorias)
      .catch(() => setCategorias([]));
  }, []);

  useEffect(() => {
    let ativo = true;
    setCarregando(true);
    setErro(null);

    listarProdutosApi({
      pagina,
      tamanhoPagina: 16,
      busca: busca || undefined,
      categoria: categoria || undefined,
      destaque: destaque || undefined,
    })
      .then((dados) => {
        if (ativo) setResultado(dados);
      })
      .catch((e: unknown) => {
        if (ativo) setErro(e instanceof Error ? e.message : 'Não foi possível carregar o catálogo.');
      })
      .finally(() => {
        if (ativo) setCarregando(false);
      });

    return () => {
      ativo = false;
    };
  }, [busca, categoria, destaque, pagina, cliente?.status]);

  function selecionarCategoria(slug: string) {
    const proximo = new URLSearchParams(params);
    if (slug) proximo.set('categoria', slug);
    else proximo.delete('categoria');
    proximo.delete('pagina');
    proximo.delete('destaque');
    setParams(proximo);
  }

  function mudarPagina(novaPagina: number) {
    const proximo = new URLSearchParams(params);
    proximo.set('pagina', String(novaPagina));
    setParams(proximo);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  return (
    <div className="conteiner secao-loja">
      <div className="secao-cabecalho">
        <div>
          <span className="etiqueta-secao">CATÁLOGO ATACADO DZ8</span>
          <h1>
            {busca
              ? `BUSCA: "${busca.toUpperCase()}"`
              : categoria
                ? categoria.toUpperCase()
                : 'TODOS OS PRODUTOS'}
          </h1>
        </div>
        {resultado && (
          <span className="etiqueta-secao">{resultado.totalItens} PRODUTO(S) ENCONTRADO(S)</span>
        )}
      </div>

      <div className="filtros-chips" role="navigation" aria-label="Filtrar por categoria">
        <button
          type="button"
          className={!categoria ? 'chip ativo' : 'chip'}
          onClick={() => selecionarCategoria('')}
        >
          Todos
        </button>
        <button
          type="button"
          className={categoria === 'lancamentos' ? 'chip ativo' : 'chip'}
          onClick={() => selecionarCategoria('lancamentos')}
        >
          Lançamentos
        </button>
        <button
          type="button"
          className={categoria === 'ofertas' ? 'chip ativo' : 'chip'}
          onClick={() => selecionarCategoria('ofertas')}
        >
          Ofertas
        </button>
        {categorias.map((cat) => (
          <button
            key={cat.id}
            type="button"
            className={categoria === cat.slug ? 'chip ativo' : 'chip'}
            onClick={() => selecionarCategoria(cat.slug)}
          >
            {cat.nome}
          </button>
        ))}
      </div>

      {carregando && <p className="texto-estado">Carregando catálogo...</p>}
      {erro && <div className="alerta-erro">{erro}</div>}

      {!carregando && !erro && resultado && resultado.itens.length === 0 && (
        <div className="estado-vazio">
          <p>Nenhum produto encontrado com os filtros aplicados.</p>
          <button type="button" className="botao-escuro" onClick={() => setParams({})}>
            LIMPAR FILTROS
          </button>
        </div>
      )}

      {!carregando && resultado && resultado.itens.length > 0 && (
        <>
          <div className="grade-produtos">
            {resultado.itens.map((produto) => (
              <CartaoProduto key={produto.id} produto={produto} />
            ))}
          </div>

          {resultado.totalPaginas > 1 && (
            <div className="paginacao">
              <button
                type="button"
                className="chip"
                disabled={!resultado.possuiAnterior}
                onClick={() => mudarPagina(resultado.paginaAtual - 1)}
              >
                Anterior
              </button>
              <span>
                Página {resultado.paginaAtual} de {resultado.totalPaginas}
              </span>
              <button
                type="button"
                className="chip"
                disabled={!resultado.possuiProxima}
                onClick={() => mudarPagina(resultado.paginaAtual + 1)}
              >
                Próxima
              </button>
            </div>
          )}
        </>
      )}
    </div>
  );
}
