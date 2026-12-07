import { ProblemaApi } from '@/tipagens/sistema';

const URL_BASE_API = (import.meta.env.VITE_API_URL as string | undefined)?.replace(/\/+$/, '') ?? '';

export class ErroApi extends Error {
  public readonly status: number;
  public readonly codigoErro?: string;
  public readonly correlacaoId?: string;
  public readonly erros?: Record<string, string[]>;

  constructor(mensagem: string, status: number, problema?: ProblemaApi) {
    super(mensagem);
    this.name = 'ErroApi';
    this.status = status;
    this.codigoErro = problema?.codigoErro;
    this.correlacaoId = problema?.correlacaoId;
    this.erros = problema?.erros;
  }
}

export async function requisitarApi<T>(caminho: string, opcoes: RequestInit = {}): Promise<T> {
  const url = `${URL_BASE_API}${caminho.startsWith('/') ? caminho : `/${caminho}`}`;
  const cabecalhos = new Headers(opcoes.headers);

  if (!cabecalhos.has('Accept')) {
    cabecalhos.set('Accept', 'application/json');
  }

  if (opcoes.body && !cabecalhos.has('Content-Type') && !(opcoes.body instanceof FormData)) {
    cabecalhos.set('Content-Type', 'application/json');
  }

  const token = localStorage.getItem('d28_token_acesso');
  if (token && !cabecalhos.has('Authorization')) {
    cabecalhos.set('Authorization', `Bearer ${token}`);
  }

  const resposta = await fetch(url, {
    ...opcoes,
    headers: cabecalhos,
  });

  if (!resposta.ok) {
    let problema: ProblemaApi | undefined;
    try {
      problema = (await resposta.json()) as ProblemaApi;
    } catch {
      problema = undefined;
    }

    const mensagem =
      problema?.detail ??
      problema?.title ??
      `Falha na comunicação com a API (HTTP ${resposta.status}).`;

    throw new ErroApi(mensagem, resposta.status, problema);
  }

  if (resposta.status === 204) {
    return undefined as T;
  }

  return (await resposta.json()) as T;
}
