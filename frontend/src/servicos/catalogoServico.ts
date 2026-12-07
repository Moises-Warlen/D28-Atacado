import { requisitarApi } from '@/servicos/clienteHttp';
import { Categoria, PaginaResultado, ProdutoCard, ProdutoDetalhe, VitrineLoja } from '@/tipagens/catalogo';

export function obterVitrineApi(): Promise<VitrineLoja> {
  return requisitarApi<VitrineLoja>('/api/catalogo/vitrine');
}

export function listarCategoriasApi(): Promise<Categoria[]> {
  return requisitarApi<Categoria[]>('/api/catalogo/categorias');
}

export interface FiltroCatalogo {
  pagina?: number;
  tamanhoPagina?: number;
  busca?: string;
  categoria?: string;
  destaque?: boolean;
  lancamento?: boolean;
  maisVendido?: boolean;
  oferta?: boolean;
}

export function listarProdutosApi(filtro: FiltroCatalogo = {}): Promise<PaginaResultado<ProdutoCard>> {
  const params = new URLSearchParams();
  if (filtro.pagina) params.set('pagina', String(filtro.pagina));
  if (filtro.tamanhoPagina) params.set('tamanhoPagina', String(filtro.tamanhoPagina));
  if (filtro.busca) params.set('busca', filtro.busca);
  if (filtro.categoria) params.set('categoria', filtro.categoria);
  if (filtro.destaque) params.set('destaque', 'true');
  if (filtro.lancamento) params.set('lancamento', 'true');
  if (filtro.maisVendido) params.set('maisVendido', 'true');
  if (filtro.oferta) params.set('oferta', 'true');

  const qs = params.toString();
  return requisitarApi<PaginaResultado<ProdutoCard>>(`/api/catalogo/produtos${qs ? `?${qs}` : ''}`);
}

export function obterProdutoPorSlugApi(slug: string): Promise<ProdutoDetalhe> {
  return requisitarApi<ProdutoDetalhe>(`/api/catalogo/produtos/${encodeURIComponent(slug)}`);
}
