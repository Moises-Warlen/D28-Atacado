export type TipoPessoa = 'PessoaFisica' | 'PessoaJuridica';
export type StatusCliente = 'AguardandoAprovacao' | 'Aprovado' | 'Reprovado' | 'Bloqueado';

export interface EnderecoCliente {
  id: string;
  rotulo: string;
  destinatario: string;
  cep: string;
  logradouro: string;
  numero: string;
  complemento?: string | null;
  bairro: string;
  cidade: string;
  estado: string;
  principal: boolean;
}

export interface ClienteResumo {
  id: string;
  nomeCompleto: string;
  tipoPessoa: TipoPessoa;
  documento?: string | null;
  email: string;
  telefone: string;
  whatsApp: string;
  status: StatusCliente;
  motivoStatus?: string | null;
  podeVisualizarPrecosAtacado: boolean;
  criadoEmUtc: string;
  enderecos: EnderecoCliente[];
}

export interface RespostaAutenticacaoCliente {
  token: string;
  expiraEmUtc: string;
  cliente: ClienteResumo;
}

export interface EnderecoEntrada {
  rotulo: string;
  destinatario: string;
  cep: string;
  logradouro: string;
  numero: string;
  complemento?: string;
  bairro: string;
  cidade: string;
  estado: string;
  principal?: boolean;
}

export interface CadastroClienteEntrada {
  nomeCompleto: string;
  tipoPessoa: TipoPessoa;
  documento?: string;
  email: string;
  telefone: string;
  whatsApp: string;
  senha: string;
  aceiteLgpd: boolean;
  enderecoInicial?: EnderecoEntrada;
}
