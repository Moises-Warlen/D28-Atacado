import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { LayoutLoja } from '@/componentes/layout/LayoutLoja';
import { LayoutAdmin } from '@/componentes/layout/LayoutAdmin';
import { InicioPagina } from '@/paginas/loja/InicioPagina';
import { CatalogoPagina } from '@/paginas/loja/CatalogoPagina';
import { ProdutoDetalhePagina } from '@/paginas/loja/ProdutoDetalhePagina';
import { EntrarPagina } from '@/paginas/loja/EntrarPagina';
import { CadastroPagina } from '@/paginas/loja/CadastroPagina';
import { MinhaContaPagina } from '@/paginas/loja/MinhaContaPagina';
import { SacolaPagina } from '@/paginas/loja/SacolaPagina';
import { CheckoutPagina } from '@/paginas/loja/CheckoutPagina';
import { PoliticaPrivacidadePagina } from '@/paginas/loja/PoliticaPrivacidadePagina';
import { PainelAdminPagina } from '@/paginas/admin/PainelAdminPagina';
import { AdminProdutosPagina } from '@/paginas/admin/AdminProdutosPagina';
import { AdminDescontosPagina } from '@/paginas/admin/AdminDescontosPagina';
import { AdminClientesPagina } from '@/paginas/admin/AdminClientesPagina';
import { AdminPedidosPagina } from '@/paginas/admin/AdminPedidosPagina';
import { AdminConfiguracoesPagina } from '@/paginas/admin/AdminConfiguracoesPagina';

export function RotasAplicacao() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<LayoutLoja />}>
          <Route index element={<InicioPagina />} />
          <Route path="catalogo" element={<CatalogoPagina />} />
          <Route path="produto/:slug" element={<ProdutoDetalhePagina />} />
          <Route path="entrar" element={<EntrarPagina />} />
          <Route path="cadastro" element={<CadastroPagina />} />
          <Route path="minha-conta" element={<MinhaContaPagina />} />
          <Route path="sacola" element={<SacolaPagina />} />
          <Route path="checkout" element={<CheckoutPagina />} />
          <Route path="privacidade" element={<PoliticaPrivacidadePagina />} />
        </Route>

        <Route path="/admin" element={<LayoutAdmin />}>
          <Route index element={<PainelAdminPagina />} />
          <Route path="produtos" element={<AdminProdutosPagina />} />
          <Route path="descontos" element={<AdminDescontosPagina />} />
          <Route path="clientes" element={<AdminClientesPagina />} />
          <Route path="pedidos" element={<AdminPedidosPagina />} />
          <Route path="configuracoes" element={<AdminConfiguracoesPagina />} />
        </Route>

        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}
