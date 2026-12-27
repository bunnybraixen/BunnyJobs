export type PageItem = number | 'gap-start' | 'gap-end'

/** Números que muestra la paginación: siempre el primero, el último y los cercanos al actual. */
export function pageItems(current: number, total: number): PageItem[] {
  if (total <= 7) return Array.from({ length: total }, (_, index) => index + 1)

  // Cerca de un extremo se muestran más números, para que la barra no cambie de ancho.
  let start = current - 1
  let end = current + 1
  if (current <= 3) [start, end] = [2, 4]
  else if (current >= total - 2) [start, end] = [total - 3, total - 1]

  const items: PageItem[] = [1]
  if (start > 2) items.push('gap-start')
  for (let page = start; page <= end; page++) items.push(page)
  if (end < total - 1) items.push('gap-end')
  return [...items, total]
}
