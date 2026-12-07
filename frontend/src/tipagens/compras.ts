export type MetodoPagamento = 'Pix' | 'CartaoCredito' | 'CartaoDebito';
export type StatusPedido =
  | 'AguardandoPagamento'
  | 'PagamentoAprovado'
  | 'EmPreparacao'
  | 'Enviado'
  | 'EmTransporte'
  | 'Entregue'
  | 'Cancelado';
export type StatusPagamento = 'Pendente' | 'Autorizado' | 'Aprovado' | 'Recusado' | 'Cancelado' | 'Estornado' | 'Expirado';

export interface ItemCarrinho {
  id: string;
  produtoId: string;
  variacaoProdutoId?: string | null;
  nomeProduto: string;
  cor?: string | null;
  tamanho?: string | null;
  imagemUrl?: string | null;
  precoUnitario: number;
  quantidade: number;
  subtotal: number;
}

export interface Carrinho {
  id: string;
  chaveSessao: string;
  itens: ItemCarrinho[];
  quantidadeTotalPecas: number;
  subtotalProdutos: number;
  cupomCodigo?: string | null;
  valorDesconto: number;
  totalComDescontoSemFrete: number;
  pedidoMinimoAtacado: number;
  valorFaltanteParaMinimo: number;
  atingiuPedidoMinimo: boolean;
  mensagemPedidoMinimo: string;
}

export interface EnderecoCep {
  cep: string;
  logradouro: string;
  complemento: string;
  bairro: string;
  cidade: string;
  estado: string;
}

export interface OpcaoFrete {
  regraFreteId?: string | null;
  codigoServicoExterno?: string | null;
  origem: 'RegraLoja' | 'Transportadora' | string;
  nome: string;
  modalidade: string;
  valor: number;
  prazoEstimadoDias: number;
  freteGratis: boolean;
}

export interface RespostaCotacaoFrete {
  cepDestino: string;
  cidade?: string | null;
  estado?: string | null;
  opcoes: OpcaoFrete[];
  aviso?: string | null;
}

export interface PagamentoResumo {
  id: string;
  metodo: MetodoPagamento;
  status: StatusPagamento;
  provedor: string;
  referenciaExterna?: string | null;
  valor: number;
  codigoPixCopiaCola?: string | null;
  qrCodePixBase64?: string | null;
  ultimosQuatroDigitosCartao?: string | null;
  bandeiraCartao?: string | null;
  parcelas: number;
  expiraEmUtc?: string | null;
  pagoEmUtc?: string | null;
  motivoRecusa?: string | null;
}

export interface RastreamentoResumo {
  id: string;
  transportadora: string;
  codigoRastreamento: string;
  urlRastreamento?: string | null;
  status: string;
  previsaoEntregaUtc?: string | null;
  eventos: Array<{ id: string; descricao: string; local?: string | null; ocorridoEmUtc: string }>;
}

export interface PedidoResumo {
  id: string;
  numeroPedido: string;
  clienteId: string;
  status: StatusPedido;
  valorSubtotalProdutos: number;
  valorDesconto: number;
  valorFrete: number;
  valorTotal: number;
  cupomCodigo?: string | null;
  modalidadeFrete?: string | null;
  prazoEntregaDias?: number | null;
  enderecoEntregaJson: string;
  criadoEmUtc: string;
  itens: Array<{
    id: string;
    produtoId: string;
    codigoSku: string;
    nomeProduto: string;
    cor?: string | null;
    tamanho?: string | null;
    precoUnitario: number;
    quantidade: number;
    subtotal: number;
  }>;
  pagamento?: PagamentoResumo | null;
  rastreamento?: RastreamentoResumo | null;
}
