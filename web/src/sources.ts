import { computed, ref } from 'vue'
import { getSources, type SourceStatus } from './api'

/** Estado compartido: lo usan la cabecera de la lista y el pie de página. */
export const sources = ref<SourceStatus[]>([])

export const totalOffers = computed(() => sources.value.reduce((sum, source) => sum + source.offerCount, 0))

// Con varias fuentes se muestra la fecha más antigua, para no prometer de más.
export const updatedAt = computed(() =>
  sources.value
    .map((source) => source.lastSucceededAt)
    .filter((date) => date !== null)
    .sort()
    .at(0),
)

export async function loadSources() {
  try {
    sources.value = await getSources()
  } catch {
    // Son datos secundarios: si fallan, simplemente no se muestran.
  }
}
