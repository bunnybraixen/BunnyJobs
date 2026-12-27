import { describe, expect, it } from 'vitest'
import { emptyFilters, parseFilters, toApiParams, toQuery } from './filters'

describe('filtros en la URL', () => {
  it('conserva los filtros al escribirlos y volver a leerlos', () => {
    const query = {
      search: 'backend',
      seniority: ['NoExperience', 'Junior'],
      workMode: ['Remote'],
      technology: 'C#',
      minSalary: '1000',
      page: '2',
    }

    expect(toQuery(parseFilters(query))).toEqual(query)
  })

  it('ignora los valores no válidos', () => {
    const query = { seniority: 'Jefe', workMode: ['Remote', 'Luna'], minSalary: '-5', page: 'x' }

    expect(parseFilters(query)).toEqual({ ...emptyFilters(), workMode: ['Remote'] })
  })

  it('no envía filtros vacíos a la API', () => {
    expect(toApiParams({ ...emptyFilters(), search: '  ' }).toString()).toBe('')
  })

  it('repite el parámetro si hay varios valores y codifica los símbolos', () => {
    const params = toApiParams({ ...emptyFilters(), seniority: ['Junior', 'Senior'], technology: 'C#' })

    expect(params.toString()).toBe('seniority=Junior&seniority=Senior&technology=C%23')
  })
})
