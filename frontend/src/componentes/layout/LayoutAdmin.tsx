import { Link, NavLink, Outlet } from 'react-router-dom';
import { LayoutDashboard, Package, Users, ShoppingCart, Settings, ArrowLeft } from 'lucide-react';
import { LogoD28 } from '@/componentes/comum/LogoD28';

export function LayoutAdmin() {
  return (
    <div className="admin-shell">
      <aside className="admin-sidebar">
        <div>
          <LogoD28 fundo="escuro" alt="D28 Atacado — Administração" />
          <p style={{ fontSize: '11px', letterSpacing: '0.14em', textTransform: 'uppercase', color: '#a3a3a3', marginTop: '12px' }}>
            Painel Administrativo
          </p>

          <nav className="admin-nav" aria-label="Menu administrativo">
            <NavLink to="/admin" end className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <LayoutDashboard size={16} /> Dashboard
            </NavLink>
            <NavLink to="/admin/produtos" className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <Package size={16} /> Produtos e Estoque
            </NavLink>
            <NavLink to="/admin/clientes" className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <Users size={16} /> Clientes Atacado
            </NavLink>
            <NavLink to="/admin/pedidos" className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <ShoppingCart size={16} /> Pedidos
            </NavLink>
            <NavLink to="/admin/configuracoes" className={({ isActive }) => (isActive ? 'ativo' : undefined)}>
              <Settings size={16} /> Configurações
            </NavLink>
          </nav>
        </div>

        <Link
          to="/"
          style={{
            display: 'inline-flex',
            alignItems: 'center',
            gap: '8px',
            fontSize: '12px',
            color: '#d4d4d4',
            paddingTop: '16px',
            borderTop: '1px solid #262626',
          }}
        >
          <ArrowLeft size={15} /> Voltar para a loja virtual
        </Link>
      </aside>

      <main className="admin-conteudo">
        <Outlet />
      </main>
    </div>
  );
}
