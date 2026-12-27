export const SENIORITIES = ['NoExperience', 'Junior', 'SemiSenior', 'Senior', 'Expert'] as const
export const WORK_MODES = ['Remote', 'Hybrid', 'OnSite'] as const

export type Seniority = (typeof SENIORITIES)[number]
export type WorkMode = (typeof WORK_MODES)[number]
export type EmploymentType = 'FullTime' | 'PartTime' | 'Freelance' | 'Internship'

export interface JobSummary {
  id: number
  source: string
  title: string
  company: string
  location: string | null
  workMode: WorkMode | null
  employmentType: EmploymentType | null
  seniority: Seniority | null
  salaryMin: number | null
  salaryMax: number | null
  salaryCurrency: string | null
  technologies: string[]
  originalUrl: string
  publishedAt: string
}

export interface JobDetail extends JobSummary {
  /** HTML que la API ya limpió. */
  description: string
}

export interface JobPage {
  items: JobSummary[]
  page: number
  totalItems: number
  totalPages: number
}

export interface SourceStatus {
  name: string
  lastSucceededAt: string | null
  offerCount: number
}

export class ApiError extends Error {
  readonly status: number

  constructor(status: number) {
    super(`La API respondió ${status}`)
    this.status = status
  }
}

async function get<T>(path: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(`/api${path}`, { signal })
  if (!response.ok) throw new ApiError(response.status)
  return response.json() as Promise<T>
}

export const getJobs = (params: URLSearchParams, signal?: AbortSignal) =>
  get<JobPage>(`/jobs?${params}`, signal)

export const getJob = (id: string, signal?: AbortSignal) =>
  get<JobDetail>(`/jobs/${encodeURIComponent(id)}`, signal)

export const getSources = () => get<SourceStatus[]>('/sources')
