import type { Locale } from './i18n'

interface Salary {
  salaryMin: number | null
  salaryMax: number | null
  salaryCurrency: string | null
}

/** Devuelve por ejemplo "USD 1.000 – 1.500", o null si no hay sueldo publicado. */
export function formatSalary(job: Salary, locale: Locale): string | null {
  // es-CL separa los miles con punto; "es" no lo hace en números de cuatro cifras.
  const number = new Intl.NumberFormat(locale === 'es' ? 'es-CL' : 'en-US')
  const amounts = [...new Set([job.salaryMin, job.salaryMax])]
    .filter((amount) => amount !== null)
    .map((amount) => number.format(amount))
  return amounts.length ? `${job.salaryCurrency ?? ''} ${amounts.join(' – ')}`.trim() : null
}

export const formatDate = (iso: string, locale: Locale) =>
  new Intl.DateTimeFormat(locale, { dateStyle: 'medium' }).format(new Date(iso))

export const formatDateTime = (iso: string, locale: Locale) =>
  new Intl.DateTimeFormat(locale, { dateStyle: 'medium', timeStyle: 'short' }).format(new Date(iso))
