import React from 'react';
import { createRoot } from 'react-dom/client';
import { ProvedorRegrasComerciais } from '@/estados/ContextoRegrasComerciais';
import { ProvedorAutenticacao } from '@/estados/ContextoAutenticacao';
import { ProvedorCarrinho } from '@/estados/ContextoCarrinho';
import { RotasAplicacao } from '@/rotas/RotasAplicacao';
import '@/estilos/tokens.css';
import '@/estilos/global.css';

createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <ProvedorRegrasComerciais>
      <ProvedorAutenticacao>
        <ProvedorCarrinho>
          <RotasAplicacao />
        </ProvedorCarrinho>
      </ProvedorAutenticacao>
    </ProvedorRegrasComerciais>
  </React.StrictMode>
);
