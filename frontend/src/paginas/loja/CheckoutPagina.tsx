import { FormEvent, useEffect, useState } from 'react';
import { Link, Navigate } from 'react-router-dom';
import { CheckCircle2, CreditCard, QrCode, Truck, UserPlus } from 'lucide-react';
import { useAutenticacao } from '@/hooks/useAutenticacao';
import { useCarrinho } from '@/hooks/useCarrinho';
import { adicionarEnderecoApi } from '@/servicos/clientesServico';
import { consultarCepApi, cotarFreteApi, finalizarCheckoutApi } from '@/servicos/comprasServico';
import { MetodoPagamento, OpcaoFrete, PedidoResumo } from '@/tipagens/compras';
import { TipoPessoa } from '@/tipagens/clientes';
import { formatarMoeda } from '@/utilitarios/formatacao';

export function CheckoutPagina() {
  const { cliente, carregando, entrar, cadastrar, recarregarPerfil } = useAutenticacao();
  const { carrinho, recarregarCarrinho } = useCarrinho();

  // Estado de identificação/cadastro rápido direto no checkout (somente na primeira compra)
  const [modoAcesso, setModoAcesso] = useState<'primeira-compra' | 'ja-tenho-conta'>('primeira-compra');
  const [tipoPessoa, setTipoPessoa] = useState<TipoPessoa>('PessoaFisica');
  const [cadNome, setCadNome] = useState('');
  const [cadDocumento, setCadDocumento] = useState('');
  const [cadEmail, setCadEmail] = useState('');
  const [cadWhatsApp, setCadWhatsApp] = useState('');
  const [cadSenha, setCadSenha] = useState('');
  const [cadAceiteLgpd, setCadAceiteLgpd] = useState(true);

  const [loginEmail, setLoginEmail] = useState('');
  const [loginSenha, setLoginSenha] = useState('');
  const [autenticando, setAutenticando] = useState(false);

  // Endereço e CEP
  const [enderecoId, setEnderecoId] = useState<string>('');
  const [mostrarNovoEndereco, setMostrarNovoEndereco] = useState(false);
  const [novoCep, setNovoCep] = useState('');
  const [novoLogradouro, setNovoLogradouro] = useState('');
  const [novoNumero, setNovoNumero] = useState('');
  const [novoComplemento, setNovoComplemento] = useState('');
  const [novoBairro, setNovoBairro] = useState('');
  const [novaCidade, setNovaCidade] = useState('');
  const [novoEstado, setNovoEstado] = useState('');
  const [buscandoCep, setBuscandoCep] = useState(false);
  const [salvandoEndereco, setSalvandoEndereco] = useState(false);

  // Frete e pagamento
  const [opcoesFrete, setOpcoesFrete] = useState<OpcaoFrete[]>([]);
  const [avisoFrete, setAvisoFrete] = useState<string | null>(null);
  const [freteSelecionadoChave, setFreteSelecionadoChave] = useState<string>('');
  const [metodoPagamento, setMetodoPagamento] = useState<MetodoPagamento>('Pix');
  const [parcelas, setParcelas] = useState(1);
  const [observacoes, setObservacoes] = useState('');

  const [enviando, setEnviando] = useState(false);
  const [erro, setErro] = useState<string | null>(null);
  const [pedidoConfirmado, setPedidoConfirmado] = useState<PedidoResumo | null>(null);

  useEffect(() => {
    if (cliente && cliente.enderecos.length > 0 && !enderecoId) {
      const principal = cliente.enderecos.find((e) => e.principal) ?? cliente.enderecos[0];
      setEnderecoId(principal.id);
    }
  }, [cliente, enderecoId]);

  const cepParaCotacao =
    cliente?.enderecos.find((e) => e.id === enderecoId)?.cep ??
    (novoCep.replace(/\D/g, '').length === 8 ? novoCep.replace(/\D/g, '') : '');

  useEffect(() => {
    if (!cepParaCotacao || !carrinho) return;

    cotarFreteApi(cepParaCotacao, carrinho.subtotalProdutos)
      .then((resp) => {
        setOpcoesFrete(resp.opcoes);
        setAvisoFrete(resp.aviso ?? null);
        if (resp.opcoes.length > 0) {
          const primeira = resp.opcoes[0];
          setFreteSelecionadoChave(primeira.regraFreteId ?? primeira.codigoServicoExterno ?? '');
        } else {
          setFreteSelecionadoChave('');
        }
      })
      .catch(() => {
        setOpcoesFrete([]);
        setAvisoFrete('Não foi possível cotar frete no momento.');
      });
  }, [cepParaCotacao, carrinho]);

  async function buscarCepAtual() {
    const digitos = novoCep.replace(/\D/g, '');
    if (digitos.length !== 8) {
      setErro('Informe um CEP válido com 8 dígitos.');
      return;
    }
    setErro(null);
    setBuscandoCep(true);
    try {
      const dados = await consultarCepApi(digitos);
      setNovoLogradouro(dados.logradouro);
      setNovoBairro(dados.bairro);
      setNovaCidade(dados.cidade);
      setNovoEstado(dados.estado.toUpperCase());
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'CEP não encontrado.');
    } finally {
      setBuscandoCep(false);
    }
  }

  async function fazerLoginNoCheckout(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setAutenticando(true);
    try {
      const logado = await entrar(loginEmail, loginSenha);
      await recarregarCarrinho();
      if (logado.enderecos.length > 0) {
        setEnderecoId(logado.enderecos[0].id);
      }
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'E-mail ou senha inválidos.');
    } finally {
      setAutenticando(false);
    }
  }

  if (carregando) {
    return (
      <div className="conteiner secao-loja">
        <p className="texto-estado">Preparando checkout...</p>
      </div>
    );
  }

  if (pedidoConfirmado) {
    return (
      <div className="conteiner secao-loja">
        <section className="cartao-informativo">
          <CheckCircle2 size={34} />
          <span className="etiqueta-secao" style={{ display: 'block', marginTop: '12px' }}>
            PEDIDO REGISTRADO COM SUCESSO
          </span>
          <h1>Pedido {pedidoConfirmado.numeroPedido}</h1>
          <p>
            Status do pedido: <strong>{pedidoConfirmado.status}</strong> • Total:{' '}
            <strong>{formatarMoeda(pedidoConfirmado.valorTotal)}</strong>
          </p>

          {pedidoConfirmado.pagamento && (
            <div className="admin-cartao" style={{ marginBottom: '20px' }}>
              <span>PAGAMENTO ({pedidoConfirmado.pagamento.metodo})</span>
              <strong style={{ fontSize: '22px' }}>{pedidoConfirmado.pagamento.status}</strong>
              <p>Provedor: {pedidoConfirmado.pagamento.provedor}</p>
              {pedidoConfirmado.pagamento.codigoPixCopiaCola && (
                <div style={{ marginTop: '12px' }}>
                  <label className="campo">
                    <span>Código Pix Copia e Cola</span>
                    <textarea readOnly rows={3} value={pedidoConfirmado.pagamento.codigoPixCopiaCola} />
                  </label>
                </div>
              )}
            </div>
          )}

          <div style={{ display: 'flex', gap: '12px', flexWrap: 'wrap' }}>
            <Link to="/minha-conta" className="botao-escuro">
              ACOMPANHAR MEUS PEDIDOS
            </Link>
            <Link to="/catalogo" className="chip">
              VOLTAR À LOJA
            </Link>
          </div>
        </section>
      </div>
    );
  }

  if (!carrinho || !carrinho.atingiuPedidoMinimo) {
    return <Navigate to="/sacola" replace />;
  }

  const freteSelecionado = opcoesFrete.find(
    (o) => (o.regraFreteId ?? o.codigoServicoExterno ?? '') === freteSelecionadoChave
  );
  const valorFrete = freteSelecionado?.valor ?? 0;
  const totalFinal = carrinho.totalComDescontoSemFrete + valorFrete;

  async function finalizarPedido(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setEnviando(true);

    try {
      let enderecoFinalId = enderecoId;

      // Se for primeira compra (visitante ainda sem login), faz o cadastro rápido e já fecha o pedido na sequência!
      if (!cliente) {
        if (modoAcesso === 'ja-tenho-conta') {
          setErro('Entre na sua conta acima antes de confirmar o pedido.');
          setEnviando(false);
          return;
        }

        const novoCliente = await cadastrar({
          nomeCompleto: cadNome,
          tipoPessoa,
          documento: cadDocumento.trim() || undefined,
          email: cadEmail,
          telefone: cadWhatsApp,
          whatsApp: cadWhatsApp,
          senha: cadSenha,
          aceiteLgpd: cadAceiteLgpd,
          enderecoInicial: {
            rotulo: 'Principal',
            destinatario: cadNome,
            cep: novoCep,
            logradouro: novoLogradouro,
            numero: novoNumero,
            complemento: novoComplemento.trim() || undefined,
            bairro: novoBairro,
            cidade: novaCidade,
            estado: novoEstado,
            principal: true,
          },
        });

        enderecoFinalId = novoCliente.enderecos[0]?.id ?? '';
        setEnderecoId(enderecoFinalId);
      }

      if (!enderecoFinalId) {
        setErro('Selecione ou informe um endereço de entrega para continuar.');
        setEnviando(false);
        return;
      }

      const criado = await finalizarCheckoutApi({
        enderecoClienteId: enderecoFinalId,
        regraFreteId: freteSelecionado?.regraFreteId ?? null,
        codigoServicoFreteExterno: freteSelecionado?.codigoServicoExterno ?? null,
        metodoPagamento,
        parcelas: metodoPagamento === 'CartaoCredito' ? parcelas : 1,
        cupomCodigo: carrinho!.cupomCodigo ?? null,
        observacoes: observacoes.trim() || null,
      });

      setPedidoConfirmado(criado);
      await recarregarCarrinho();
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Erro ao finalizar pedido.');
    } finally {
      setEnviando(false);
    }
  }

  return (
    <div className="conteiner secao-loja">
      <div className="secao-cabecalho">
        <div>
          <span className="etiqueta-secao">FINALIZAÇÃO SEGURA ATACADO</span>
          <h1>CHECKOUT DZ8</h1>
        </div>
        <Link to="/sacola" className="link-sublinhado">
          Voltar para a sacola
        </Link>
      </div>

      {erro && <div className="alerta-erro">{erro}</div>}

      <form onSubmit={finalizarPedido} className="sacola-grade">
        <div className="formulario-pilha">
          {!cliente ? (
            <section className="admin-cartao">
              <div style={{ display: 'flex', alignItems: 'center', gap: '8px', marginBottom: '10px' }}>
                <UserPlus size={16} />
                <span>1. IDENTIFICAÇÃO E ENDEREÇO</span>
              </div>

              <div className="alerta-sucesso" style={{ marginBottom: '16px' }}>
                <strong>Cadastro rápido — somente na primeira compra!</strong> Não precisa aguardar
                aprovação: preencha seus dados uma única vez agora e finalize seu pedido na hora.
                Nas próximas compras basta entrar com seu e-mail e senha.
              </div>

              <div className="filtros-chips" style={{ marginBottom: '16px' }}>
                <button
                  type="button"
                  className={modoAcesso === 'primeira-compra' ? 'chip ativo' : 'chip'}
                  onClick={() => setModoAcesso('primeira-compra')}
                >
                  Primeira compra (Cadastro rápido)
                </button>
                <button
                  type="button"
                  className={modoAcesso === 'ja-tenho-conta' ? 'chip ativo' : 'chip'}
                  onClick={() => setModoAcesso('ja-tenho-conta')}
                >
                  Já tenho conta (Entrar)
                </button>
              </div>

              {modoAcesso === 'ja-tenho-conta' ? (
                <div className="formulario-pilha">
                  <div className="formulario-grade-2">
                    <label className="campo">
                      <span>E-mail</span>
                      <input type="email" value={loginEmail} onChange={(e) => setLoginEmail(e.target.value)} placeholder="seu@email.com" />
                    </label>
                    <label className="campo">
                      <span>Senha</span>
                      <input type="password" value={loginSenha} onChange={(e) => setLoginSenha(e.target.value)} />
                    </label>
                  </div>
                  <button
                    type="button"
                    className="botao-escuro"
                    disabled={autenticando}
                    onClick={(e) => void fazerLoginNoCheckout(e)}
                  >
                    {autenticando ? 'ENTRANDO...' : 'ENTRAR E CARREGAR MEU ENDEREÇO'}
                  </button>
                </div>
              ) : (
                <div className="formulario-pilha">
                  <div className="filtros-chips" style={{ marginBottom: '4px' }}>
                    <button
                      type="button"
                      className={tipoPessoa === 'PessoaFisica' ? 'chip ativo' : 'chip'}
                      onClick={() => setTipoPessoa('PessoaFisica')}
                    >
                      Pessoa Física (CPF)
                    </button>
                    <button
                      type="button"
                      className={tipoPessoa === 'PessoaJuridica' ? 'chip ativo' : 'chip'}
                      onClick={() => setTipoPessoa('PessoaJuridica')}
                    >
                      Pessoa Jurídica (CNPJ)
                    </button>
                  </div>

                  <div className="formulario-grade-2">
                    <label className="campo">
                      <span>{tipoPessoa === 'PessoaJuridica' ? 'Razão Social / Nome' : 'Nome completo'}</span>
                      <input required value={cadNome} onChange={(e) => setCadNome(e.target.value)} />
                    </label>
                    <label className="campo">
                      <span>{tipoPessoa === 'PessoaJuridica' ? 'CNPJ' : 'CPF'}</span>
                      <input
                        required
                        value={cadDocumento}
                        onChange={(e) => setCadDocumento(e.target.value)}
                        placeholder={tipoPessoa === 'PessoaJuridica' ? '00.000.000/0001-00' : '000.000.000-00'}
                      />
                    </label>
                  </div>

                  <div className="formulario-grade-3">
                    <label className="campo">
                      <span>E-mail</span>
                      <input type="email" required value={cadEmail} onChange={(e) => setCadEmail(e.target.value)} />
                    </label>
                    <label className="campo">
                      <span>WhatsApp / Telefone</span>
                      <input required value={cadWhatsApp} onChange={(e) => setCadWhatsApp(e.target.value)} placeholder="(11) 99999-9999" />
                    </label>
                    <label className="campo">
                      <span>Crie uma senha (mín. 8)</span>
                      <input type="password" required minLength={8} value={cadSenha} onChange={(e) => setCadSenha(e.target.value)} />
                    </label>
                  </div>

                  <hr style={{ border: 0, borderTop: '1px solid var(--cor-cinza-200)', margin: '6px 0' }} />
                  <span>ENDEREÇO DE ENTREGA (PREENCHIMENTO POR CEP)</span>

                  <div className="formulario-grade-2">
                    <label className="campo">
                      <span>CEP</span>
                      <div style={{ display: 'flex', gap: '8px' }}>
                        <input
                          required
                          value={novoCep}
                          onChange={(e) => setNovoCep(e.target.value)}
                          onBlur={() => {
                            if (novoCep.replace(/\D/g, '').length === 8 && !novoLogradouro) {
                              void buscarCepAtual();
                            }
                          }}
                          placeholder="00000-000"
                          style={{ flex: 1 }}
                        />
                        <button type="button" className="chip" disabled={buscandoCep} onClick={() => void buscarCepAtual()}>
                          {buscandoCep ? '...' : 'Buscar CEP'}
                        </button>
                      </div>
                    </label>
                    <label className="campo">
                      <span>Logradouro</span>
                      <input required value={novoLogradouro} onChange={(e) => setNovoLogradouro(e.target.value)} />
                    </label>
                  </div>

                  <div className="formulario-grade-3">
                    <label className="campo">
                      <span>Número</span>
                      <input required value={novoNumero} onChange={(e) => setNovoNumero(e.target.value)} />
                    </label>
                    <label className="campo">
                      <span>Complemento</span>
                      <input value={novoComplemento} onChange={(e) => setNovoComplemento(e.target.value)} />
                    </label>
                    <label className="campo">
                      <span>Bairro</span>
                      <input required value={novoBairro} onChange={(e) => setNovoBairro(e.target.value)} />
                    </label>
                  </div>

                  <div className="formulario-grade-2">
                    <label className="campo">
                      <span>Cidade</span>
                      <input required value={novaCidade} onChange={(e) => setNovaCidade(e.target.value)} />
                    </label>
                    <label className="campo">
                      <span>Estado (UF)</span>
                      <input required maxLength={2} value={novoEstado} onChange={(e) => setNovoEstado(e.target.value.toUpperCase())} placeholder="SP" />
                    </label>
                  </div>

                  <label className="checkbox-lgpd">
                    <input type="checkbox" checked={cadAceiteLgpd} onChange={(e) => setCadAceiteLgpd(e.target.checked)} required />
                    <span>
                      Concordo com a{' '}
                      <Link to="/privacidade" className="link-sublinhado">
                        Política de Privacidade (LGPD)
                      </Link>{' '}
                      da DZ8 Atacado.
                    </span>
                  </label>
                </div>
              )}
            </section>
          ) : (
            <>
              <section className="admin-cartao">
                <span>1. IDENTIFICAÇÃO DO CLIENTE</span>
                <p style={{ marginTop: '8px', color: 'var(--cor-preto-carvao)' }}>
                  <strong>{cliente.nomeCompleto}</strong> • {cliente.email} • WhatsApp {cliente.whatsApp}
                </p>
              </section>

              <section className="admin-cartao">
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '12px' }}>
                  <span>2. ENDEREÇO DE ENTREGA</span>
                  <button
                    type="button"
                    className="chip"
                    onClick={() => setMostrarNovoEndereco((v) => !v)}
                  >
                    {mostrarNovoEndereco ? 'Fechar' : '+ Novo endereço por CEP'}
                  </button>
                </div>

                {mostrarNovoEndereco && (
                  <div className="formulario-pilha" style={{ marginTop: '14px', padding: '14px', border: '1px solid var(--cor-cinza-200)' }}>
                    <div className="formulario-grade-2">
                      <label className="campo">
                        <span>CEP</span>
                        <div style={{ display: 'flex', gap: '8px' }}>
                          <input value={novoCep} onChange={(e) => setNovoCep(e.target.value)} placeholder="00000-000" style={{ flex: 1 }} />
                          <button type="button" className="chip" disabled={buscandoCep} onClick={() => void buscarCepAtual()}>
                            {buscandoCep ? '...' : 'Buscar CEP'}
                          </button>
                        </div>
                      </label>
                      <label className="campo">
                        <span>Logradouro</span>
                        <input value={novoLogradouro} onChange={(e) => setNovoLogradouro(e.target.value)} />
                      </label>
                    </div>
                    <div className="formulario-grade-3">
                      <label className="campo">
                        <span>Número</span>
                        <input value={novoNumero} onChange={(e) => setNovoNumero(e.target.value)} />
                      </label>
                      <label className="campo">
                        <span>Bairro</span>
                        <input value={novoBairro} onChange={(e) => setNovoBairro(e.target.value)} />
                      </label>
                      <label className="campo">
                        <span>Cidade / UF</span>
                        <div style={{ display: 'flex', gap: '6px' }}>
                          <input value={novaCidade} onChange={(e) => setNovaCidade(e.target.value)} placeholder="Cidade" style={{ flex: 1 }} />
                          <input maxLength={2} value={novoEstado} onChange={(e) => setNovoEstado(e.target.value.toUpperCase())} placeholder="UF" style={{ width: '56px' }} />
                        </div>
                      </label>
                    </div>
                    <button
                      type="button"
                      className="botao-escuro"
                      disabled={salvandoEndereco}
                      onClick={async () => {
                        setErro(null);
                        setSalvandoEndereco(true);
                        try {
                          const criado = await adicionarEnderecoApi({
                            rotulo: `Entrega ${novaCidade || novoCep}`,
                            destinatario: cliente.nomeCompleto,
                            cep: novoCep,
                            logradouro: novoLogradouro,
                            numero: novoNumero,
                            bairro: novoBairro,
                            cidade: novaCidade,
                            estado: novoEstado,
                            principal: false,
                          });
                          await recarregarPerfil();
                          setEnderecoId(criado.id);
                          setMostrarNovoEndereco(false);
                        } catch (ex: unknown) {
                          setErro(ex instanceof Error ? ex.message : 'Erro ao salvar endereço.');
                        } finally {
                          setSalvandoEndereco(false);
                        }
                      }}
                    >
                      {salvandoEndereco ? 'SALVANDO...' : 'SALVAR ENDEREÇO E CALCULAR FRETE'}
                    </button>
                  </div>
                )}

                {cliente.enderecos.length === 0 ? (
                  <p>Nenhum endereço cadastrado. Clique em &quot;+ Novo endereço por CEP&quot; acima para informar o destino.</p>
                ) : (
                  <div className="formulario-pilha" style={{ marginTop: '12px' }}>
                    {cliente.enderecos.map((end) => (
                      <label key={end.id} className="opcao-radio-cartao">
                        <input
                          type="radio"
                          name="endereco"
                          checked={enderecoId === end.id}
                          onChange={() => setEnderecoId(end.id)}
                        />
                        <div>
                          <strong>{end.rotulo}</strong>
                          <p>
                            {end.logradouro}, {end.numero} — {end.bairro}, {end.cidade}/{end.estado} • CEP {end.cep}
                          </p>
                        </div>
                      </label>
                    ))}
                  </div>
                )}
              </section>
            </>
          )}

          <section className="admin-cartao">
            <span style={{ display: 'inline-flex', alignItems: 'center', gap: '6px' }}>
              <Truck size={14} /> {cliente ? '3.' : '2.'} MODALIDADE DE FRETE
            </span>
            {opcoesFrete.length > 0 ? (
              <div className="formulario-pilha" style={{ marginTop: '12px' }}>
                {opcoesFrete.map((op) => {
                  const chave = op.regraFreteId ?? op.codigoServicoExterno ?? op.nome;
                  return (
                    <label key={chave} className="opcao-radio-cartao">
                      <input
                        type="radio"
                        name="frete"
                        checked={freteSelecionadoChave === chave}
                        onChange={() => setFreteSelecionadoChave(chave)}
                      />
                      <div style={{ flex: 1, display: 'flex', justifyContent: 'space-between', gap: '12px' }}>
                        <div>
                          <strong>{op.nome}</strong> ({op.modalidade})
                          <p>Prazo estimado: {op.prazoEstimadoDias} dia(s) útil(eis)</p>
                        </div>
                        <strong>{op.freteGratis ? 'GRÁTIS' : formatarMoeda(op.valor)}</strong>
                      </div>
                    </label>
                  );
                })}
              </div>
            ) : (
              <p style={{ marginTop: '8px' }}>
                {cepParaCotacao
                  ? (avisoFrete ?? 'Nenhuma modalidade configurada para o CEP selecionado.')
                  : 'Informe seu CEP acima para calcular automaticamente as opções de entrega.'}
              </p>
            )}
          </section>

          <section className="admin-cartao">
            <span>{cliente ? '4.' : '3.'} FORMA DE PAGAMENTO</span>
            <div className="filtros-chips" style={{ marginTop: '12px', marginBottom: '12px' }}>
              <button
                type="button"
                className={metodoPagamento === 'Pix' ? 'chip ativo' : 'chip'}
                onClick={() => setMetodoPagamento('Pix')}
              >
                <QrCode size={14} /> Pix
              </button>
              <button
                type="button"
                className={metodoPagamento === 'CartaoCredito' ? 'chip ativo' : 'chip'}
                onClick={() => setMetodoPagamento('CartaoCredito')}
              >
                <CreditCard size={14} /> Cartão de Crédito
              </button>
              <button
                type="button"
                className={metodoPagamento === 'CartaoDebito' ? 'chip ativo' : 'chip'}
                onClick={() => setMetodoPagamento('CartaoDebito')}
              >
                <CreditCard size={14} /> Cartão de Débito
              </button>
            </div>

            {metodoPagamento === 'CartaoCredito' && (
              <label className="campo" style={{ maxWidth: '220px' }}>
                <span>Parcelas</span>
                <select value={parcelas} onChange={(e) => setParcelas(Number(e.target.value))}>
                  {[1, 2, 3, 4, 5, 6].map((n) => (
                    <option key={n} value={n}>
                      {n}x de {formatarMoeda(totalFinal / n)}
                    </option>
                  ))}
                </select>
              </label>
            )}

            <label className="campo" style={{ marginTop: '12px' }}>
              <span>Observações do pedido (opcional)</span>
              <textarea
                rows={2}
                value={observacoes}
                onChange={(e) => setObservacoes(e.target.value)}
                placeholder="Ex.: preferência de horário de entrega ou transportadora..."
              />
            </label>
          </section>
        </div>

        <aside className="admin-cartao resumo-sacola">
          <span>RESUMO FINAL</span>

          <div style={{ margin: '14px 0', display: 'flex', flexDirection: 'column', gap: '8px' }}>
            {carrinho.itens.map((item) => (
              <div key={item.id} className="linha-resumo" style={{ fontSize: '12px' }}>
                <span>
                  {item.quantidade}x {item.nomeProduto} {item.tamanho ? `(${item.tamanho})` : ''}
                </span>
                <span>{formatarMoeda(item.subtotal)}</span>
              </div>
            ))}
          </div>

          <div className="linha-resumo">
            <span>Produtos</span>
            <span>{formatarMoeda(carrinho.subtotalProdutos)}</span>
          </div>
          {carrinho.valorDesconto > 0 && (
            <div className="linha-resumo">
              <span>Descontos ({carrinho.cupomCodigo})</span>
              <span>- {formatarMoeda(carrinho.valorDesconto)}</span>
            </div>
          )}
          <div className="linha-resumo">
            <span>Frete</span>
            <span>{formatarMoeda(valorFrete)}</span>
          </div>
          <div className="linha-resumo total">
            <span>Total do Pedido</span>
            <strong>{formatarMoeda(totalFinal)}</strong>
          </div>

          <button type="submit" className="botao-escuro" disabled={enviando} style={{ width: '100%', marginTop: '18px' }}>
            {enviando
              ? 'PROCESSANDO PEDIDO...'
              : cliente
                ? 'CONFIRMAR E GERAR PAGAMENTO'
                : 'CADASTRAR E FINALIZAR PEDIDO'}
          </button>
        </aside>
      </form>
    </div>
  );
}
