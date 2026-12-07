import { useState } from 'react';
import { Search, ShoppingBag, Menu, ArrowRight, Instagram, Truck, ShieldCheck, Package } from 'lucide-react';
import logo from '../recursos/logo-d28.jpg';

const categorias = ['Lançamentos', 'Camisetas', 'Calças', 'Conjuntos', 'Moletons', 'Acessórios'];
const produtos = [
  { nome: 'Camiseta Oversized', categoria: 'Camisetas', preco: 49.90, selo: 'MAIS VENDIDO' },
  { nome: 'Calça Cargo Street', categoria: 'Calças', preco: 89.90, selo: 'NOVO' },
  { nome: 'Conjunto Urban', categoria: 'Conjuntos', preco: 119.90, selo: '' },
  { nome: 'Moletom Essential', categoria: 'Moletons', preco: 99.90, selo: '' }
];
const moeda = (v:number) => v.toLocaleString('pt-BR',{style:'currency',currency:'BRL'});

export default function Inicio() {
  const [busca,setBusca] = useState('');
  const [quantidade,setQuantidade] = useState(0);
  const filtrados = produtos.filter(p => p.nome.toLowerCase().includes(busca.toLowerCase()));
  return <div className="site">
    <div className="faixa">ATACADO D28 • PEDIDO MÍNIMO DE R$ 150,00 • ESTILO QUE MARCA</div>
    <header className="cabecalho">
      <button className="icone" aria-label="Abrir menu"><Menu/></button>
      <img className="logo" src={logo} alt="D28"/>
      <div className="busca"><Search size={18}/><input value={busca} onChange={e=>setBusca(e.target.value)} placeholder="Buscar produtos..."/></div>
      <button className="sacola" onClick={()=>setQuantidade(q=>q+1)}><ShoppingBag/> <span>Sacola ({quantidade})</span></button>
    </header>
    <nav className="navegacao">{categorias.map(c=><a href="#produtos" key={c}>{c}</a>)}</nav>
    <main>
      <section className="hero">
        <div className="hero-texto"><span className="etiqueta">COLEÇÃO D28</span><h1>SEU ESTILO.<br/><em>SUAS REGRAS.</em></h1><p>Moda urbana no atacado. Escolha suas peças e monte seu pedido.</p><a className="botao" href="#produtos">EXPLORAR COLEÇÃO <ArrowRight size={17}/></a></div>
        <div className="hero-arte"><img src={logo} alt="Logo D28"/></div>
      </section>
      <section className="beneficios"><div><Truck/><span>Envio para todo o Brasil</span></div><div><ShieldCheck/><span>Compra segura</span></div><div><Package/><span>Condições especiais no atacado</span></div></section>
      <section className="colecao" id="produtos"><div className="secao-topo"><div><span className="etiqueta">ESCOLHA SEU ESTILO</span><h2>DESTAQUES <em>D28</em></h2></div><span className="contador">{filtrados.length} PRODUTOS</span></div>
        <div className="categorias">{categorias.map(c=><a key={c} href="#produtos">{c}</a>)}</div>
        <div className="grade">{filtrados.map((p,i)=><article className="produto" key={p.nome}><div className="foto-produto"><span>{p.selo}</span><div className="placeholder">{p.categoria.toUpperCase()}</div></div><div className="produto-info"><small>{p.categoria}</small><h3>{p.nome}</h3><strong>{moeda(p.preco)}</strong><small>Preço de atacado • exemplo ilustrativo</small><button onClick={()=>setQuantidade(q=>q+1)}>ADICIONAR À SACOLA</button></div></article>)}</div>
      </section>
      <section className="aviso"><span>PEDIDO MÍNIMO</span><strong>R$ 150,00</strong><p>Monte seu pedido com o valor mínimo para comprar no atacado.</p></section>
    </main>
    <footer><img src={logo} alt="D28"/><p>Moda urbana • Atacado</p><div><Instagram/> <span>@D28</span></div><small>© {new Date().getFullYear()} D28 Atacado. Todos os direitos reservados.</small></footer>
  </div>;
}
