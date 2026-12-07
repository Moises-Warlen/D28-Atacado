import { Link } from 'react-router-dom';
import { ArrowLeft } from 'lucide-react';

export function PoliticaPrivacidadePagina() {
  return (
    <div className="conteiner secao-loja">
      <article className="cartao-informativo" style={{ maxWidth: '860px' }}>
        <span className="etiqueta-secao">CONFORMIDADE LGPD — LEI Nº 13.709/2018</span>
        <h1>Política de Privacidade DZ8 Atacado</h1>

        <p>
          A <strong>DZ8 Atacado</strong> trata os dados pessoais de clientes, lojistas e
          representantes comerciais com transparência, segurança e estrita observância à Lei Geral
          de Proteção de Dados Pessoais (LGPD).
        </p>

        <h3>1. Dados coletados e finalidade</h3>
        <p>
          Coletamos nome completo, CPF ou CNPJ (conforme configuração cadastral), e-mail, telefone,
          WhatsApp e endereço de entrega exclusivamente para: validação e aprovação de cadastro
          atacado, faturamento e emissão de pedidos, cálculo de entrega, rastreamento logístico,
          atendimento ao cliente e cumprimento de obrigações fiscais e legais.
        </p>

        <h3>2. Segurança e pagamentos</h3>
        <p>
          Senhas são protegidas por hash criptográfico forte (PBKDF2-SHA512 com salt individual).
          Comunicações trafegam sobre HTTPS com autenticação por token JWT com expiração.{' '}
          <strong>
            A DZ8 Atacado não armazena números completos de cartão de crédito, códigos de segurança
            (CVV) ou senhas bancárias
          </strong>
          ; os pagamentos são processados diretamente pelo gateway certificado.
        </p>

        <h3>3. Direitos do titular</h3>
        <p>
          Você pode solicitar a qualquer momento a confirmação de tratamento, acesso, correção de
          dados incompletos ou desatualizados (diretamente em Minha Conta), revogação de
          consentimento ou exclusão de dados não sujeitos à guarda legal obrigatória.
        </p>

        <Link to="/" className="botao-escuro">
          <ArrowLeft size={15} /> VOLTAR PARA A LOJA
        </Link>
      </article>
    </div>
  );
}
