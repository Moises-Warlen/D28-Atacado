import { useEffect, useState } from 'react';
import { alterarStatusClienteAdminApi, listarClientesAdminApi } from '@/servicos/adminServico';
import { ClienteResumo, StatusCliente } from '@/tipagens/clientes';

export function AdminClientesPagina() {
  const [clientes, setClientes] = useState<ClienteResumo[]>([]);
  const [filtroStatus, setFiltroStatus] = useState<StatusCliente | ''>('');
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);

  async function carregar() {
    try {
      const resp = await listarClientesAdminApi(filtroStatus);
      setClientes(resp.itens);
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : 'Erro ao listar clientes.');
    }
  }

  useEffect(() => {
    void carregar();
  }, [filtroStatus]);

  async function decidir(id: string, acao: 'aprovar' | 'reprovar' | 'bloquear') {
    setErro(null);
    setSucesso(null);
    const motivo = acao === 'aprovar' ? 'Cadastro aprovado pelo painel.' : `Ação ${acao} realizada pelo painel.`;
    try {
      await alterarStatusClienteAdminApi(id, acao, motivo);
      setSucesso(`Cliente atualizado (${acao}) com sucesso.`);
      await carregar();
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : 'Não foi possível atualizar status.');
    }
  }

  return (
    <section>
      <span className="etiqueta-secao">APROVAÇÃO COMERCIAL ATACADO</span>
      <h1 style={{ fontFamily: 'var(--fonte-titulo)', fontSize: '38px', fontWeight: 900, textTransform: 'uppercase', margin: '6px 0 18px' }}>
        Clientes Atacado
      </h1>

      <div className="filtros-chips">
        {(['', 'AguardandoAprovacao', 'Aprovado', 'Reprovado', 'Bloqueado'] as const).map((st) => (
          <button
            key={st || 'todos'}
            type="button"
            className={filtroStatus === st ? 'chip ativo' : 'chip'}
            onClick={() => setFiltroStatus(st)}
          >
            {st || 'Todos'}
          </button>
        ))}
      </div>

      {erro && <div className="alerta-erro">{erro}</div>}
      {sucesso && <div className="alerta-sucesso">{sucesso}</div>}

      <div className="admin-cartao" style={{ overflowX: 'auto' }}>
        <table className="tabela-admin">
          <thead>
            <tr>
              <th>Cliente</th>
              <th>E-mail / WhatsApp</th>
              <th>Documento</th>
              <th>Status</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            {clientes.map((c) => (
              <tr key={c.id}>
                <td>{c.nomeCompleto}</td>
                <td>
                  {c.email}
                  <br />
                  <small>{c.whatsApp}</small>
                </td>
                <td>{c.documento ?? 'Opcional'}</td>
                <td>
                  <span className="selo-cinza">{c.status}</span>
                </td>
                <td style={{ display: 'flex', gap: '6px', flexWrap: 'wrap' }}>
                  <button type="button" className="chip" onClick={() => void decidir(c.id, 'aprovar')}>
                    Aprovar
                  </button>
                  <button type="button" className="chip" onClick={() => void decidir(c.id, 'reprovar')}>
                    Reprovar
                  </button>
                  <button type="button" className="chip" onClick={() => void decidir(c.id, 'bloquear')}>
                    Bloquear
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  );
}
