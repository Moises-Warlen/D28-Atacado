import { useEffect, useState } from 'react';
import { verificarSaudeSistemaApi } from '@/servicos/sistemaServico';
import { DashboardAdmin, obterDashboardAdminApi } from '@/servicos/adminServico';
import { StatusSistema } from '@/tipagens/sistema';
import { formatarMoeda } from '@/utilitarios/formatacao';

export function PainelAdminPagina() {
  const [saude, setSaude] = useState<StatusSistema | null>(null);
  const [dash, setDash] = useState<DashboardAdmin | null>(null);
  const [erro, setErro] = useState<string | null>(null);

  useEffect(() => {
    let ativo = true;
    Promise.all([verificarSaudeSistemaApi(), obterDashboardAdminApi()])
      .then(([s, d]) => {
        if (!ativo) return;
        setSaude(s);
        setDash(d);
      })
      .catch((e: unknown) => {
        if (ativo) setErro(e instanceof Error ? e.message : 'Falha ao carregar métricas.');
      });

    return () => {
      ativo = false;
    };
  }, []);

  return (
    <section>
      <span className="etiqueta-secao">GESTÃO COMERCIAL • D28 ATACADO</span>
      <h1 style={{ fontFamily: 'var(--fonte-titulo)', fontSize: '42px', fontWeight: 900, textTransform: 'uppercase', margin: '8px 0 6px' }}>
        Dashboard Executivo
      </h1>

      {erro && <div className="alerta-erro">{erro}</div>}

      <div className="admin-grade-metricas">
        <article className="admin-cartao">
          <span>Total de Vendas Aprovadas</span>
          <strong>{dash ? formatarMoeda(dash.totalVendasAprovadas) : '—'}</strong>
          <p>Últimos 30 dias: {dash ? formatarMoeda(dash.faturamentoPeriodo) : '—'}</p>
        </article>

        <article className="admin-cartao">
          <span>Pedidos Realizados</span>
          <strong>{dash ? dash.pedidosRealizados : '—'}</strong>
          <p>Pendentes / em preparação: {dash ? dash.pedidosPendentes : '—'}</p>
        </article>

        <article className="admin-cartao">
          <span>Clientes Cadastrados</span>
          <strong>{dash ? dash.clientesCadastrados : '—'}</strong>
          <p>Aguardando aprovação: {dash ? dash.clientesAguardandoAprovacao : '—'}</p>
        </article>

        <article className="admin-cartao">
          <span>Produtos Cadastrados</span>
          <strong>{dash ? dash.produtosCadastrados : '—'}</strong>
          <p>Com alerta de estoque baixo: {dash ? dash.produtosComEstoqueBaixo : '—'}</p>
        </article>

        <article className="admin-cartao">
          <span>Pedido Mínimo Atacado</span>
          <strong>{dash ? formatarMoeda(dash.pedidoMinimoConfigurado) : '—'}</strong>
          <p>Regra validada no servidor (sem frete).</p>
        </article>

        <article className="admin-cartao">
          <span>Infraestrutura / Banco</span>
          <strong>{saude ? saude.bancoDeDados : '—'}</strong>
          <p>{saude ? `API ${saude.situacao} (${saude.ambiente})` : 'Verificando...'}</p>
        </article>
      </div>
    </section>
  );
}
