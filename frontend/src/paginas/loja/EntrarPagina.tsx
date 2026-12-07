import { FormEvent, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAutenticacao } from '@/hooks/useAutenticacao';
import { redefinirSenhaApi, solicitarRecuperacaoSenhaApi } from '@/servicos/clientesServico';

export function EntrarPagina() {
  const { entrar } = useAutenticacao();
  const navegar = useNavigate();

  const [aba, setAba] = useState<'login' | 'recuperar'>('login');
  const [email, setEmail] = useState('');
  const [senha, setSenha] = useState('');
  const [tokenRecuperacao, setTokenRecuperacao] = useState('');
  const [novaSenha, setNovaSenha] = useState('');
  const [tokenEnviado, setTokenEnviado] = useState(false);

  const [enviando, setEnviando] = useState(false);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);

  async function enviarLogin(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setSucesso(null);
    setEnviando(true);
    try {
      await entrar(email, senha);
      navegar('/minha-conta');
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Não foi possível entrar.');
    } finally {
      setEnviando(false);
    }
  }

  async function enviarSolicitacaoRecuperacao(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setSucesso(null);
    setEnviando(true);
    try {
      const resp = await solicitarRecuperacaoSenhaApi(email);
      setTokenEnviado(true);
      setSucesso(
        resp.tokenDesenvolvimento
          ? `${resp.mensagem} (Token em desenvolvimento: ${resp.tokenDesenvolvimento})`
          : resp.mensagem
      );
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Falha ao solicitar recuperação.');
    } finally {
      setEnviando(false);
    }
  }

  async function enviarRedefinicao(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setSucesso(null);
    setEnviando(true);
    try {
      const resp = await redefinirSenhaApi(email, tokenRecuperacao, novaSenha);
      setSucesso(resp.mensagem);
      setAba('login');
      setTokenEnviado(false);
      setSenha('');
    } catch (ex: unknown) {
      setErro(ex instanceof Error ? ex.message : 'Não foi possível redefinir a senha.');
    } finally {
      setEnviando(false);
    }
  }

  return (
    <div className="conteiner secao-loja">
      <div className="formulario-caixa">
        <span className="etiqueta-secao">ACESSO ATACADO DZ8</span>
        <h1>{aba === 'login' ? 'Entrar na sua conta' : 'Recuperar senha'}</h1>

        <div className="filtros-chips" style={{ marginBottom: '20px' }}>
          <button
            type="button"
            className={aba === 'login' ? 'chip ativo' : 'chip'}
            onClick={() => { setAba('login'); setErro(null); setSucesso(null); }}
          >
            Entrar
          </button>
          <button
            type="button"
            className={aba === 'recuperar' ? 'chip ativo' : 'chip'}
            onClick={() => { setAba('recuperar'); setErro(null); setSucesso(null); }}
          >
            Esqueci minha senha
          </button>
        </div>

        {erro && <div className="alerta-erro">{erro}</div>}
        {sucesso && <div className="alerta-sucesso">{sucesso}</div>}

        {aba === 'login' ? (
          <form onSubmit={enviarLogin} className="formulario-pilha">
            <label className="campo">
              <span>E-mail</span>
              <input type="email" required value={email} onChange={(e) => setEmail(e.target.value)} placeholder="seu@email.com.br" />
            </label>

            <label className="campo">
              <span>Senha</span>
              <input type="password" required value={senha} onChange={(e) => setSenha(e.target.value)} placeholder="Sua senha" />
            </label>

            <button type="submit" className="botao-escuro" disabled={enviando}>
              {enviando ? 'ENTRANDO...' : 'ENTRAR NA CONTA ATACADO'}
            </button>

            <p style={{ fontSize: '13px', color: 'var(--cor-cinza-600)', margin: '8px 0 0' }}>
              Ainda não tem cadastro na DZ8 Atacado?{' '}
              <Link to="/cadastro" className="link-sublinhado">
                Solicitar cadastro agora
              </Link>
            </p>
          </form>
        ) : !tokenEnviado ? (
          <form onSubmit={enviarSolicitacaoRecuperacao} className="formulario-pilha">
            <label className="campo">
              <span>E-mail cadastrado</span>
              <input type="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
            </label>
            <button type="submit" className="botao-escuro" disabled={enviando}>
              {enviando ? 'ENVIANDO...' : 'SOLICITAR TOKEN DE RECUPERAÇÃO'}
            </button>
          </form>
        ) : (
          <form onSubmit={enviarRedefinicao} className="formulario-pilha">
            <label className="campo">
              <span>Token recebido</span>
              <input type="text" required value={tokenRecuperacao} onChange={(e) => setTokenRecuperacao(e.target.value)} />
            </label>
            <label className="campo">
              <span>Nova senha (mínimo 8 caracteres)</span>
              <input type="password" required minLength={8} value={novaSenha} onChange={(e) => setNovaSenha(e.target.value)} />
            </label>
            <button type="submit" className="botao-escuro" disabled={enviando}>
              {enviando ? 'SALVANDO...' : 'REDEFINIR SENHA'}
            </button>
          </form>
        )}
      </div>
    </div>
  );
}
