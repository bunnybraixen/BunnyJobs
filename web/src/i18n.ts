import { ref, watchEffect } from 'vue'

const es = {
  tagline: 'Empleos tech en Chile y remotos, reunidos en un solo lugar.',
  offers: 'ofertas',
  switchLanguage: 'Switch to English',
  useDark: 'Usar modo oscuro',
  useLight: 'Usar modo claro',
  updated: 'Datos actualizados: {date}',
  credit: 'Las ofertas provienen de {sources}. BunnyJobs es un proyecto independiente: se postula en el aviso original.',

  filters: 'Filtros',
  search: 'Buscar',
  searchHint: 'Buscar por cargo, empresa o tecnología',
  seniority: 'Seniority',
  workMode: 'Modalidad',
  technology: 'Tecnología',
  technologyHint: 'Nombre exacto, por ejemplo Vue.js',
  minSalary: 'Sueldo mínimo (USD al mes)',
  minSalaryHint: 'Oculta las ofertas sin sueldo publicado',
  clear: 'Limpiar filtros',
  clearSearch: 'Limpiar búsqueda',

  'seniority.NoExperience': 'Sin experiencia',
  'seniority.Junior': 'Junior',
  'seniority.SemiSenior': 'Semi senior',
  'seniority.Senior': 'Senior',
  'seniority.Expert': 'Experto',
  'workMode.Remote': 'Remoto',
  'workMode.Hybrid': 'Híbrido',
  'workMode.OnSite': 'Presencial',
  'employment.FullTime': 'Tiempo completo',
  'employment.PartTime': 'Medio tiempo',
  'employment.Freelance': 'Freelance',
  'employment.Internship': 'Práctica',

  loading: 'Cargando…',
  loadingSlow: 'El servidor está despertando. Puede tardar cerca de un minuto…',
  error: 'No se pudieron cargar los datos.',
  retry: 'Reintentar',
  results: '{count} ofertas',
  oneResult: '1 oferta',
  empty: 'Ninguna oferta coincide con estos filtros.',
  showAll: 'Ver todas',
  noSalary: 'Sueldo no publicado',
  perMonth: '{amount} al mes',
  source: 'Fuente:',
  pages: 'Páginas',
  page: 'Página {page}',
  previous: 'Anterior',
  next: 'Siguiente',
  pageOf: 'Página {page} de {total}',

  back: 'Volver a las ofertas',
  apply: 'Ver y postular en {source}',
  description: 'Descripción',
  notFound: 'Esta oferta ya no está disponible.',
  pageNotFound: 'Esta página no existe.',
}

export type MessageKey = keyof typeof es

// Record obliga a traducir todas las claves: si falta una, no compila.
const en: Record<MessageKey, string> = {
  tagline: 'Tech jobs in Chile and remote, all in one place.',
  offers: 'jobs',
  switchLanguage: 'Cambiar a español',
  useDark: 'Use dark mode',
  useLight: 'Use light mode',
  updated: 'Data updated: {date}',
  credit: 'Jobs come from {sources}. BunnyJobs is an independent project: you apply on the original posting.',

  filters: 'Filters',
  search: 'Search',
  searchHint: 'Search by title, company or technology',
  seniority: 'Seniority',
  workMode: 'Work mode',
  technology: 'Technology',
  technologyHint: 'Exact name, for example Vue.js',
  minSalary: 'Minimum salary (USD per month)',
  minSalaryHint: 'Hides jobs without a published salary',
  clear: 'Clear filters',
  clearSearch: 'Clear search',

  'seniority.NoExperience': 'No experience',
  'seniority.Junior': 'Junior',
  'seniority.SemiSenior': 'Mid-level',
  'seniority.Senior': 'Senior',
  'seniority.Expert': 'Expert',
  'workMode.Remote': 'Remote',
  'workMode.Hybrid': 'Hybrid',
  'workMode.OnSite': 'On-site',
  'employment.FullTime': 'Full time',
  'employment.PartTime': 'Part time',
  'employment.Freelance': 'Freelance',
  'employment.Internship': 'Internship',

  loading: 'Loading…',
  loadingSlow: 'The server is waking up. It can take about a minute…',
  error: 'The data could not be loaded.',
  retry: 'Try again',
  results: '{count} jobs',
  oneResult: '1 job',
  empty: 'No jobs match these filters.',
  showAll: 'Show all',
  noSalary: 'Salary not published',
  perMonth: '{amount} per month',
  source: 'Source:',
  pages: 'Pages',
  page: 'Page {page}',
  previous: 'Previous',
  next: 'Next',
  pageOf: 'Page {page} of {total}',

  back: 'Back to jobs',
  apply: 'View and apply on {source}',
  description: 'Description',
  notFound: 'This job is no longer available.',
  pageNotFound: 'This page does not exist.',
}

export type Locale = 'es' | 'en'
const messages = { es, en }

const saved = localStorage.getItem('locale')
const preferred: Locale = navigator.language.startsWith('es') ? 'es' : 'en'

/** Al ser un ref compartido, cambiarlo actualiza todos los componentes que usan t(). */
export const locale = ref<Locale>(saved === 'es' || saved === 'en' ? saved : preferred)

watchEffect(() => {
  document.documentElement.lang = locale.value
})

export function toggleLocale() {
  locale.value = locale.value === 'es' ? 'en' : 'es'
  localStorage.setItem('locale', locale.value)
}

export function t(key: MessageKey, values: Record<string, string | number> = {}): string {
  return messages[locale.value][key].replace(/\{(\w+)\}/g, (_, name: string) => String(values[name]))
}
