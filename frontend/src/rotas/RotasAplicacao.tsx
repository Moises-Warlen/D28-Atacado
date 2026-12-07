import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { LayoutLoja } from '@/componentes/layout/LayoutLoja';
import { LayoutAdmin } from '@/componentes/layout/LayoutAdmin';
import { InicioPagina } from '@/paginas/loja/InicioPagina';
import { PaginaModuloEmConstrucao } from '@/paginas/loja/PaginaModuloEmConstrucao';
import { PainelAdminPagina } from '@/paginas/admin/PainelAdminPagina';

export function RotasAplicacao() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<LayoutLoja />}>
          <Route index element={<InicioPagina />} />
          <Route
            path="catalogo"
            element={
              <PaginaModuloEmConstrucao
                etiqueta="CATÁLOGO ATACADO"
                titulo="Vitrine e Categorias"
                descricao="Esta rota receberá o catálogo real integrado ao PostgreSQL, com filtros por categoria, busca, galeria de fotos e seleção de variações de cor e tamanho."
                fasePrevista="Fase 3 — Loja Virtual"
              />
            }
          />
          <Route
            path="entrar"
            element={
              <PaginaModuloEmConstrucao
                etiqueta="ÁREA DO CLIENTE"
                titulo="Acesso Atacado"
                descricao="Autenticação JWT de clientes atacado, recuperação de senha e visualização de preços liberados após aprovação cadastral."
                fasePrevista="Fase 4 — Clientes"
              />
            }
          />
          <Route
            path="cadastro"
            element={
              <PaginaModuloEmConstrucao
                etiqueta="NOVO CLIENTE ATACADO"
                titulo="Solicitar Cadastro"
                descricao="Formulário de cadastro com documentos configuráveis (CPF/CNPJ), endereço e envio para aprovação administrativa."
                fasePrevista="Fase 4 — Clientes"
              />
            }
          />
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
