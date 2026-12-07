import { FormEvent, useState } from 'react';
import { Link, NavLink, Outlet } from 'react-router-dom';
import { LayoutDashboard, Package, Users, ShoppingCart, Settings, ArrowLeft, LogOut, Tag } from 'lucide-react';
import { LogoD28 } from '@/componentes/comum/LogoD28';
import {
  CHAVE_TOKEN_ADMIN,
  CHAVE_USUARIO_ADMIN,
  entrarAdminApi,
  UsuarioAdminResumo,
} from '@/servicos/adminServico';

function lerUsuarioAdminSalvo(): UsuarioAdminResumo | null {
  try {
    const bruto = localStorage.getItem(CHAVE_USUARIO_ADMIN);
    return bruto ? (JSON.parse(bruto) as UsuarioAdminResumo) : null;
  } catch {
    return null;
  }
}

export function LayoutAdmin() {
  const [usuario, setUsuario] = useState<UsuarioAdminResumo | null>(() =>
    localStorage.getItem(CHAVE_TOKEN_ADMIN) ? lerUsuarioAdminSalvo() : null
  );
  const [email, setEmail] = useState('');
  const [senha, setSenha] = useState('');
  const [erro, setErro] = useState<string | null>(null);
  const [entrando, setEntrando] = useState(false);

  async function fazerLoginAdmin(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setEntrando(true);
    try {
      const resp = await entrarAdminApi(email, senha);
      localStorage.setItem(CHAVE_TOKEN_ADMIN, resp.token);
      localStorage.setItem(CHAVE_USUARIO_ADMIN, JSON.stringify(resp.usuario));
      setUsuario(resp.usuario);
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Credenciais administrativas inválidas.');
    } finally {
      setEntrando(false);
    }
  }

  function sairAdmin() {
    localStorage.removeItem(CHAVE_TOKEN_ADMIN);
    localStorage.removeItem(CHAVE_USUARIO_ADMIN);
    setUsuario(null);
    setSenha('');
  }

  if (!usuario) {
    return (
      <div
        style={{
          minHeight: '100vh',
          backgroundColor: 'var(--cor-preto-absoluto)',
          display: 'grid',
          placeItems: 'center',
          padding: '24px',
        }}
      >
        <div className="formulario-caixa" style={{ width: '100%', maxWidth: '440px' }}>
          <div style={{ display: 'flex', justifyContent: 'center', marginBottom: '18px' }}>
            <LogoD28 fundo="claro" alt="Logo DZ8 Atacado — Painel Administrativo" />
          </div>
          <span className="etiqueta-secao">ACESSO RESTRITO • GESTÃO DZ8</span>
          <h1 style={{ fontSize: '34px' }}>Painel Administrativo</h1>

          {erro && <div className="alerta-erro">{erro}</div>}

          <form onSubmit={fazerLoginAdmin} className="formulario-pilha">
            <label className="campo">
              <span>E-mail administrativo</span>
              <input type="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
            </label>
            <label className="campo">
              <span>Senha</span>
              <input type="password" required value={senha} onChange={(e) => setSenha(e.target.value)} />
            </label>
            <button type="submit" className="botao-escuro" disabled={entrando}>
              {entrando ? 'VERIFICANDO...' : 'ENTRAR NO PAINEL'}
            </button>
          </form>

          <div style={{ marginTop: '18px', textAlign: 'center' }}>
            <Link to="/" className="link-sublinhado">
              Voltar para a loja virtual
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="admin-shell">
      <aside className="admin-sidebar">
        <div>
          <LogoD28 fundo="escuro" alt="DZ8 Atacado — Administração" />
          <p style={{ fontSize: '11px', letterSpacing: '0.14em', textTransform: 'uppercase', color: '#a3a3a3', marginTop: '12px' }}>
            {usuario.nomeCompleto} • {usuario.perfil}
          </p>

          <nav className="admin-nav" aria-label="Menu administrativo">
            <NavLink to="/admin" end className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <LayoutDashboard size={16} /> Dashboard
            </NavLink>
            <NavLink to="/admin/produtos" className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <Package size={16} /> Produtos e Fotos
            </NavLink>
            <NavLink to="/admin/descontos" className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <Tag size={16} /> Cupons e Descontos
            </NavLink>
            <NavLink to="/admin/clientes" className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <Users size={16} /> Clientes Atacado
            </NavLink>
            <NavLink to="/admin/pedidos" className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <ShoppingCart size={16} /> Pedidos e Envios
            </NavLink>
            <NavLink to="/admin/configuracoes" className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <Settings size={16} /> Configurações
            </NavLink>
          </nav>
        </div>

        <div style={{ display: 'flex', flexDirection: 'column', gap: '12px', paddingTop: '16px', borderTop: '1px solid #262626' }}>
          <button
            type="button"
            onClick={sairAdmin}
            style={{
              display: 'inline-flex',
              alignItems: 'center',
              gap: '8px',
              background: 'none',
              border: 0,
              color: '#d4d4d4',
              cursor: 'pointer',
              padding: 0,
              fontSize: '12px',
            }}
          >
            <LogOut size={15} /> Encerrar sessão admin
          </button>

          <Link
            to="/"
            style={{
              display: 'inline-flex',
              alignItems: 'center',
              gap: '8px',
              fontSize: '12px',
              color: '#a3a3a3',
            }}
          >
            <ArrowLeft size={15} /> Voltar para a loja virtual
          </Link>
        </div>
      </aside>

      <main className="admin-conteudo">
        <Outlet />
      </main>
    </div>
  );
}
