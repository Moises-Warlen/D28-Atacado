import { FormEvent, useEffect, useState } from 'react';
import {
  atualizarConfiguracoesAdminApi,
  ConfiguracaoLojaAdmin,
  criarRegraFreteAdminApi,
  listarRegrasFreteAdminApi,
  obterConfiguracoesAdminApi,
  RegraFreteAdmin,
} from '@/servicos/adminServico';
import { formatarMoeda } from '@/utilitarios/formatacao';

export function AdminConfiguracoesPagina() {
  const [cfg, setCfg] = useState<ConfiguracaoLojaAdmin | null>(null);
  const [fretes, setFretes] = useState<RegraFreteAdmin[]>([]);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);
  const [salvando, setSalvando] = useState(false);

  const [nomeFrete, setNomeFrete] = useState('');
  const [modalidadeFrete, setModalidadeFrete] = useState('Transportadora');
  const [tipoFrete, setTipoFrete] = useState<'ValorFixoPorRegiao' | 'GratisAcimaDeValor' | 'RetiradaNaLoja'>('ValorFixoPorRegiao');
  const [ufDestino, setUfDestino] = useState('');
  const [cepInicio, setCepInicio] = useState('');
  const [cepFim, setCepFim] = useState('');
  const [valorFixo, setValorFixo] = useState('29.90');
  const [minimoGratis, setMinimoGratis] = useState('');
  const [prazoDias, setPrazoDias] = useState('5');

  async function carregar() {
    try {
      const [c, f] = await Promise.all([
        obterConfiguracoesAdminApi(),
        listarRegrasFreteAdminApi().catch(() => []),
      ]);
      setCfg(c);
      setFretes(f);
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : 'Erro ao carregar configurações.');
    }
  }

  useEffect(() => {
    void carregar();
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

  async function salvarRegraFrete(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setSucesso(null);
    try {
      await criarRegraFreteAdminApi({
        nome: nomeFrete,
        modalidade: modalidadeFrete,
        tipoCalculo: tipoFrete,
        valorFixo: tipoFrete === 'RetiradaNaLoja' ? 0 : Number(valorFixo),
        prazoEstimadoDias: Number(prazoDias),
        ufDestino: ufDestino.trim().toUpperCase() || null,
        cepInicio: cepInicio.replace(/\D/g, '') || null,
        cepFim: cepFim.replace(/\D/g, '') || null,
        valorMinimoFreteGratis: minimoGratis ? Number(minimoGratis) : null,
      });
      setNomeFrete('');
      setUfDestino('');
      setCepInicio('');
      setCepFim('');
      setSucesso('Regra de frete cadastrada com sucesso.');
      await carregar();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao cadastrar regra de frete.');
    }
  }

  return (
    <section>
      <span className="etiqueta-secao">GESTÃO COMERCIAL</span>
      <h1 style={{ fontFamily: 'var(--fonte-titulo)', fontSize: '38px', fontWeight: 900, textTransform: 'uppercase', margin: '6px 0 18px' }}>
        Configurações e Frete DZ8
      </h1>

      {erro && <div className="alerta-erro">{erro}</div>}
      {sucesso && <div className="alerta-sucesso">{sucesso}</div>}

      <div className="conta-grade">
        {cfg && (
          <form onSubmit={salvar} className="admin-cartao formulario-pilha">
            <span>REGRAS DA LOJA E ATACADO</span>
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

        <form onSubmit={salvarRegraFrete} className="admin-cartao formulario-pilha">
          <span>CADASTRAR REGRA DE FRETE POR UF / CEP</span>
          <div className="formulario-grade-2">
            <label className="campo">
              <span>Nome da entrega</span>
              <input required value={nomeFrete} onChange={(e) => setNomeFrete(e.target.value)} placeholder="Ex.: Expresso SP" />
            </label>
            <label className="campo">
              <span>Modalidade</span>
              <input required value={modalidadeFrete} onChange={(e) => setModalidadeFrete(e.target.value)} placeholder="PAC / Transportadora / Retirada" />
            </label>
          </div>

          <div className="formulario-grade-3">
            <label className="campo">
              <span>Tipo de cálculo</span>
              <select value={tipoFrete} onChange={(e) => setTipoFrete(e.target.value as typeof tipoFrete)}>
                <option value="ValorFixoPorRegiao">Fixo por região</option>
                <option value="GratisAcimaDeValor">Grátis acima de valor</option>
                <option value="RetiradaNaLoja">Retirada na loja</option>
              </select>
            </label>
            <label className="campo">
              <span>UF (opcional)</span>
              <input maxLength={2} value={ufDestino} onChange={(e) => setUfDestino(e.target.value.toUpperCase())} placeholder="SP (vazio = Brasil)" />
            </label>
            <label className="campo">
              <span>Prazo (dias úteis)</span>
              <input type="number" min="0" required value={prazoDias} onChange={(e) => setPrazoDias(e.target.value)} />
            </label>
          </div>

          <div className="formulario-grade-2">
            <label className="campo">
              <span>Valor do frete (R$)</span>
              <input type="number" step="0.01" min="0" required value={valorFixo} onChange={(e) => setValorFixo(e.target.value)} />
            </label>
            <label className="campo">
              <span>Grátis acima de (R$, opcional)</span>
              <input type="number" step="0.01" min="0" value={minimoGratis} onChange={(e) => setMinimoGratis(e.target.value)} placeholder="Ex.: 600.00" />
            </label>
          </div>

          <div className="formulario-grade-2">
            <label className="campo">
              <span>CEP Inicial (opcional)</span>
              <input value={cepInicio} onChange={(e) => setCepInicio(e.target.value)} placeholder="01000000" />
            </label>
            <label className="campo">
              <span>CEP Final (opcional)</span>
              <input value={cepFim} onChange={(e) => setCepFim(e.target.value)} placeholder="09999999" />
            </label>
          </div>

          <button type="submit" className="botao-escuro">
            ADICIONAR REGRA DE FRETE
          </button>
        </form>
      </div>

      <section className="admin-cartao" style={{ marginTop: '20px', overflowX: 'auto' }}>
        <span>REGRAS DE FRETE CONFIGURADAS ({fretes.length})</span>
        {fretes.length === 0 ? (
          <p>Nenhuma regra de frete cadastrada ainda.</p>
        ) : (
          <table className="tabela-admin" style={{ marginTop: '12px' }}>
            <thead>
              <tr>
                <th>Nome</th>
                <th>Modalidade</th>
                <th>UF / Faixa CEP</th>
                <th>Valor</th>
                <th>Grátis acima de</th>
                <th>Prazo</th>
              </tr>
            </thead>
            <tbody>
              {fretes.map((f) => (
                <tr key={f.id}>
                  <td>{f.nome}</td>
                  <td>{f.modalidade}</td>
                  <td>
                    {f.ufDestino ?? 'Todo Brasil'}
                    {f.cepInicio && f.cepFim ? ` (${f.cepInicio}–${f.cepFim})` : ''}
                  </td>
                  <td>{formatarMoeda(f.valorFixo)}</td>
                  <td>{f.valorMinimoFreteGratis ? formatarMoeda(f.valorMinimoFreteGratis) : '—'}</td>
                  <td>{f.prazoEstimadoDias} dia(s)</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>
    </section>
  );
}
