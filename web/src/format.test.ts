import { describe, expect, it } from 'vitest'
import { formatSalary } from './format'

const salary = (salaryMin: number | null, salaryMax: number | null) => ({
  salaryMin,
  salaryMax,
  salaryCurrency: salaryMin === null && salaryMax === null ? null : 'USD',
})

describe('formatSalary', () => {
  it('usa el separador de miles de cada idioma', () => {
    expect(formatSalary(salary(1000, 1500), 'es')).toBe('USD 1.000 – 1.500')
    expect(formatSalary(salary(1000, 1500), 'en')).toBe('USD 1,000 – 1,500')
  })

  it('muestra un solo monto si no hay rango', () => {
    expect(formatSalary(salary(2000, 2000), 'en')).toBe('USD 2,000')
    expect(formatSalary(salary(null, 2000), 'en')).toBe('USD 2,000')
  })

  it('devuelve null si no hay sueldo', () => {
    expect(formatSalary(salary(null, null), 'es')).toBeNull()
  })
})
