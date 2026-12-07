import { Link } from 'react-router-dom';
import { ArrowRight, Package, ShieldCheck, Truck, UserCheck } from 'lucide-react';
import { useRegrasComerciais } from '@/hooks/useRegrasComerciais';
import { formatarMoeda } from '@/utilitarios/formatacao';
import logoOficial from '@/recursos/logo-d28.jpeg';

const CATEGORIAS_DESTAQUE = [
  { slug: 'camisetas', nome: 'Camisetas', subtitulo: 'Oversized e essenciais' },
  { slug: 'calcas', nome: 'Calças', subtitulo: 'Cargo e streetwear' },
  { slug: 'moletons', nome: 'Moletons', subtitulo: 'Modelagem urbana' },
  { slug: 'conjuntos', nome: 'Conjuntos', subtitulo: 'Grade para revenda' },
];

export function InicioPagina() {
  const { regras } = useRegrasComerciais();

  return (
    <>
      <div className="conteiner">
        <section className="hero-d28" aria-label="Destaque principal D28 Atacado">
          <div>
            <span className="etiqueta-secao">MODA URBANA • EXCLUSIVO ATACADO</span>
            <h1>
              IDENTIDADE <em>D28</em>.<br />
              FORÇA NO ATACADO.
            </h1>
            <p>
              Abasteça sua loja com peças urbanas de alta saída. Cadastro sujeito à aprovação
              comercial para liberação de preços de atacado e pedido mínimo de{' '}
              <strong>{formatarMoeda(regras.pedidoMinimo, regras.moeda)}</strong> em produtos.
            </p>

            <div className="hero-acoes">
              <Link to="/catalogo" className="botao-primario">
                EXPLORAR CATÁLOGO <ArrowRight size={16} />
              </Link>
              <Link to="/cadastro" className="botao-contorno-claro">
                SOLICITAR CADASTRO ATACADO
              </Link>
            </div>
          </div>

          <div className="hero-visual">
            <img src={logoOficial} alt="Logotipo oficial D28 Atacado" />
          </div>
        </section>
      </div>

      <section className="faixa-beneficios" aria-label="Diferenciais comerciais">
        <div className="conteiner beneficios-grade">
          <div className="beneficio-item">
            <Package size={20} />
            <span>Pedido mínimo de {formatarMoeda(regras.pedidoMinimo, regras.moeda)} (sem frete)</span>
          </div>
          <div className="beneficio-item">
            <UserCheck size={20} />
            <span>Preços de atacado para clientes aprovados</span>
          </div>
          <div className="beneficio-item">
            <Truck size={20} />
            <span>Envio organizado para todo o Brasil</span>
          </div>
          <div className="beneficio-item">
            <ShieldCheck size={20} />
            <span>Plataforma segura e adequada à LGPD</span>
          </div>
        </div>
      </section>

      <section className="secao-loja">
        <div className="conteiner">
          <div className="secao-cabecalho">
            <div>
              <span className="etiqueta-secao">LINHAS DE PRODUTO</span>
              <h2>
                CATEGORIAS <em>D28</em>
              </h2>
            </div>
            <Link to="/catalogo" className="botao-escuro">
              VER CATÁLOGO <ArrowRight size={15} />
            </Link>
          </div>

          <div className="grade-categorias-destaque">
            {CATEGORIAS_DESTAQUE.map((categoria) => (
              <Link
                key={categoria.slug}
                to={`/catalogo?categoria=${categoria.slug}`}
                className="cartao-categoria"
              >
                <span>{categoria.subtitulo}</span>
                <h3>{categoria.nome}</h3>
              </Link>
            ))}
          </div>
        </div>
      </section>

      <section className="faixa-pedido-minimo" aria-label="Regra de pedido mínimo no atacado">
        <span className="etiqueta-secao">REGRA COMERCIAL ATACADO</span>
        <strong>{formatarMoeda(regras.pedidoMinimo, regras.moeda)}</strong>
        <p>
          O valor mínimo é validado exclusivamente sobre os produtos escolhidos na sacola — o frete
          não entra nesse cálculo. Solicite seu cadastro de cliente atacado para liberar os valores
          e finalizar seus pedidos.
        </p>
        <Link to="/cadastro" className="botao-escuro">
          CADASTRAR COMO CLIENTE ATACADO
        </Link>
      </section>
    </>
  );
}
