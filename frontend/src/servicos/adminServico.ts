import { ErroApi } from '@/servicos/clienteHttp';
import { Categoria, PaginaResultado, ProdutoCard } from '@/tipagens/catalogo';
import { ClienteResumo, StatusCliente } from '@/tipagens/clientes';
import { PedidoResumo, StatusPedido } from '@/tipagens/compras';
import { ProblemaApi } from '@/tipagens/sistema';

const URL_BASE_API = (import.meta.env.VITE_API_URL as string | undefined)?.replace(/\/+$/, '') ?? '';
export const CHAVE_TOKEN_ADMIN = 'd28_token_admin';
export const CHAVE_USUARIO_ADMIN = 'd28_usuario_admin';

export interface UsuarioAdminResumo {
  id: string;
  nomeCompleto: string;
  email: string;
  perfil: 'Operador' | 'Gerente' | 'Administrador';
  ativo: boolean;
  permissoes: string[];
}

export interface RespostaLoginAdmin {
  token: string;
  expiraEmUtc: string;
  usuario: UsuarioAdminResumo;
}

export interface DashboardAdmin {
  totalVendasAprovadas: number;
  faturamentoPeriodo: number;
  pedidosRealizados: number;
  pedidosPendentes: number;
  clientesCadastrados: number;
  clientesAguardandoAprovacao: number;
  produtosCadastrados: number;
  produtosComEstoqueBaixo: number;
  pedidoMinimoConfigurado: number;
}

export interface ConfiguracaoLojaAdmin {
  nomeLoja: string;
  cnpjLoja?: string | null;
  emailContato?: string | null;
  telefoneContato?: string | null;
  whatsAppContato?: string | null;
  instagramUrl?: string | null;
  pedidoMinimoAtacado: number;
  exigirAprovacaoClienteParaPrecos: boolean;
  permitirCadastroPf: boolean;
  permitirCadastroPj: boolean;
  documentoExigidoPf: string;
  documentoExigidoPj: string;
  provedorPagamentoAtivo: string;
}

async function requisitarAdmin<T>(caminho: string, opcoes: RequestInit = {}): Promise<T> {
  const url = `${URL_BASE_API}${caminho}`;
  const cabecalhos = new Headers(opcoes.headers);
  cabecalhos.set('Accept', 'application/json');
  if (opcoes.body && !cabecalhos.has('Content-Type')) {
    cabecalhos.set('Content-Type', 'application/json');
  }
  const token = localStorage.getItem(CHAVE_TOKEN_ADMIN);
  if (token) cabecalhos.set('Authorization', `Bearer ${token}`);

  const resp = await fetch(url, { ...opcoes, headers: cabecalhos });
  if (!resp.ok) {
    let problema: ProblemaApi | undefined;
    try {
      problema = (await resp.json()) as ProblemaApi;
    } catch {
      problema = undefined;
    }
    throw new ErroApi(problema?.detail ?? problema?.title ?? `Erro HTTP ${resp.status}`, resp.status, problema);
  }
  if (resp.status === 204) return undefined as T;
  return (await resp.json()) as T;
}

export function entrarAdminApi(email: string, senha: string): Promise<RespostaLoginAdmin> {
  return requisitarAdmin<RespostaLoginAdmin>('/api/autenticacao/entrar-admin', {
    method: 'POST',
    body: JSON.stringify({ email, senha }),
  });
}

export function obterDashboardAdminApi(): Promise<DashboardAdmin> {
  return requisitarAdmin<DashboardAdmin>('/api/admin/dashboard');
}

export function listarClientesAdminApi(status?: StatusCliente | ''): Promise<PaginaResultado<ClienteResumo>> {
  const qs = status ? `?status=${status}&tamanhoPagina=50` : '?tamanhoPagina=50';
  return requisitarAdmin<PaginaResultado<ClienteResumo>>(`/api/admin/clientes${qs}`);
}

export function alterarStatusClienteAdminApi(
  clienteId: string,
  acao: 'aprovar' | 'reprovar' | 'bloquear',
  motivo?: string
): Promise<ClienteResumo> {
  return requisitarAdmin<ClienteResumo>(`/api/admin/clientes/${clienteId}/${acao}`, {
    method: 'POST',
    body: JSON.stringify({ motivo: motivo ?? null }),
  });
}

export function listarProdutosAdminApi(): Promise<PaginaResultado<ProdutoCard>> {
  return requisitarAdmin<PaginaResultado<ProdutoCard>>('/api/admin/produtos?tamanhoPagina=50');
}

export function listarCategoriasAdminApi(): Promise<Categoria[]> {
  return requisitarAdmin<Categoria[]>('/api/admin/categorias');
}

export function criarCategoriaAdminApi(nome: string, descricao: string): Promise<Categoria> {
  return requisitarAdmin<Categoria>('/api/admin/categorias', {
    method: 'POST',
    body: JSON.stringify({ nome, descricao, ordemExibicao: 0, ativa: true }),
  });
}

export function criarProdutoAdminApi(dados: {
  nome: string;
  descricao: string;
  codigoSku: string;
  categoriaId?: string | null;
  precoAtacado: number;
  precoPromocional?: number | null;
  estoque: number;
  destaque?: boolean;
  lancamento?: boolean;
  maisVendido?: boolean;
  emOferta?: boolean;
}): Promise<{ id: string }> {
  return requisitarAdmin<{ id: string }>('/api/admin/produtos', {
    method: 'POST',
    body: JSON.stringify(dados),
  });
}

