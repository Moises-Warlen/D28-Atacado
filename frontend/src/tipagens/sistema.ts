export interface RegrasComerciais {
  nomeLoja: string;
  modalidade: string;
  pedidoMinimo: number;
  moeda: string;
  freteContaParaMinimo: boolean;
  exigirAprovacaoClienteParaPrecos: boolean;
}

export interface StatusSistema {
  sistema: string;
  situacao: string;
  bancoDeDados: string;
  ambiente: string;
  verificadoEmUtc: string;
}

export interface ProblemaApi {
  title?: string;
  detail?: string;
  status?: number;
  codigoErro?: string;
  correlacaoId?: string;
  erros?: Record<string, string[]>;
}
