import { useContext } from 'react';
import { ContextoRegrasComerciais, type EstadoRegrasComerciais } from '@/estados/ContextoRegrasComerciais';

export function useRegrasComerciais(): EstadoRegrasComerciais {
  return useContext(ContextoRegrasComerciais);
}
