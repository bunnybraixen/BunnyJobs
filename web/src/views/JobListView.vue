<script setup lang="ts">
import { computed, ref, watch, watchEffect } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { getJobs, type JobPage } from '../api'
import JobCard from '../components/JobCard.vue'
import JobFilters from '../components/JobFilters.vue'
import LoadingMessage from '../components/LoadingMessage.vue'
import PageNav from '../components/PageNav.vue'
import PreferenceButtons from '../components/PreferenceButtons.vue'
import { parseFilters, toApiParams, toQuery, type Filters } from '../filters'
import { t } from '../i18n'
import { totalOffers } from '../sources'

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
  document.title = `BunnyJobs · ${t('tagline').replace(/\.$/, '')}`
})

const applyFilters = (next: Filters) => router.push({ query: toQuery(next) })
const pageLink = (page: number) => ({ query: toQuery({ ...filters.value, page }) })
</script>

<template>
  <header class="card hero">
    <div class="top">
      <span class="mark" aria-hidden="true">🐇</span>
      <div class="title">
        <h1>BunnyJobs</h1>
        <p>{{ t('tagline') }}</p>
      </div>
      <div class="side">
        <PreferenceButtons />
        <p v-if="totalOffers" class="total">
          <strong>{{ totalOffers }}</strong> {{ t('offers') }}
        </p>
      </div>
    </div>
    <JobFilters :filters="filters" @change="applyFilters" />
  </header>

  <section :aria-busy="loading">
    <p class="status" role="status">
      <LoadingMessage v-if="loading && !result" />
      <template v-else-if="result && !failed">
        <strong>{{ result.totalItems === 1 ? t('oneResult') : t('results', { count: result.totalItems }) }}</strong>
        <span v-if="result.totalPages > 1">{{ t('pageOf', { page: result.page, total: result.totalPages }) }}</span>
      </template>
    </p>

    <div v-if="failed" class="empty-state" role="alert">
      <p>{{ t('error') }}</p>
      <button type="button" class="pill is-active" @click="attempt++">{{ t('retry') }}</button>
    </div>

    <div v-else-if="result && !result.items.length" class="empty-state">
      <p>{{ t('empty') }}</p>
      <RouterLink class="pill is-active" to="/">{{ t('showAll') }}</RouterLink>
    </div>

    <template v-else-if="result">
      <ol class="jobs" :class="{ loading }">
        <li v-for="job in result.items" :key="job.id"><JobCard :job="job" /></li>
      </ol>
      <PageNav v-if="result.totalPages > 1" :page="result.page" :total="result.totalPages" :link="pageLink" />
    </template>
  </section>
</template>

<style scoped>
.hero {
  padding: 1.5rem;
  border-radius: 18px;
}

.top {
  display: flex;
  align-items: flex-start;
  gap: 0.95rem;
}

.mark {
  display: grid;
  flex: none;
  place-items: center;
  width: 3rem;
  height: 3rem;
  border: 1px solid var(--line);
  border-radius: 14px;
  background: var(--accent-soft);
  font-size: 1.6rem;
}

.title {
  flex: 1;
}

h1 {
  margin: 0;
  font-size: clamp(1.75rem, 3.2vw, 2.35rem);
  font-weight: 800;
  line-height: 1.1;
  letter-spacing: -0.03em;
}

.title p {
  margin: 0.3rem 0 0;
  color: var(--ink-muted);
  font-size: 0.94rem;
}

.side {
  display: flex;
  align-items: center;
  gap: 0.6rem;
}

.total {
  margin: 0;
  color: var(--ink-muted);
  font-size: 0.84rem;
  text-align: right;
}

.total strong {
  display: block;
  color: var(--accent);
  font-size: 1.2rem;
  font-weight: 800;
  line-height: 1.1;
  font-variant-numeric: tabular-nums;
}

.side .total {
  order: -1;
}

.status {
  display: flex;
  justify-content: space-between;
  gap: 0.75rem;
  min-height: 1.5rem;
  margin: 1.25rem 0 0.85rem;
  padding: 0 0.15rem;
  color: var(--ink-muted);
  font-size: 0.9rem;
}

.status strong {
  color: var(--ink);
}

.jobs {
  display: grid;
  gap: 0.95rem;
  margin: 0;
  padding: 0;
  list-style: none;
  transition: opacity 0.15s;
}

.jobs.loading {
  opacity: 0.55;
}

@media (max-width: 600px) {
  .hero {
    padding: 1.1rem;
  }

  .top {
    flex-wrap: wrap;
  }

  .side {
    justify-content: space-between;
    width: 100%;
  }

  .total strong {
    display: inline;
  }
}
</style>
