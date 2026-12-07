import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ArrowRight, Package, ShieldCheck, Truck, UserCheck } from 'lucide-react';
import { useRegrasComerciais } from '@/hooks/useRegrasComerciais';
import { useAutenticacao } from '@/hooks/useAutenticacao';
import { obterVitrineApi } from '@/servicos/catalogoServico';
import { VitrineLoja } from '@/tipagens/catalogo';
import { CartaoProduto } from '@/componentes/catalogo/CartaoProduto';
import { formatarMoeda } from '@/utilitarios/formatacao';
import logoOficial from '@/recursos/logo-d28.jpeg';

export function InicioPagina() {
  const { regras } = useRegrasComerciais();
  const { estaAutenticado, cliente } = useAutenticacao();
  const [vitrine, setVitrine] = useState<VitrineLoja | null>(null);
  const [carregando, setCarregando] = useState(true);

  useEffect(() => {
    let ativo = true;
    obterVitrineApi()
      .then((dados) => {
        if (ativo) setVitrine(dados);
      })
      .catch(() => {
        if (ativo) setVitrine(null);
      })
      .finally(() => {
        if (ativo) setCarregando(false);
      });

    return () => {
      ativo = false;
    };
  }, [cliente?.status]);

  const pedidoMinimo = vitrine?.pedidoMinimoAtacado ?? regras.pedidoMinimo;

  return (
    <>
      <div className="conteiner">
        <section className="hero-d28" aria-label="Destaque principal DZ8 Atacado">
          <div>
            <span className="etiqueta-secao">MODA URBANA • EXCLUSIVO ATACADO</span>
            <h1>
              SEU ESTILO.<br />
              <em>FORÇA NO ATACADO.</em>
            </h1>
            <p>
              Peças urbanas com modelagem atual para lojistas e revendedores. Pedido mínimo de{' '}
              <strong>{formatarMoeda(pedidoMinimo, regras.moeda)}</strong> em produtos (sem frete).
              {!estaAutenticado && ' Cadastre-se para liberar a tabela de preços de atacado.'}
            </p>

            <div className="hero-acoes">
              <Link to="/catalogo" className="botao-primario">
                EXPLORAR COLEÇÃO <ArrowRight size={16} />
              </Link>
              {estaAutenticado ? (
                <Link to="/minha-conta" className="botao-contorno-claro">
                  MINHA CONTA ATACADO
                </Link>
              ) : (
                <Link to="/cadastro" className="botao-contorno-claro">
                  SOLICITAR CADASTRO ATACADO
                </Link>
              )}
            </div>
          </div>

          <div className="hero-visual">
            <img src={logoOficial} alt="Logotipo oficial DZ8 Atacado" />
          </div>
        </section>
      </div>

      <section className="faixa-beneficios" aria-label="Diferenciais comerciais">
        <div className="conteiner beneficios-grade">
          <div className="beneficio-item">
            <Package size={20} />
            <span>Pedido mínimo de {formatarMoeda(pedidoMinimo, regras.moeda)} (sem frete)</span>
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

      {vitrine && vitrine.categorias.length > 0 && (
        <section className="secao-loja">
          <div className="conteiner">
            <div className="secao-cabecalho">
              <div>
                <span className="etiqueta-secao">NAVEGUE POR LINHA</span>
                <h2>
                  CATEGORIAS <em>DZ8</em>
                </h2>
              </div>
              <Link to="/catalogo" className="botao-escuro">
                VER TUDO <ArrowRight size={15} />
              </Link>
            </div>

            <div className="grade-categorias-destaque">
              {vitrine.categorias.slice(0, 8).map((categoria) => (
                <Link
                  key={categoria.id}
                  to={`/catalogo?categoria=${categoria.slug}`}
                  className="cartao-categoria"
                >
                  <span>{categoria.descricao || 'Linha atacado'}</span>
                  <h3>{categoria.nome}</h3>
                </Link>
              ))}
            </div>
          </div>
        </section>
      )}

      <section className="secao-loja" style={{ paddingTop: '16px' }}>
        <div className="conteiner">
          <div className="secao-cabecalho">
            <div>
              <span className="etiqueta-secao">SELEÇÃO ATACADO</span>
              <h2>
                DESTAQUES <em>DZ8</em>
              </h2>
            </div>
            <Link to="/catalogo?destaque=true" className="link-sublinhado">
              Ver todos os destaques
            </Link>
          </div>

          {carregando ? (
            <p className="texto-estado">Carregando vitrine DZ8 Atacado...</p>
          ) : vitrine && vitrine.destaques.length > 0 ? (
            <div className="grade-produtos">
              {vitrine.destaques.map((produto) => (
                <CartaoProduto key={produto.id} produto={produto} />
              ))}
            </div>
          ) : (
            <div className="estado-vazio">
              <p>
                Nenhum produto ativo encontrado no banco no momento. Conecte a API ao PostgreSQL e
                cadastre produtos no Painel Administrativo para exibi-los aqui.
              </p>
              <Link to="/admin" className="botao-escuro">
                ACESSAR PAINEL ADMINISTRATIVO
              </Link>
            </div>
          )}
        </div>
      </section>

      {vitrine && vitrine.lancamentos.length > 0 && (
        <section className="secao-loja" style={{ paddingTop: '0' }}>
          <div className="conteiner">
            <div className="secao-cabecalho">
              <div>
                <span className="etiqueta-secao">NOVIDADES</span>
                <h2>
                  LANÇAMENTOS <em>DZ8</em>
                </h2>
              </div>
              <Link to="/catalogo?categoria=lancamentos" className="link-sublinhado">
                Ver lançamentos
              </Link>
            </div>
            <div className="grade-produtos">
              {vitrine.lancamentos.map((produto) => (
                <CartaoProduto key={produto.id} produto={produto} />
              ))}
            </div>
          </div>
        </section>
      )}

      {vitrine && vitrine.ofertas.length > 0 && (
        <section className="secao-loja" style={{ paddingTop: '0' }}>
          <div className="conteiner">
            <div className="secao-cabecalho">
              <div>
                <span className="etiqueta-secao">CONDIÇÕES ESPECIAIS</span>
                <h2>
                  OFERTAS <em>ATACADO</em>
                </h2>
              </div>
              <Link to="/catalogo?categoria=ofertas" className="link-sublinhado">
                Ver ofertas
              </Link>
            </div>
            <div className="grade-produtos">
              {vitrine.ofertas.map((produto) => (
                <CartaoProduto key={produto.id} produto={produto} />
              ))}
            </div>
          </div>
        </section>
      )}

      <section className="faixa-pedido-minimo" aria-label="Regra de pedido mínimo no atacado">
        <span className="etiqueta-secao">REGRA COMERCIAL ATACADO</span>
        <strong>{formatarMoeda(pedidoMinimo, regras.moeda)}</strong>
        <p>
          O valor mínimo é calculado somente sobre os produtos escolhidos na sacola — o frete não
          entra nesse cálculo. Clientes aprovados visualizam os preços de atacado e podem fechar
          pedidos diretamente pela loja.
        </p>
        <Link to={estaAutenticado ? '/catalogo' : '/cadastro'} className="botao-escuro">
          {estaAutenticado ? 'MONTAR MEU PEDIDO' : 'CADASTRAR COMO CLIENTE ATACADO'}
        </Link>
      </section>
    </>
  );
}
