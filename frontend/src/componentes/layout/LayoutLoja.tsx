import { FormEvent, useEffect, useState } from 'react';
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom';
import { Menu, Search, ShoppingBag, User, X } from 'lucide-react';
import { LogoD28 } from '@/componentes/comum/LogoD28';
import { useRegrasComerciais } from '@/hooks/useRegrasComerciais';
import { useAutenticacao } from '@/hooks/useAutenticacao';
import { useCarrinho } from '@/hooks/useCarrinho';
import { listarCategoriasApi } from '@/servicos/catalogoServico';
import { Categoria } from '@/tipagens/catalogo';
import { formatarMoeda } from '@/utilitarios/formatacao';

const CATEGORIAS_FALLBACK: Array<{ slug: string; nome: string }> = [
  { slug: 'lancamentos', nome: 'Lançamentos' },
  { slug: 'camisetas', nome: 'Camisetas' },
  { slug: 'calcas', nome: 'Calças' },
  { slug: 'bermudas', nome: 'Bermudas' },
  { slug: 'conjuntos', nome: 'Conjuntos' },
  { slug: 'moletons', nome: 'Moletons' },
  { slug: 'jaquetas', nome: 'Jaquetas' },
  { slug: 'acessorios', nome: 'Acessórios' },
];

export function LayoutLoja() {
  const [termoBusca, setTermoBusca] = useState('');
  const [menuAberto, setMenuAberto] = useState(false);
  const [categoriasApi, setCategoriasApi] = useState<Categoria[]>([]);
  const { regras } = useRegrasComerciais();
  const { estaAutenticado, cliente } = useAutenticacao();
  const { carrinho } = useCarrinho();
  const navegar = useNavigate();

  useEffect(() => {
    listarCategoriasApi()
      .then(setCategoriasApi)
      .catch(() => setCategoriasApi([]));
  }, []);

  const categoriasMenu =
    categoriasApi.length > 0
      ? [{ slug: 'lancamentos', nome: 'Lançamentos' }, ...categoriasApi.map((c) => ({ slug: c.slug, nome: c.nome }))]
      : CATEGORIAS_FALLBACK;

  function enviarBusca(evento: FormEvent) {
    evento.preventDefault();
    const consulta = termoBusca.trim();
    navegar(consulta ? `/catalogo?busca=${encodeURIComponent(consulta)}` : '/catalogo');
    setMenuAberto(false);
  }

  return (
    <div>
      <div className="barra-anuncio">
        {regras.nomeLoja.toUpperCase()} • VENDA EXCLUSIVA NO {regras.modalidade.toUpperCase()} • PEDIDO MÍNIMO DE{' '}
        {formatarMoeda(regras.pedidoMinimo, regras.moeda)} EM PRODUTOS
      </div>

      <header className="cabecalho-loja">
        <div className="conteiner cabecalho-principal">
          <div className="cabecalho-esquerda">
            <button
              type="button"
              className="botao-menu-mobile"
              aria-label="Abrir menu de navegação"
              onClick={() => setMenuAberto(true)}
            >
              <Menu size={22} />
            </button>

            <Link to="/" className="logo-marca" aria-label="Página inicial D28 Atacado">
              <LogoD28 fundo="claro" />
            </Link>
          </div>

          <form className="busca-cabecalho" onSubmit={enviarBusca} role="search">
            <input
              type="search"
              value={termoBusca}
              onChange={(e) => setTermoBusca(e.target.value)}
              placeholder="Buscar camisetas, calças, moletons, SKU..."
              aria-label="Buscar produtos no catálogo"
            />
            <button type="submit" aria-label="Executar busca">
              <Search size={18} />
            </button>
          </form>

          <div className="cabecalho-acoes">
            <Link to={estaAutenticado ? '/minha-conta' : '/entrar'} className="acao-cabecalho">
              <User size={19} />
              <span className="texto-acao">
                {estaAutenticado && cliente ? cliente.nomeCompleto.split(' ')[0] : 'Conta Atacado'}
              </span>
            </Link>

            <Link to="/sacola" className="acao-cabecalho" aria-label="Abrir sacola de compras">
              <ShoppingBag size={19} />
              <span className="texto-acao">Sacola</span>
              <span className="contador-sacola">{carrinho?.quantidadeTotalPecas ?? 0}</span>
            </Link>
          </div>
        </div>

        <nav className="navegacao-categorias" aria-label="Categorias da loja">
          <div className="conteiner navegacao-lista">
            <NavLink to="/catalogo" end className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              Todos os Produtos
            </NavLink>
            {categoriasMenu.map((categoria) => (
              <Link key={categoria.slug} to={`/catalogo?categoria=${categoria.slug}`}>
                {categoria.nome}
              </Link>
            ))}
          </div>
        </nav>
      </header>

      {menuAberto && (
        <div
          className="menu-mobile-sobreposicao"
          role="dialog"
          aria-modal="true"
          aria-label="Menu de navegação"
          onClick={() => setMenuAberto(false)}
        >
          <div className="menu-mobile-painel" onClick={(e) => e.stopPropagation()}>
            <div className="menu-mobile-topo">
              <LogoD28 fundo="escuro" />
              <button type="button" aria-label="Fechar menu" onClick={() => setMenuAberto(false)}>
                <X size={22} />
              </button>
            </div>

            <form onSubmit={enviarBusca} style={{ display: 'flex', gap: '8px' }}>
              <input
                type="search"
                value={termoBusca}
                onChange={(e) => setTermoBusca(e.target.value)}
                placeholder="Buscar no catálogo..."
                style={{
                  flex: 1,
                  padding: '10px 12px',
                  border: '1px solid #404040',
                  background: '#111111',
                  color: '#ffffff',
                }}
              />
              <button type="submit" className="botao-primario" style={{ padding: '10px 14px' }}>
                <Search size={16} />
              </button>
            </form>

            <div className="menu-mobile-links">
              <Link to="/" onClick={() => setMenuAberto(false)}>
                Início
              </Link>
              <Link to="/catalogo" onClick={() => setMenuAberto(false)}>
                Catálogo Completo
              </Link>
              {categoriasMenu.map((categoria) => (
                <Link
                  key={categoria.slug}
                  to={`/catalogo?categoria=${categoria.slug}`}
                  onClick={() => setMenuAberto(false)}
                >
                  {categoria.nome}
                </Link>
              ))}
              <Link to={estaAutenticado ? '/minha-conta' : '/entrar'} onClick={() => setMenuAberto(false)}>
                {estaAutenticado ? 'Minha Conta Atacado' : 'Entrar / Cadastro Atacado'}
              </Link>
              <Link to="/sacola" onClick={() => setMenuAberto(false)}>
                Minha Sacola
              </Link>
            </div>
          </div>
        </div>
      )}

      <main>
        <Outlet />
      </main>

      <footer className="rodape-loja">
        <div className="conteiner">
          <div className="rodape-grade">
            <div className="rodape-coluna">
              <LogoD28 fundo="escuro" />
              <p style={{ marginTop: '14px' }}>
                Plataforma oficial da <strong>{regras.nomeLoja}</strong>. Moda urbana no atacado com
                pedido mínimo de {formatarMoeda(regras.pedidoMinimo, regras.moeda)} em produtos.
              </p>
            </div>

            <div className="rodape-coluna">
              <h4>Navegação</h4>
              <ul>
                <li>
                  <Link to="/catalogo">Catálogo completo</Link>
                </li>
                <li>
                  <Link to="/catalogo?categoria=lancamentos">Lançamentos</Link>
                </li>
                <li>
                  <Link to="/catalogo?categoria=ofertas">Ofertas</Link>
                </li>
                <li>
                  <Link to="/sacola">Minha sacola</Link>
                </li>
              </ul>
            </div>

            <div className="rodape-coluna">
              <h4>Atacado e Conta</h4>
              <ul>
                <li>
                  <Link to={estaAutenticado ? '/minha-conta' : '/entrar'}>
                    {estaAutenticado ? 'Minha conta' : 'Acessar conta'}
                  </Link>
                </li>
                <li>
                  <Link to="/cadastro">Solicitar cadastro atacado</Link>
                </li>
                <li>
                  <Link to="/privacidade">Política de Privacidade (LGPD)</Link>
                </li>
              </ul>
            </div>

            <div className="rodape-coluna">
              <h4>Gestão</h4>
              <ul>
                <li>
                  <Link to="/admin">Painel Administrativo</Link>
                </li>
              </ul>
            </div>
          </div>

          <div className="rodape-base">
            <span>© {new Date().getFullYear()} {regras.nomeLoja}. Todos os direitos reservados.</span>
            <span>Venda exclusiva no atacado • Pedido mínimo {formatarMoeda(regras.pedidoMinimo, regras.moeda)}</span>
          </div>
        </div>
      </footer>
    </div>
  );
}
