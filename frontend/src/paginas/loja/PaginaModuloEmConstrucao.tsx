import { Link, useSearchParams } from 'react-router-dom';
import { ArrowLeft } from 'lucide-react';

interface PaginaModuloEmConstrucaoProps {
  etiqueta: string;
  titulo: string;
  descricao: string;
  fasePrevista: string;
}

export function PaginaModuloEmConstrucao({
  etiqueta,
  titulo,
  descricao,
  fasePrevista,
}: PaginaModuloEmConstrucaoProps) {
  const [parametros] = useSearchParams();
  const categoria = parametros.get('categoria');
  const busca = parametros.get('busca');

  return (
    <div className="conteiner">
      <section className="cartao-informativo">
        <span className="etiqueta-secao">{etiqueta}</span>
        <h1>{titulo}</h1>
        <p>{descricao}</p>

        {(categoria || busca) && (
          <p style={{ color: '#111111', fontWeight: 600 }}>
            Filtros recebidos na rota: {categoria ? `categoria="${categoria}"` : ''}{' '}
            {busca ? `busca="${busca}"` : ''}
          </p>
        )}

        <p style={{ fontSize: '12px', color: '#525252' }}>
          Status de implementação: fundação de rotas e API concluída na Fase 1. Integração completa
          com PostgreSQL programada para a <strong>{fasePrevista}</strong>.
        </p>

        <Link to="/" className="botao-escuro">
          <ArrowLeft size={15} /> VOLTAR PARA A PÁGINA INICIAL
        </Link>
      </section>
    </div>
  );
}
