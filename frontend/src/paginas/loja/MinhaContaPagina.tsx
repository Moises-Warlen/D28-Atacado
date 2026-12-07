import { FormEvent, useEffect, useState } from 'react';
import { Link, Navigate } from 'react-router-dom';
import { LogOut } from 'lucide-react';
import { useAutenticacao } from '@/hooks/useAutenticacao';
import { atualizarMeusDadosApi } from '@/servicos/clientesServico';
import { listarMeusPedidosApi } from '@/servicos/comprasServico';
import { StatusCliente } from '@/tipagens/clientes';
import { PedidoResumo } from '@/tipagens/compras';
import { formatarMoeda } from '@/utilitarios/formatacao';

const ROTULO_STATUS: Record<StatusCliente, string> = {
  AguardandoAprovacao: 'Aguardando aprovação comercial',
  Aprovado: 'Aprovado para compras no atacado',
  Reprovado: 'Cadastro reprovado',
  Bloqueado: 'Conta bloqueada',
};

export function MinhaContaPagina() {
  const { cliente, carregando, sair, recarregarPerfil } = useAutenticacao();

  const [nomeCompleto, setNomeCompleto] = useState(cliente?.nomeCompleto ?? '');
  const [telefone, setTelefone] = useState(cliente?.telefone ?? '');
  const [whatsApp, setWhatsApp] = useState(cliente?.whatsApp ?? '');
  const [salvando, setSalvando] = useState(false);
  const [mensagem, setMensagem] = useState<string | null>(null);
  const [erro, setErro] = useState<string | null>(null);
  const [pedidos, setPedidos] = useState<PedidoResumo[]>([]);

  useEffect(() => {
    if (!cliente) return;
    listarMeusPedidosApi()
      .then(setPedidos)
      .catch(() => setPedidos([]));
  }, [cliente]);

  if (carregando) {
    return (
      <div className="conteiner secao-loja">
        <p className="texto-estado">Carregando sua conta...</p>
      </div>
    );
  }

  if (!cliente) {
    return <Navigate to="/entrar" replace />;
  }

  async function salvarDados(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setMensagem(null);
    setSalvando(true);
    try {
      await atualizarMeusDadosApi(
        nomeCompleto || cliente!.nomeCompleto,
        telefone || cliente!.telefone,
        whatsApp || cliente!.whatsApp
      );
      await recarregarPerfil();
      setMensagem('Dados cadastrais atualizados com sucesso.');
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao atualizar dados.');
    } finally {
      setSalvando(false);
    }
  }

  return (
    <div className="conteiner secao-loja">
      <div className="secao-cabecalho">
        <div>
          <span className="etiqueta-secao">ÁREA DO CLIENTE ATACADO</span>
          <h1>Olá, {cliente.nomeCompleto.split(' ')[0]}</h1>
        </div>
        <button type="button" className="chip" onClick={sair} style={{ display: 'inline-flex', alignItems: 'center', gap: '8px' }}>
          <LogOut size={15} /> Sair da conta
        </button>
      </div>

      <div className="conta-grade">
        <section className="admin-cartao">
          <span>SITUAÇÃO DO CADASTRO ATACADO</span>
          <strong style={{ fontSize: '24px' }}>{ROTULO_STATUS[cliente.status]}</strong>
          {cliente.motivoStatus && <p>Observação: {cliente.motivoStatus}</p>}
          <p>
            {cliente.podeVisualizarPrecosAtacado
              ? 'Seus preços de atacado já estão liberados em todo o catálogo.'
              : 'Os preços e finalização de pedidos serão liberados assim que a equipe DZ8 aprovar seu cadastro.'}
          </p>
          <div style={{ marginTop: '16px' }}>
            <Link to="/catalogo" className="botao-escuro">
              IR PARA O CATÁLOGO
            </Link>
          </div>
        </section>

        <section className="admin-cartao">
          <span>DADOS CADASTRAIS</span>
          {erro && <div className="alerta-erro" style={{ marginTop: '12px' }}>{erro}</div>}
          {mensagem && <div className="alerta-sucesso" style={{ marginTop: '12px' }}>{mensagem}</div>}

          <form onSubmit={salvarDados} className="formulario-pilha" style={{ marginTop: '14px' }}>
            <label className="campo">
              <span>Nome completo</span>
              <input
                value={nomeCompleto || cliente.nomeCompleto}
                onChange={(e) => setNomeCompleto(e.target.value)}
                required
              />
            </label>
            <label className="campo">
              <span>E-mail</span>
              <input value={cliente.email} disabled />
            </label>
            <div className="formulario-grade-2">
              <label className="campo">
                <span>Telefone</span>
                <input
                  value={telefone || cliente.telefone}
                  onChange={(e) => setTelefone(e.target.value)}
                  required
                />
              </label>
              <label className="campo">
                <span>WhatsApp</span>
                <input
                  value={whatsApp || cliente.whatsApp}
                  onChange={(e) => setWhatsApp(e.target.value)}
                  required
                />
              </label>
            </div>
            <button type="submit" className="botao-escuro" disabled={salvando}>
              {salvando ? 'SALVANDO...' : 'ATUALIZAR DADOS'}
            </button>
          </form>
        </section>
      </div>

      <section className="admin-cartao" style={{ marginTop: '20px' }}>
        <span>MEUS PEDIDOS ({pedidos.length})</span>
        {pedidos.length === 0 ? (
          <p>Você ainda não realizou pedidos na DZ8 Atacado.</p>
        ) : (
          <div className="grade-enderecos">
            {pedidos.map((p) => (
              <div key={p.id} className="cartao-endereco">
                <strong>
                  {p.numeroPedido} • {p.status}
                </strong>
                <p>
                  Total: <strong>{formatarMoeda(p.valorTotal)}</strong> ({p.itens.length} item(ns))
                </p>
                {p.rastreamento && (
                  <p>
                    Rastreamento ({p.rastreamento.transportadora}):{' '}
                    <strong>{p.rastreamento.codigoRastreamento}</strong>
                  </p>
                )}
              </div>
            ))}
          </div>
        )}
      </section>

      <section className="admin-cartao" style={{ marginTop: '20px' }}>
        <span>ENDEREÇOS CADASTRADOS ({cliente.enderecos.length})</span>
        {cliente.enderecos.length === 0 ? (
          <p>Nenhum endereço cadastrado ainda.</p>
        ) : (
          <div className="grade-enderecos">
            {cliente.enderecos.map((end) => (
              <div key={end.id} className="cartao-endereco">
                <strong>
                  {end.rotulo} {end.principal ? '• PRINCIPAL' : ''}
                </strong>
                <p>
                  {end.logradouro}, {end.numero} {end.complemento ?? ''}
                </p>
                <p>
                  {end.bairro} — {end.cidade}/{end.estado} • CEP {end.cep}
                </p>
              </div>
            ))}
          </div>
        )}
      </section>
    </div>
  );
}
