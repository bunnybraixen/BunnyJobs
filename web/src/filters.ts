import type { LocationQuery, LocationQueryRaw } from 'vue-router'
import { SENIORITIES, WORK_MODES, type Seniority, type WorkMode } from './api'

export interface Filters {
  search: string
  seniority: Seniority[]
  workMode: WorkMode[]
  technology: string
  minSalary: number | null
  page: number
}

export const emptyFilters = (): Filters => ({
  search: '',
  seniority: [],
  workMode: [],
  technology: '',
  minSalary: null,
  page: 1,
})

/** Lee los filtros de la URL e ignora los valores no válidos, porque cualquiera puede editarla. */
export function parseFilters(query: LocationQuery): Filters {
  return {
    search: text(query.search),
    seniority: options(query.seniority, SENIORITIES),
    workMode: options(query.workMode, WORK_MODES),
    technology: text(query.technology),
    minSalary: positiveInteger(query.minSalary),
    page: positiveInteger(query.page) ?? 1,
  }
}

/** Prepara los filtros para la URL, sin los que están vacíos. */
export function toQuery(filters: Filters): LocationQueryRaw {
  const query: LocationQueryRaw = {}
  if (filters.search.trim()) query.search = filters.search.trim()
  if (filters.seniority.length) query.seniority = filters.seniority
  if (filters.workMode.length) query.workMode = filters.workMode
  if (filters.technology.trim()) query.technology = filters.technology.trim()
  if (filters.minSalary) query.minSalary = String(filters.minSalary)
  if (filters.page > 1) query.page = String(filters.page)
  return query
}

/** La URL de la página y la API usan los mismos nombres de parámetros. */
export function toApiParams(filters: Filters): URLSearchParams {
  const params = new URLSearchParams()
  for (const [name, value] of Object.entries(toQuery(filters))) {
    for (const item of Array.isArray(value) ? value : [value]) params.append(name, String(item))
  }
  return params
}

type QueryValue = LocationQuery[string] | undefined

const list = (value: QueryValue) => (Array.isArray(value) ? value : [value])

// Los límites son los mismos que valida la API.
const text = (value: QueryValue) => (list(value)[0] ?? '').slice(0, 100)

const options = <T extends string>(value: QueryValue, allowed: readonly T[]) =>
  allowed.filter((option) => list(value).includes(option))

function positiveInteger(value: QueryValue): number | null {
  const raw = list(value)[0] ?? ''
  return /^\d{1,9}$/.test(raw) && Number(raw) > 0 ? Number(raw) : null
}