export function adicionarImagemProdutoAdminApi(
  produtoId: string,
  url: string,
  textoAlternativo?: string,
  principal = true
): Promise<{ id: string; url: string }> {
  return requisitarAdmin<{ id: string; url: string }>(`/api/admin/produtos/${produtoId}/imagens`, {
    method: 'POST',
    body: JSON.stringify({ url, textoAlternativo, ordem: 0, principal }),
  });
}

export function adicionarVariacaoProdutoAdminApi(
  produtoId: string,
  cor: string,
  tamanho: string,
  estoque: number
): Promise<void> {
  return requisitarAdmin<void>(`/api/admin/produtos/${produtoId}/variacoes`, {
    method: 'POST',
    body: JSON.stringify({ cor, tamanho, estoque }),
  });
}

export function atualizarPromocaoProdutoAdminApi(
  produtoId: string,
  precoPromocional: number | null,
  emOferta: boolean
): Promise<void> {
  return requisitarAdmin<void>(`/api/admin/produtos/${produtoId}/promocao`, {
    method: 'PATCH',
    body: JSON.stringify({ precoPromocional, emOferta }),
  });
}

export interface CupomAdmin {
  id: string;
  codigo: string;
  descricao: string;
  tipoDesconto: 'Percentual' | 'ValorFixo';
  valorDesconto: number;
  valorMinimoProdutos: number;
  limiteUsosTotal?: number | null;
  usosAtuais: number;
  validoDeUtc: string;
  validoAteUtc: string;
  ativo: boolean;
}

export function listarCuponsAdminApi(): Promise<CupomAdmin[]> {
  return requisitarAdmin<CupomAdmin[]>('/api/admin/cupons');
}

export function criarCupomAdminApi(entrada: {
  codigo: string;
  descricao: string;
  tipoDesconto: 'Percentual' | 'ValorFixo';
  valorDesconto: number;
  valorMinimoProdutos: number;
  validoDeUtc: string;
  validoAteUtc: string;
  limiteUsosTotal?: number | null;
}): Promise<{ id: string }> {
  return requisitarAdmin<{ id: string }>('/api/admin/cupons', {
    method: 'POST',
    body: JSON.stringify(entrada),
  });
}

export function desativarCupomAdminApi(cupomId: string): Promise<void> {
  return requisitarAdmin<void>(`/api/admin/cupons/${cupomId}/desativar`, {
    method: 'PATCH',
  });
}

export function alternarAtivoProdutoAdminApi(id: string, ativar: boolean): Promise<void> {
  return requisitarAdmin<void>(`/api/admin/produtos/${id}/${ativar ? 'ativar' : 'desativar'}`, {
    method: 'PATCH',
  });
}

export function listarPedidosAdminApi(): Promise<PaginaResultado<PedidoResumo>> {
  return requisitarAdmin<PaginaResultado<PedidoResumo>>('/api/admin/pedidos?tamanhoPagina=50');
}

export function alterarStatusPedidoAdminApi(id: string, novoStatus: StatusPedido, observacao?: string): Promise<PedidoResumo> {
  return requisitarAdmin<PedidoResumo>(`/api/admin/pedidos/${id}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ novoStatus, observacao }),
  });
}

export function registrarRastreamentoAdminApi(
  pedidoId: string,
  transportadora: string,
  codigoRastreamento: string
): Promise<void> {
  return requisitarAdmin<void>(`/api/admin/pedidos/${pedidoId}/rastreamento`, {
    method: 'POST',
    body: JSON.stringify({ transportadora, codigoRastreamento }),
  });
}

export function obterConfiguracoesAdminApi(): Promise<ConfiguracaoLojaAdmin> {
  return requisitarAdmin<ConfiguracaoLojaAdmin>('/api/admin/configuracoes');
}

export function atualizarConfiguracoesAdminApi(cfg: ConfiguracaoLojaAdmin): Promise<ConfiguracaoLojaAdmin> {
  return requisitarAdmin<ConfiguracaoLojaAdmin>('/api/admin/configuracoes', {
    method: 'PUT',
    body: JSON.stringify(cfg),
  });
}

export interface RegraFreteAdmin {
  id: string;
  nome: string;
  modalidade: string;
  tipoCalculo: string;
  ufDestino?: string | null;
  cepInicio?: string | null;
  cepFim?: string | null;
  valorFixo: number;
  valorMinimoFreteGratis?: number | null;
  prazoEstimadoDias: number;
  ativa: boolean;
}

export function listarRegrasFreteAdminApi(): Promise<RegraFreteAdmin[]> {
  return requisitarAdmin<RegraFreteAdmin[]>('/api/admin/fretes');
}

export function criarRegraFreteAdminApi(entrada: {
  nome: string;
  modalidade: string;
  tipoCalculo: 'ValorFixoPorRegiao' | 'GratisAcimaDeValor' | 'RetiradaNaLoja';
  valorFixo: number;
  prazoEstimadoDias: number;
  ufDestino?: string | null;
  cepInicio?: string | null;
  cepFim?: string | null;
  valorMinimoFreteGratis?: number | null;
}): Promise<{ id: string }> {
  return requisitarAdmin<{ id: string }>('/api/admin/fretes', {
    method: 'POST',
    body: JSON.stringify(entrada),
  });
}
