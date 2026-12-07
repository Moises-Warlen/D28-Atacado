export function formatarMoeda(valor: number, moeda = 'BRL'): string {
  return valor.toLocaleString('pt-BR', {
    style: 'currency',
    currency: moeda,
  });
}

export function calcularValorFaltanteMinimo(totalProdutos: number, pedidoMinimo: number): number {
  const diferenca = pedidoMinimo - totalProdutos;
  return diferenca > 0 ? Math.round(diferenca * 100) / 100 : 0;
}
