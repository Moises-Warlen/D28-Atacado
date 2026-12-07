import React from 'react';
import { createRoot } from 'react-dom/client';
import { ProvedorRegrasComerciais } from '@/estados/ContextoRegrasComerciais';
import { RotasAplicacao } from '@/rotas/RotasAplicacao';
import '@/estilos/tokens.css';
import '@/estilos/global.css';

createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <ProvedorRegrasComerciais>
      <RotasAplicacao />
    </ProvedorRegrasComerciais>
  </React.StrictMode>
);
