import { useEffect, useState } from 'react';
import {
  alterarStatusPedidoAdminApi,
  listarPedidosAdminApi,
  registrarRastreamentoAdminApi,
} from '@/servicos/adminServico';
import { PedidoResumo, StatusPedido } from '@/tipagens/compras';
import { formatarMoeda } from '@/utilitarios/formatacao';

const STATUS_DISPONIVEIS: StatusPedido[] = [
  'AguardandoPagamento',
  'PagamentoAprovado',
  'EmPreparacao',
  'Enviado',
  'EmTransporte',
  'Entregue',
  'Cancelado',
];

export function AdminPedidosPagina() {
  const [pedidos, setPedidos] = useState<PedidoResumo[]>([]);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);
  const [codigosRastreio, setCodigosRastreio] = useState<Record<string, string>>({});

  async function carregar() {
    try {
      const resp = await listarPedidosAdminApi();
      setPedidos(resp.itens);
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : 'Erro ao listar pedidos.');
    }
  }

  useEffect(() => {
    void carregar();
  }, []);

  return (
    <section>
      <span className="etiqueta-secao">OPERAÇÃO E LOGÍSTICA</span>
      <h1 style={{ fontFamily: 'var(--fonte-titulo)', fontSize: '38px', fontWeight: 900, textTransform: 'uppercase', margin: '6px 0 18px' }}>
        Pedidos e Rastreamento
      </h1>

      {erro && <div className="alerta-erro">{erro}</div>}
      {sucesso && <div className="alerta-sucesso">{sucesso}</div>}

      <div className="admin-cartao" style={{ overflowX: 'auto' }}>
        <table className="tabela-admin">
          <thead>
            <tr>
              <th>Pedido</th>
              <th>Total</th>
              <th>Pagamento</th>
              <th>Status</th>
              <th>Rastreamento</th>
            </tr>
          </thead>
          <tbody>
            {pedidos.map((p) => (
              <tr key={p.id}>
                <td>
                  <strong>{p.numeroPedido}</strong>
                  <br />
                  <small>{p.itens.length} item(ns)</small>
                </td>
                <td>{formatarMoeda(p.valorTotal)}</td>
                <td>{p.pagamento ? `${p.pagamento.metodo} (${p.pagamento.status})` : '—'}</td>
                <td>
                  <select
                    value={p.status}
                    onChange={async (e) => {
                      setErro(null);
                      setSucesso(null);
                      try {
                        await alterarStatusPedidoAdminApi(p.id, e.target.value as StatusPedido);
                        setSucesso(`Status do pedido ${p.numeroPedido} atualizado.`);
                        await carregar();
                      } catch (ex: unknown) {
                        setErro(ex instanceof Error ? ex.message : 'Não foi possível alterar status.');
                      }
                    }}
                  >
                    {STATUS_DISPONIVEIS.map((st) => (
                      <option key={st} value={st}>
                        {st}
                      </option>
                    ))}
                  </select>
                </td>
                <td>
                  {p.rastreamento ? (
                    <span className="selo-cinza">{p.rastreamento.codigoRastreamento}</span>
                  ) : (
                    <div style={{ display: 'flex', gap: '6px' }}>
                      <input
                        placeholder="Código rastreio"
                        value={codigosRastreio[p.id] ?? ''}
                        onChange={(e) => setCodigosRastreio((prev) => ({ ...prev, [p.id]: e.target.value }))}
                        style={{ padding: '6px 8px', border: '1px solid var(--cor-cinza-300)', width: '140px' }}
                      />
                      <button
                        type="button"
                        className="chip"
                        onClick={async () => {
                          const cod = codigosRastreio[p.id]?.trim();
                          if (!cod) return;
                          setErro(null);
                          try {
                            await registrarRastreamentoAdminApi(p.id, 'Transportadora', cod);
                            setSucesso(`Rastreamento ${cod} salvo.`);
                            await carregar();
                          } catch (ex: unknown) {
                            setErro(ex instanceof Error ? ex.message : 'Erro ao salvar rastreamento.');
                          }
                        }}
                      >
                        Salvar
                      </button>
                    </div>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  );
}
