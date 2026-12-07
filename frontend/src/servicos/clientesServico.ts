import { requisitarApi } from '@/servicos/clienteHttp';
import {
  CadastroClienteEntrada,
  ClienteResumo,
  EnderecoCliente,
  EnderecoEntrada,
  RespostaAutenticacaoCliente,
} from '@/tipagens/clientes';

export function cadastrarClienteApi(entrada: CadastroClienteEntrada): Promise<RespostaAutenticacaoCliente> {
  return requisitarApi<RespostaAutenticacaoCliente>('/api/autenticacao/cadastro-cliente', {
    method: 'POST',
    body: JSON.stringify(entrada),
  });
}

export function entrarClienteApi(email: string, senha: string): Promise<RespostaAutenticacaoCliente> {
  return requisitarApi<RespostaAutenticacaoCliente>('/api/autenticacao/entrar-cliente', {
    method: 'POST',
    body: JSON.stringify({ email, senha }),
  });
}

export function solicitarRecuperacaoSenhaApi(email: string): Promise<{ mensagem: string; tokenDesenvolvimento?: string | null }> {
  return requisitarApi('/api/autenticacao/recuperar-senha', {
    method: 'POST',
    body: JSON.stringify({ email }),
  });
}

export function redefinirSenhaApi(email: string, token: string, novaSenha: string): Promise<{ mensagem: string }> {
  return requisitarApi('/api/autenticacao/redefinir-senha', {
    method: 'POST',
    body: JSON.stringify({ email, token, novaSenha }),
  });
}

export function obterMeuPerfilApi(): Promise<ClienteResumo> {
  return requisitarApi<ClienteResumo>('/api/clientes/me');
}

export function atualizarMeusDadosApi(nomeCompleto: string, telefone: string, whatsApp: string): Promise<ClienteResumo> {
  return requisitarApi<ClienteResumo>('/api/clientes/me', {
    method: 'PUT',
    body: JSON.stringify({ nomeCompleto, telefone, whatsApp }),
  });
}

export function adicionarEnderecoApi(endereco: EnderecoEntrada): Promise<EnderecoCliente> {
  return requisitarApi<EnderecoCliente>('/api/clientes/me/enderecos', {
    method: 'POST',
    body: JSON.stringify(endereco),
  });
}
