import { createContext, useCallback, useEffect, useState, type ReactNode } from 'react';
import {
  cadastrarClienteApi,
  entrarClienteApi,
  obterMeuPerfilApi,
} from '@/servicos/clientesServico';
import { CadastroClienteEntrada, ClienteResumo } from '@/tipagens/clientes';

export interface EstadoAutenticacao {
  cliente: ClienteResumo | null;
  carregando: boolean;
  estaAutenticado: boolean;
  entrar: (email: string, senha: string) => Promise<ClienteResumo>;
  cadastrar: (entrada: CadastroClienteEntrada) => Promise<ClienteResumo>;
  recarregarPerfil: () => Promise<void>;
  sair: () => void;
}

const CHAVE_TOKEN = 'd28_token_acesso';

export const ContextoAutenticacao = createContext<EstadoAutenticacao>({
  cliente: null,
  carregando: false,
  estaAutenticado: false,
  entrar: async () => {
    throw new Error('ProvedorAutenticacao não montado.');
  },
  cadastrar: async () => {
    throw new Error('ProvedorAutenticacao não montado.');
  },
  recarregarPerfil: async () => {},
  sair: () => {},
});

export function ProvedorAutenticacao({ children }: { children: ReactNode }) {
  const [cliente, setCliente] = useState<ClienteResumo | null>(null);
  const [carregando, setCarregando] = useState(true);

  const recarregarPerfil = useCallback(async () => {
    const token = localStorage.getItem(CHAVE_TOKEN);
    if (!token) {
      setCliente(null);
      setCarregando(false);
      return;
    }

    try {
      const perfil = await obterMeuPerfilApi();
      setCliente(perfil);
    } catch {
      localStorage.removeItem(CHAVE_TOKEN);
      setCliente(null);
    } finally {
      setCarregando(false);
    }
  }, []);

  useEffect(() => {
    void recarregarPerfil();
  }, [recarregarPerfil]);

  const entrar = useCallback(async (email: string, senha: string) => {
    const resp = await entrarClienteApi(email, senha);
    localStorage.setItem(CHAVE_TOKEN, resp.token);
    setCliente(resp.cliente);
    return resp.cliente;
  }, []);

  const cadastrar = useCallback(async (entrada: CadastroClienteEntrada) => {
    const resp = await cadastrarClienteApi(entrada);
    localStorage.setItem(CHAVE_TOKEN, resp.token);
    setCliente(resp.cliente);
    return resp.cliente;
  }, []);

  const sair = useCallback(() => {
    localStorage.removeItem(CHAVE_TOKEN);
    setCliente(null);
  }, []);

  return (
    <ContextoAutenticacao.Provider
      value={{
        cliente,
        carregando,
        estaAutenticado: cliente !== null,
        entrar,
        cadastrar,
        recarregarPerfil,
        sair,
      }}
    >
      {children}
    </ContextoAutenticacao.Provider>
  );
}
