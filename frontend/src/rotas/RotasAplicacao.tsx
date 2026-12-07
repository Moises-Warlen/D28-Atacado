import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { LayoutLoja } from '@/componentes/layout/LayoutLoja';
import { LayoutAdmin } from '@/componentes/layout/LayoutAdmin';
import { InicioPagina } from '@/paginas/loja/InicioPagina';
import { CatalogoPagina } from '@/paginas/loja/CatalogoPagina';
import { ProdutoDetalhePagina } from '@/paginas/loja/ProdutoDetalhePagina';
import { EntrarPagina } from '@/paginas/loja/EntrarPagina';
import { CadastroPagina } from '@/paginas/loja/CadastroPagina';
import { MinhaContaPagina } from '@/paginas/loja/MinhaContaPagina';
import { PaginaModuloEmConstrucao } from '@/paginas/loja/PaginaModuloEmConstrucao';
import { PainelAdminPagina } from '@/paginas/admin/PainelAdminPagina';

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
          <Route
            path="sacola"
            element={
              <PaginaModuloEmConstrucao
                etiqueta="SACOLA DE COMPRAS"
                titulo="Carrinho e Pedido Mínimo"
                descricao="Carrinho persistido no banco com controle de estoque por variação, cupons e indicador dinâmico do pedido mínimo de R$ 150,00."
                fasePrevista="Fase 5 — Compras"
              />
            }
          />
          <Route
            path="privacidade"
            element={
              <PaginaModuloEmConstrucao
                etiqueta="CONFORMIDADE LGPD"
                titulo="Política de Privacidade"
                descricao="Política completa de privacidade, proteção de dados pessoais e direitos dos titulares conforme a LGPD."
                fasePrevista="Fase 8 — Segurança e LGPD"
              />
            }
          />
        </Route>

        <Route path="/admin" element={<LayoutAdmin />}>
          <Route index element={<PainelAdminPagina />} />
          <Route
            path="produtos"
            element={
              <PaginaModuloEmConstrucao
                etiqueta="ADMINISTRAÇÃO"
                titulo="Gestão de Produtos e Estoque"
                descricao="Cadastro, edição, ativação/desativação, upload de imagens, grade de cores/tamanhos e controle de estoque."
                fasePrevista="Fase 7 — Administração"
              />
            }
          />
          <Route
            path="clientes"
            element={
              <PaginaModuloEmConstrucao
                etiqueta="ADMINISTRAÇÃO"
                titulo="Gestão e Aprovação de Clientes"
                descricao="Fila de aprovação de clientes atacado (Aguardando aprovação, Aprovado, Reprovado, Bloqueado) e histórico de compras."
                fasePrevista="Fase 7 — Administração"
              />
            }
          />
          <Route
            path="pedidos"
            element={
              <PaginaModuloEmConstrucao
                etiqueta="ADMINISTRAÇÃO"
                titulo="Gestão de Pedidos e Rastreamento"
                descricao="Consulta de pedidos, pagamentos, atualização de status, rastreamento de entregas e cancelamento."
                fasePrevista="Fase 7 — Administração"
              />
            }
          />
          <Route
            path="configuracoes"
            element={
              <PaginaModuloEmConstrucao
                etiqueta="ADMINISTRAÇÃO"
                titulo="Configurações Comerciais"
                descricao="Configuração de pedido mínimo, cupons, banners, categorias, regras de frete, documentos exigidos e perfis administrativos."
                fasePrevista="Fase 7 — Administração"
              />
            }
          />
        </Route>

        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}
