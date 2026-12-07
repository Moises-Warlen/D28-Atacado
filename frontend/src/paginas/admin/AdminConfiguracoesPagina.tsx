import { FormEvent, useEffect, useState } from 'react';
import {
  atualizarConfiguracoesAdminApi,
  ConfiguracaoLojaAdmin,
  obterConfiguracoesAdminApi,
} from '@/servicos/adminServico';

export function AdminConfiguracoesPagina() {
  const [cfg, setCfg] = useState<ConfiguracaoLojaAdmin | null>(null);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);
  const [salvando, setSalvando] = useState(false);

  useEffect(() => {
    obterConfiguracoesAdminApi()
      .then(setCfg)
      .catch((e: unknown) => setErro(e instanceof Error ? e.message : 'Erro ao carregar configurações.'));
  }, []);

  async function salvar(e: FormEvent) {
    e.preventDefault();
    if (!cfg) return;
    setErro(null);
    setSucesso(null);
    setSalvando(true);
    try {
      const atualizada = await atualizarConfiguracoesAdminApi(cfg);
      setCfg(atualizada);
      setSucesso('Configurações comerciais salvas com sucesso.');
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao salvar configurações (requer perfil Administrador).');
    } finally {
      setSalvando(false);
    }
  }

  return (
    <section>
      <span className="etiqueta-secao">GESTÃO COMERCIAL</span>
      <h1 style={{ fontFamily: 'var(--fonte-titulo)', fontSize: '38px', fontWeight: 900, textTransform: 'uppercase', margin: '6px 0 18px' }}>
        Configurações da Loja D28
      </h1>

      {erro && <div className="alerta-erro">{erro}</div>}
      {sucesso && <div className="alerta-sucesso">{sucesso}</div>}

      {cfg && (
        <form onSubmit={salvar} className="admin-cartao formulario-pilha" style={{ maxWidth: '720px' }}>
          <div className="formulario-grade-2">
            <label className="campo">
              <span>Nome da Loja</span>
              <input value={cfg.nomeLoja} onChange={(e) => setCfg({ ...cfg, nomeLoja: e.target.value })} required />
            </label>
            <label className="campo">
              <span>Pedido Mínimo Atacado (R$)</span>
              <input
                type="number"
                step="0.01"
                min="1"
                value={cfg.pedidoMinimoAtacado}
                onChange={(e) => setCfg({ ...cfg, pedidoMinimoAtacado: Number(e.target.value) })}
                required
              />
            </label>
          </div>

          <div className="formulario-grade-2">
            <label className="campo">
              <span>WhatsApp Comercial</span>
              <input value={cfg.whatsAppContato ?? ''} onChange={(e) => setCfg({ ...cfg, whatsAppContato: e.target.value })} />
            </label>
            <label className="campo">
              <span>Instagram</span>
              <input value={cfg.instagramUrl ?? ''} onChange={(e) => setCfg({ ...cfg, instagramUrl: e.target.value })} />
            </label>
          </div>

          <label className="checkbox-lgpd">
            <input
              type="checkbox"
              checked={cfg.exigirAprovacaoClienteParaPrecos}
              onChange={(e) => setCfg({ ...cfg, exigirAprovacaoClienteParaPrecos: e.target.checked })}
            />
            <span>Exigir aprovação de cliente para exibir preços de atacado</span>
          </label>

          <button type="submit" className="botao-escuro" disabled={salvando}>
            {salvando ? 'SALVANDO...' : 'SALVAR CONFIGURAÇÕES'}
          </button>
        </form>
      )}
    </section>
  );
}
