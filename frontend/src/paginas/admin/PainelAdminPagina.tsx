import { useEffect, useState } from 'react';
import { verificarSaudeSistemaApi } from '@/servicos/sistemaServico';
import { StatusSistema } from '@/tipagens/sistema';
import { useRegrasComerciais } from '@/hooks/useRegrasComerciais';
import { formatarMoeda } from '@/utilitarios/formatacao';

export function PainelAdminPagina() {
  const { regras, apiConectada } = useRegrasComerciais();
  const [saude, setSaude] = useState<StatusSistema | null>(null);
  const [erro, setErro] = useState<string | null>(null);

  useEffect(() => {
    let ativo = true;
    verificarSaudeSistemaApi()
      .then((dados) => {
        if (ativo) setSaude(dados);
      })
      .catch((e: unknown) => {
        if (ativo) {
          setErro(e instanceof Error ? e.message : 'API indisponível no momento.');
        }
      });

    return () => {
      ativo = false;
    };
  }, []);

  return (
    <section>
      <span className="etiqueta-secao">FASE 1 • FUNDAÇÃO OPERACIONAL</span>
      <h1
        style={{
          fontFamily: 'var(--fonte-titulo)',
          fontSize: '42px',
          fontWeight: 900,
          textTransform: 'uppercase',
          margin: '8px 0 6px',
        }}
      >
        Dashboard Administrativo D28
      </h1>
      <p style={{ color: 'var(--cor-cinza-600)', fontSize: '14px', margin: 0 }}>
        Área administrativa independente da loja virtual. Proteção por autenticação JWT e perfis
        (Administrador, Gerente e Operador) será ativada nas Fases 4 e 7.
      </p>

      <div className="admin-grade-metricas">
        <article className="admin-cartao">
          <span>Status da API</span>
          <strong>{saude ? saude.situacao : apiConectada ? 'Operacional' : 'Desconectada'}</strong>
          <p>{erro ?? (saude ? `Ambiente: ${saude.ambiente}` : 'Consultando /api/saude...')}</p>
        </article>

        <article className="admin-cartao">
          <span>PostgreSQL</span>
          <strong>{saude ? saude.bancoDeDados : 'Aguardando'}</strong>
          <p>Conexão verificada diretamente via EF Core / Npgsql.</p>
        </article>

        <article className="admin-cartao">
          <span>Pedido Mínimo Atacado</span>
          <strong>{formatarMoeda(regras.pedidoMinimo, regras.moeda)}</strong>
          <p>Frete excluído do mínimo • Configurável pelo administrador.</p>
        </article>
      </div>
    </section>
  );
}
