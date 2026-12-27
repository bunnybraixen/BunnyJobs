import { describe, expect, it } from 'vitest'
import { pageItems } from './pages'

describe('pageItems', () => {
  it('muestra todas las páginas si son pocas', () => {
    expect(pageItems(2, 3)).toEqual([1, 2, 3])
  })

  it('resume las páginas lejanas', () => {
    expect(pageItems(1, 30)).toEqual([1, 2, 3, 4, 'gap-end', 30])
    expect(pageItems(15, 30)).toEqual([1, 'gap-start', 14, 15, 16, 'gap-end', 30])
    expect(pageItems(30, 30)).toEqual([1, 'gap-start', 27, 28, 29, 30])
  })
})
