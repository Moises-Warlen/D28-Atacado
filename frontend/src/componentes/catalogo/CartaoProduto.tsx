import { Link } from 'react-router-dom';
import { Lock } from 'lucide-react';
import { ProdutoCard } from '@/tipagens/catalogo';
import { formatarMoeda } from '@/utilitarios/formatacao';
import logoOficial from '@/recursos/logo-d28.jpeg';

interface CartaoProdutoProps {
  produto: ProdutoCard;
}

export function CartaoProduto({ produto }: CartaoProdutoProps) {
  const seloPrincipal = produto.emOferta
    ? 'OFERTA'
    : produto.lancamento
      ? 'LANÇAMENTO'
      : produto.maisVendido
        ? 'MAIS VENDIDO'
        : null;

  return (
    <article className="cartao-produto">
      <Link to={`/produto/${produto.slug}`} className="cartao-produto-midia">
        <div className="cartao-produto-selos">
          {seloPrincipal && <span className="selo-escuro">{seloPrincipal}</span>}
          {produto.ehDemonstrativo && <span className="selo-cinza">DEMONSTRAÇÃO</span>}
        </div>

        {produto.imagemPrincipalUrl ? (
          <img src={produto.imagemPrincipalUrl} alt={produto.nome} loading="lazy" />
        ) : (
          <div className="cartao-produto-placeholder">
            <img src={logoOficial} alt="DZ8 Atacado" />
            <span>{produto.categoriaNome ?? 'DZ8 ATACADO'}</span>
          </div>
        )}
      </Link>

      <div className="cartao-produto-corpo">
        <div className="cartao-produto-meta">
          <span>{produto.categoriaNome ?? 'Atacado'}</span>
          <span>SKU {produto.codigoSku}</span>
        </div>

        <Link to={`/produto/${produto.slug}`}>
          <h3>{produto.nome}</h3>
        </Link>

        {produto.tamanhosDisponiveis.length > 0 && (
          <div className="grade-tamanhos-mini" aria-label="Tamanhos disponíveis">
            {produto.tamanhosDisponiveis.slice(0, 6).map((tam) => (
              <span key={tam}>{tam}</span>
            ))}
          </div>
        )}

        <div className="cartao-produto-preco">
          {produto.precoOcultoPorAprovacao || produto.precoVigente == null ? (
            <div className="aviso-preco-restrito">
              <Lock size={13} />
              <span>Preço atacado para clientes aprovados</span>
            </div>
          ) : (
            <div>
              {produto.precoPromocional && produto.precoAtacado && (
                <s className="preco-antigo">{formatarMoeda(produto.precoAtacado)}</s>
              )}
              <strong className="preco-vigente">{formatarMoeda(produto.precoVigente)}</strong>
              <small>Valor unitário no atacado</small>
            </div>
          )}
        </div>

        <Link to={`/produto/${produto.slug}`} className="botao-escuro" style={{ width: '100%' }}>
          {produto.precoOcultoPorAprovacao ? 'VER DETALHES' : 'ESCOLHER GRADE'}
        </Link>
      </div>
    </article>
  );
}
