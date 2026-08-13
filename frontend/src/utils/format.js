export function formatarMoeda(v) {
  return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(v || 0)
}

export function formatarData(d) {
  return new Date(d).toLocaleDateString('pt-BR')
}
