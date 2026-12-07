import { useContext } from 'react';
import { ContextoCarrinho, type EstadoCarrinho } from '@/estados/ContextoCarrinho';

export function useCarrinho(): EstadoCarrinho {
  return useContext(ContextoCarrinho);
}
