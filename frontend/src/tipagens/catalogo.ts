export interface PaginaResultado<T> {
  itens: T[];
  paginaAtual: number;
  tamanhoPagina: number;
  totalItens: number;
  totalPaginas: number;
  possuiProxima: boolean;
  possuiAnterior: boolean;
}

export interface Categoria {
  id: string;
  nome: string;
  slug: string;
  descricao: string;
  categoriaPaiId?: string | null;
  ordemExibicao: number;
  ativa: boolean;
}

export interface ImagemProduto {
  id: string;
  url: string;
  textoAlternativo: string;
  ordem: number;
  principal: boolean;
}

export interface VariacaoProduto {
  id: string;
  codigoSkuVariacao: string;
  cor: string;
  codigoCorHex?: string | null;
  tamanho: string;
  precoFinalAtacado?: number | null;
  estoque: number;
  ativa: boolean;
}

export interface ProdutoCard {
  id: string;
  nome: string;
  slug: string;
  codigoSku: string;
  categoriaId?: string | null;
  categoriaNome?: string | null;
  precoAtacado?: number | null;
  precoPromocional?: number | null;
  precoVigente?: number | null;
  precoOcultoPorAprovacao: boolean;
  estoqueDisponivel: number;
  destaque: boolean;
  lancamento: boolean;
  maisVendido: boolean;
  emOferta: boolean;
  ehDemonstrativo: boolean;
  imagemPrincipalUrl?: string | null;
  coresDisponiveis: string[];
  tamanhosDisponiveis: string[];
}

export interface ProdutoDetalhe extends Omit<ProdutoCard, 'imagemPrincipalUrl' | 'coresDisponiveis' | 'tamanhosDisponiveis'> {
  descricao: string;
  imagens: ImagemProduto[];
  variacoes: VariacaoProduto[];
  relacionados: ProdutoCard[];
}

export interface Banner {
  id: string;
  titulo: string;
  subtitulo?: string | null;
  textoBotao?: string | null;
  linkDestino?: string | null;
  imagemDesktopUrl: string;
  imagemMobileUrl?: string | null;
  ordem: number;
}

export interface VitrineLoja {
  pedidoMinimoAtacado: number;
  exigirAprovacaoClienteParaPrecos: boolean;
  clientePodeVerPrecos: boolean;
  banners: Banner[];
  categorias: Categoria[];
  destaques: ProdutoCard[];
  lancamentos: ProdutoCard[];
  maisVendidos: ProdutoCard[];
  ofertas: ProdutoCard[];
}
