import { createContext, useCallback, useEffect, useState, type ReactNode } from 'react';
import {
  adicionarItemCarrinhoApi,
  aplicarCupomCarrinhoApi,
  atualizarQuantidadeItemApi,
  obterCarrinhoApi,
  removerCupomCarrinhoApi,
  removerItemCarrinhoApi,
} from '@/servicos/comprasServico';
import { Carrinho } from '@/tipagens/compras';
import { useAutenticacao } from '@/hooks/useAutenticacao';

export interface EstadoCarrinho {
  carrinho: Carrinho | null;
  carregando: boolean;
  recarregarCarrinho: () => Promise<void>;
  adicionarItem: (produtoId: string, variacaoId: string | null, quantidade: number) => Promise<void>;
  atualizarQuantidade: (itemId: string, quantidade: number) => Promise<void>;
  removerItem: (itemId: string) => Promise<void>;
  aplicarCupom: (codigo: string) => Promise<void>;
  removerCupom: () => Promise<void>;
}

export const ContextoCarrinho = createContext<EstadoCarrinho>({
  carrinho: null,
  carregando: false,
  recarregarCarrinho: async () => {},
  adicionarItem: async () => {},
  atualizarQuantidade: async () => {},
  removerItem: async () => {},
  aplicarCupom: async () => {},
  removerCupom: async () => {},
});

export function ProvedorCarrinho({ children }: { children: ReactNode }) {
  const { cliente } = useAutenticacao();
  const [carrinho, setCarrinho] = useState<Carrinho | null>(null);
  const [carregando, setCarregando] = useState(false);

  const recarregarCarrinho = useCallback(async () => {
    setCarregando(true);
    try {
      const dados = await obterCarrinhoApi();
      setCarrinho(dados);
    } catch {
      setCarrinho(null);
    } finally {
      setCarregando(false);
    }
  }, []);

  useEffect(() => {
    void recarregarCarrinho();
  }, [recarregarCarrinho, cliente?.id]);

  const adicionarItem = useCallback(async (produtoId: string, variacaoId: string | null, quantidade: number) => {
    const atualizado = await adicionarItemCarrinhoApi(produtoId, variacaoId, quantidade);
    setCarrinho(atualizado);
  }, []);

  const atualizarQuantidade = useCallback(async (itemId: string, quantidade: number) => {
    const atualizado = await atualizarQuantidadeItemApi(itemId, quantidade);
    setCarrinho(atualizado);
  }, []);

  const removerItem = useCallback(async (itemId: string) => {
    const atualizado = await removerItemCarrinhoApi(itemId);
    setCarrinho(atualizado);
  }, []);

  const aplicarCupom = useCallback(async (codigo: string) => {
    const atualizado = await aplicarCupomCarrinhoApi(codigo);
    setCarrinho(atualizado);
  }, []);

  const removerCupom = useCallback(async () => {
    const atualizado = await removerCupomCarrinhoApi();
    setCarrinho(atualizado);
  }, []);

  return (
    <ContextoCarrinho.Provider
      value={{
        carrinho,
        carregando,
        recarregarCarrinho,
        adicionarItem,
        atualizarQuantidade,
        removerItem,
        aplicarCupom,
        removerCupom,
      }}
    >
      {children}
    </ContextoCarrinho.Provider>
  );
}
