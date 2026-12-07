import { useContext } from 'react';
import { ContextoAutenticacao, type EstadoAutenticacao } from '@/estados/ContextoAutenticacao';

export function useAutenticacao(): EstadoAutenticacao {
  return useContext(ContextoAutenticacao);
}
