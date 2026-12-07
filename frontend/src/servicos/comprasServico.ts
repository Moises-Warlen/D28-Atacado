import { requisitarApi } from '@/servicos/clienteHttp';
import {
  Carrinho,
  EnderecoCep,
  MetodoPagamento,
  PedidoResumo,
  RespostaCotacaoFrete,
} from '@/tipagens/compras';

const CHAVE_SESSAO_CARRINHO = 'd28_sessao_carrinho';

export function obterOuGerarSessaoCarrinho(): string {
  let chave = localStorage.getItem(CHAVE_SESSAO_CARRINHO);
  if (!chave) {
    chave = typeof crypto !== 'undefined' && 'randomUUID' in crypto
      ? crypto.randomUUID().replace(/-/g, '')
      : `d28_${Date.now()}_${Math.random().toString(36).slice(2)}`;
    localStorage.setItem(CHAVE_SESSAO_CARRINHO, chave);
  }
  return chave;
}

function cabecalhoSessao(): Record<string, string> {
  return { 'X-Sessao-Carrinho': obterOuGerarSessaoCarrinho() };
}

export function obterCarrinhoApi(): Promise<Carrinho> {
  return requisitarApi<Carrinho>('/api/carrinho', { headers: cabecalhoSessao() });
}

export function adicionarItemCarrinhoApi(
  produtoId: string,
  variacaoProdutoId: string | null,
  quantidade: number
): Promise<Carrinho> {
  return requisitarApi<Carrinho>('/api/carrinho/itens', {
    method: 'POST',
    headers: cabecalhoSessao(),
    body: JSON.stringify({ produtoId, variacaoProdutoId, quantidade }),
  });
}

export function atualizarQuantidadeItemApi(itemId: string, quantidade: number): Promise<Carrinho> {
  return requisitarApi<Carrinho>(`/api/carrinho/itens/${itemId}`, {
    method: 'PUT',
    headers: cabecalhoSessao(),
    body: JSON.stringify({ quantidade }),
  });
}

export function removerItemCarrinhoApi(itemId: string): Promise<Carrinho> {
  return requisitarApi<Carrinho>(`/api/carrinho/itens/${itemId}`, {
    method: 'DELETE',
    headers: cabecalhoSessao(),
  });
}

export function aplicarCupomCarrinhoApi(codigo: string): Promise<Carrinho> {
  return requisitarApi<Carrinho>('/api/carrinho/cupom', {
    method: 'POST',
    headers: cabecalhoSessao(),
    body: JSON.stringify({ codigo }),
  });
}

export function removerCupomCarrinhoApi(): Promise<Carrinho> {
  return requisitarApi<Carrinho>('/api/carrinho/cupom', {
    method: 'DELETE',
    headers: cabecalhoSessao(),
  });
}

export function consultarCepApi(cep: string): Promise<EnderecoCep> {
  return requisitarApi<EnderecoCep>(`/api/frete/cep/${encodeURIComponent(cep)}`);
}

export function cotarFreteApi(cepDestino: string, subtotalProdutos: number): Promise<RespostaCotacaoFrete> {
  return requisitarApi<RespostaCotacaoFrete>('/api/frete/cotar', {
    method: 'POST',
    headers: cabecalhoSessao(),
    body: JSON.stringify({ cepDestino, subtotalProdutos }),
  });
}

export interface CheckoutEntrada {
  enderecoClienteId: string;
  regraFreteId?: string | null;
  codigoServicoFreteExterno?: string | null;
  metodoPagamento: MetodoPagamento;
  parcelas?: number;
  cupomCodigo?: string | null;
  observacoes?: string | null;
}

export function finalizarCheckoutApi(entrada: CheckoutEntrada): Promise<PedidoResumo> {
  return requisitarApi<PedidoResumo>('/api/pedidos/checkout', {
    method: 'POST',
    headers: cabecalhoSessao(),
    body: JSON.stringify(entrada),
  });
}

export function listarMeusPedidosApi(): Promise<PedidoResumo[]> {
  return requisitarApi<PedidoResumo[]>('/api/pedidos/meus');
}
