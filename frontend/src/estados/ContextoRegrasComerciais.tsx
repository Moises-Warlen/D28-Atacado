import { createContext, useEffect, useState, type ReactNode } from 'react';
import { obterRegrasComerciaisApi } from '@/servicos/sistemaServico';
import { RegrasComerciais } from '@/tipagens/sistema';

export interface EstadoRegrasComerciais {
  regras: RegrasComerciais;
  carregando: boolean;
  apiConectada: boolean;
}

const REGRAS_PADRAO: RegrasComerciais = {
  nomeLoja: 'DZ8 Atacado',
  modalidade: 'Atacado',
  pedidoMinimo: 150.0,
  moeda: 'BRL',
  freteContaParaMinimo: false,
  exigirAprovacaoClienteParaPrecos: false,
};

export const ContextoRegrasComerciais = createContext<EstadoRegrasComerciais>({
  regras: REGRAS_PADRAO,
  carregando: false,
  apiConectada: false,
});

export function ProvedorRegrasComerciais({ children }: { children: ReactNode }) {
  const [regras, setRegras] = useState<RegrasComerciais>(REGRAS_PADRAO);
  const [carregando, setCarregando] = useState(true);
  const [apiConectada, setApiConectada] = useState(false);

  useEffect(() => {
    let ativo = true;

    obterRegrasComerciaisApi()
      .then((dados) => {
        if (!ativo) return;
        setRegras(dados);
        setApiConectada(true);
      })
      .catch(() => {
        if (!ativo) return;
        setApiConectada(false);
      })
      .finally(() => {
        if (ativo) setCarregando(false);
      });

    return () => {
      ativo = false;
    };
  }, []);

  return (
    <ContextoRegrasComerciais.Provider value={{ regras, carregando, apiConectada }}>
      {children}
    </ContextoRegrasComerciais.Provider>
  );
}
