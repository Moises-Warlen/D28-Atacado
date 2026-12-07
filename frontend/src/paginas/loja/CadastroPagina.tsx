import { FormEvent, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAutenticacao } from '@/hooks/useAutenticacao';
import { consultarCepApi } from '@/servicos/comprasServico';
import { TipoPessoa } from '@/tipagens/clientes';

export function CadastroPagina() {
  const { cadastrar } = useAutenticacao();
  const navegar = useNavigate();

  const [tipoPessoa, setTipoPessoa] = useState<TipoPessoa>('PessoaFisica');
  const [nomeCompleto, setNomeCompleto] = useState('');
  const [documento, setDocumento] = useState('');
  const [email, setEmail] = useState('');
  const [telefone, setTelefone] = useState('');
  const [whatsApp, setWhatsApp] = useState('');
  const [senha, setSenha] = useState('');

  const [cep, setCep] = useState('');
  const [logradouro, setLogradouro] = useState('');
  const [numero, setNumero] = useState('');
  const [complemento, setComplemento] = useState('');
  const [bairro, setBairro] = useState('');
  const [cidade, setCidade] = useState('');
  const [estado, setEstado] = useState('');
  const [aceiteLgpd, setAceiteLgpd] = useState(false);

  const [enviando, setEnviando] = useState(false);
  const [buscandoCep, setBuscandoCep] = useState(false);
  const [erro, setErro] = useState<string | null>(null);

  async function buscarEnderecoPorCep() {
    const digitos = cep.replace(/\D/g, '');
    if (digitos.length !== 8) {
      setErro('Informe um CEP válido com 8 dígitos para consultar o endereço.');
      return;
    }
    setErro(null);
    setBuscandoCep(true);
    try {
      const dados = await consultarCepApi(digitos);
      setLogradouro(dados.logradouro || logradouro);
      setBairro(dados.bairro || bairro);
      setCidade(dados.cidade || cidade);
      setEstado((dados.estado || estado).toUpperCase());
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'CEP não encontrado.');
    } finally {
      setBuscandoCep(false);
    }
  }

  async function enviarCadastro(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setEnviando(true);

    try {
      await cadastrar({
        nomeCompleto,
        tipoPessoa,
        documento: documento.trim() || undefined,
        email,
        telefone,
        whatsApp: whatsApp.trim() || telefone,
        senha,
        aceiteLgpd,
        enderecoInicial: {
          rotulo: 'Principal',
          destinatario: nomeCompleto,
          cep,
          logradouro,
          numero,
          complemento: complemento.trim() || undefined,
          bairro,
          cidade,
          estado,
          principal: true,
        },
      });
      navegar('/minha-conta');
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Não foi possível concluir o cadastro.');
    } finally {
      setEnviando(false);
    }
  }

  return (
    <div className="conteiner secao-loja">
      <div className="formulario-caixa" style={{ maxWidth: '680px' }}>
        <span className="etiqueta-secao">CADASTRO ATACADO D28</span>
        <h1>Solicitar acesso atacado</h1>
        <p style={{ color: 'var(--cor-cinza-600)', fontSize: '13px', marginBottom: '20px' }}>
          Após o envio, seu cadastro entrará em análise pela equipe D28. Assim que aprovado, os
          preços de atacado e a finalização de pedidos serão liberados automaticamente.
        </p>

        {erro && <div className="alerta-erro">{erro}</div>}

        <form onSubmit={enviarCadastro} className="formulario-pilha">
          <div className="filtros-chips">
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
              <input required value={nomeCompleto} onChange={(e) => setNomeCompleto(e.target.value)} />
            </label>

            <label className="campo">
              <span>{tipoPessoa === 'PessoaJuridica' ? 'CNPJ' : 'CPF'}</span>
              <input
                required
                value={documento}
                onChange={(e) => setDocumento(e.target.value)}
                placeholder={tipoPessoa === 'PessoaJuridica' ? '00.000.000/0001-00' : '000.000.000-00'}
              />
            </label>
          </div>

          <div className="formulario-grade-2">
            <label className="campo">
              <span>E-mail</span>
              <input type="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
            </label>

            <label className="campo">
              <span>Senha (mínimo 8 caracteres)</span>
              <input type="password" required minLength={8} value={senha} onChange={(e) => setSenha(e.target.value)} />
            </label>
          </div>

          <div className="formulario-grade-2">
            <label className="campo">
              <span>Telefone</span>
              <input required value={telefone} onChange={(e) => setTelefone(e.target.value)} placeholder="(11) 99999-9999" />
            </label>

            <label className="campo">
              <span>WhatsApp</span>
              <input value={whatsApp} onChange={(e) => setWhatsApp(e.target.value)} placeholder="(11) 99999-9999" />
            </label>
          </div>

          <hr style={{ border: 0, borderTop: '1px solid var(--cor-cinza-200)', margin: '8px 0' }} />
          <span className="etiqueta-secao">ENDEREÇO DE ENTREGA</span>

          <div className="formulario-grade-2">
            <label className="campo">
              <span>CEP</span>
              <div style={{ display: 'flex', gap: '8px' }}>
                <input
                  required
                  value={cep}
                  onChange={(e) => setCep(e.target.value)}
                  onBlur={() => {
                    if (cep.replace(/\D/g, '').length === 8 && !logradouro) {
                      void buscarEnderecoPorCep();
                    }
                  }}
                  placeholder="00000-000"
                  style={{ flex: 1 }}
                />
                <button
                  type="button"
                  className="chip"
                  disabled={buscandoCep}
                  onClick={() => void buscarEnderecoPorCep()}
                >
                  {buscandoCep ? '...' : 'Buscar CEP'}
                </button>
              </div>
            </label>
            <label className="campo">
              <span>Logradouro</span>
              <input required value={logradouro} onChange={(e) => setLogradouro(e.target.value)} />
            </label>
          </div>

          <div className="formulario-grade-3">
            <label className="campo">
              <span>Número</span>
              <input required value={numero} onChange={(e) => setNumero(e.target.value)} />
            </label>
            <label className="campo">
              <span>Complemento</span>
              <input value={complemento} onChange={(e) => setComplemento(e.target.value)} />
            </label>
            <label className="campo">
              <span>Bairro</span>
              <input required value={bairro} onChange={(e) => setBairro(e.target.value)} />
            </label>
          </div>

          <div className="formulario-grade-2">
            <label className="campo">
              <span>Cidade</span>
              <input required value={cidade} onChange={(e) => setCidade(e.target.value)} />
            </label>
            <label className="campo">
              <span>Estado (UF)</span>
              <input required maxLength={2} value={estado} onChange={(e) => setEstado(e.target.value.toUpperCase())} placeholder="SP" />
            </label>
          </div>

          <label className="checkbox-lgpd">
            <input type="checkbox" checked={aceiteLgpd} onChange={(e) => setAceiteLgpd(e.target.checked)} required />
            <span>
              Li e concordo com a{' '}
              <Link to="/privacidade" className="link-sublinhado">
                Política de Privacidade (LGPD)
              </Link>{' '}
              da D28 Atacado.
            </span>
          </label>

          <button type="submit" className="botao-escuro" disabled={enviando}>
            {enviando ? 'ENVIANDO CADASTRO...' : 'FINALIZAR CADASTRO ATACADO'}
          </button>

          <p style={{ fontSize: '13px', color: 'var(--cor-cinza-600)', margin: 0 }}>
            Já possui cadastro?{' '}
            <Link to="/entrar" className="link-sublinhado">
              Entrar na conta
            </Link>
          </p>
        </form>
      </div>
    </div>
  );
}
