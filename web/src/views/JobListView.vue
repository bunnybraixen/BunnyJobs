<script setup lang="ts">
import { computed, ref, watch, watchEffect } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { getJobs, type JobPage } from '../api'
import JobFacts from '../components/JobFacts.vue'
import JobFilters from '../components/JobFilters.vue'
import { parseFilters, toApiParams, toQuery, type Filters } from '../filters'
import { t } from '../i18n'

const route = useRoute()
const router = useRouter()

// La URL es la única fuente de los filtros: se puede compartir y funciona el botón Atrás.
const filters = computed(() => parseFilters(route.query))
const result = ref<JobPage>()
const loading = ref(false)
const failed = ref(false)
const attempt = ref(0)

watch(
  [filters, attempt],
  async (_new, _old, onCleanup) => {
    // Si los filtros cambian antes de recibir la respuesta, se cancela la solicitud anterior.
    const controller = new AbortController()
    onCleanup(() => controller.abort())

    loading.value = true
    failed.value = false
    try {
      result.value = await getJobs(toApiParams(filters.value), controller.signal)
    } catch {
      if (controller.signal.aborted) return
      failed.value = true
    }
    loading.value = false
  },
  { immediate: true },
)

watchEffect(() => {
  document.title = `BunnyJobs · ${t('tagline')}`
})

const applyFilters = (next: Filters) => router.push({ query: toQuery(next) })
const pageLink = (page: number) => ({ query: toQuery({ ...filters.value, page }) })
</script>

<template>
  <h1 class="visually-hidden">{{ t('tagline') }}</h1>
  <div class="layout">
    <JobFilters :filters="filters" @change="applyFilters" />

    <section :aria-busy="loading">
      <p class="status" role="status">
        <template v-if="loading && !result">{{ t('loading') }}</template>
        <template v-else-if="result && !failed">
          {{ result.totalItems === 1 ? t('oneResult') : t('results', { count: result.totalItems }) }}
        </template>
      </p>

      <div v-if="failed" class="notice" role="alert">
        <p>{{ t('error') }}</p>
        <button type="button" class="button" @click="attempt++">{{ t('retry') }}</button>
      </div>

      <div v-else-if="result && !result.items.length" class="notice">
        <p>{{ t('empty') }}</p>
        <p class="hint">{{ t('emptyHint') }}</p>
      </div>

      <template v-else-if="result">
        <ol class="jobs" :class="{ loading }">
          <li v-for="job in result.items" :key="job.id">
            <article>
              <h2>
                <RouterLink :to="{ name: 'job', params: { id: job.id } }">{{ job.title }}</RouterLink>
              </h2>
              <p class="company">{{ job.company }}</p>
              <JobFacts :job="job" />
            </article>
          </li>
        </ol>

        <nav v-if="result.totalPages > 1" class="pages" :aria-label="t('pages')">
          <RouterLink v-if="result.page > 1" class="button" :to="pageLink(result.page - 1)">
            {{ t('previous') }}
          </RouterLink>
          <span>{{ t('pageOf', { page: result.page, total: result.totalPages }) }}</span>
          <RouterLink v-if="result.page < result.totalPages" class="button" :to="pageLink(result.page + 1)">
            {{ t('next') }}
          </RouterLink>
        </nav>
      </template>
    </section>
  </div>
</template>

<style scoped>
.layout {
  display: grid;
  grid-template-columns: 16rem minmax(0, 1fr);
  gap: 2.5rem;
}

.status {
  min-height: 1.5rem;
  margin: 0 0 0.75rem;
  font-weight: 650;
}

.jobs {
  margin: 0;
  padding: 0;
  border: 1px solid var(--line);
  border-radius: 0.5rem;
  background: var(--surface);
  list-style: none;
  transition: opacity 0.15s;
}

.jobs.loading {
  opacity: 0.55;
}

.jobs li {
  padding: 1.25rem;
}

.jobs li + li {
  border-top: 1px solid var(--line);
}

h2 {
  margin: 0;
  font-size: 1.125rem;
  line-height: 1.35;
}

h2 a {
  color: var(--ink);
  text-decoration: none;
}

h2 a:hover {
  color: var(--accent);
  text-decoration: underline;
}

.company {
  margin: 0.125rem 0 0;
  color: var(--muted);
}

.pages {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: center;
  gap: 1rem;
  margin-top: 1.5rem;
}

.hint {
  color: var(--muted);
}

@media (max-width: 56rem) {
  .layout {
    grid-template-columns: minmax(0, 1fr);
    gap: 1.25rem;
  }
}
</style>
