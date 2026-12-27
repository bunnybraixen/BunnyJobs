<script setup lang="ts">
import { ref, watch, watchEffect } from 'vue'
import { useRouter } from 'vue-router'
import { ApiError, getJob, type JobDetail } from '../api'
import JobFacts from '../components/JobFacts.vue'
import { t } from '../i18n'

const props = defineProps<{ id: string }>()
const router = useRouter()

const job = ref<JobDetail>()
const problem = ref<'notFound' | 'error'>()
const attempt = ref(0)

watch(
  [() => props.id, attempt],
  async (_new, _old, onCleanup) => {
    const controller = new AbortController()
    onCleanup(() => controller.abort())

    job.value = undefined
    problem.value = undefined
    try {
      job.value = await getJob(props.id, controller.signal)
    } catch (error) {
      if (controller.signal.aborted) return
      problem.value = error instanceof ApiError && error.status === 404 ? 'notFound' : 'error'
    }
  },
  { immediate: true },
)

watchEffect(() => {
  document.title = job.value ? `${job.value.title} · BunnyJobs` : 'BunnyJobs'
})

/** Vuelve a la lista con sus filtros; si se entró directo al detalle, va al inicio. */
function goBack() {
  if (window.history.state?.back) router.back()
  else router.push('/')
}
</script>

<template>
  <button type="button" class="button" @click="goBack">← {{ t('back') }}</button>

  <div v-if="problem" class="notice" role="alert">
    <p>{{ t(problem) }}</p>
    <button v-if="problem === 'error'" type="button" class="button" @click="attempt++">{{ t('retry') }}</button>
  </div>

  <p v-else-if="!job" role="status">{{ t('loading') }}</p>

  <article v-else>
    <h1>{{ job.title }}</h1>
    <p class="company">{{ job.company }}</p>
    <JobFacts :job="job" />
    <a class="button primary" :href="job.originalUrl" target="_blank" rel="noopener">
      {{ t('apply', { source: job.source }) }} ↗
    </a>
    <!-- v-html no limpia nada: es seguro porque el Worker ya sanitizó este HTML. -->
    <div class="description" v-html="job.description"></div>
  </article>
</template>

<style scoped>
article {
  max-width: 46rem;
  margin-top: 1.5rem;
}

h1 {
  margin: 0;
  font-size: clamp(1.5rem, 4vw, 2.125rem);
  line-height: 1.2;
  letter-spacing: -0.02em;
  text-wrap: balance;
}

.company {
  margin: 0.25rem 0 0;
  color: var(--muted);
  font-size: 1.125rem;
}

.primary {
  margin-top: 1.25rem;
}

.description {
  margin-top: 2rem;
  padding-top: 1rem;
  border-top: 1px solid var(--line);
  overflow-wrap: anywhere;
}

/* :deep alcanza el HTML insertado con v-html, que no recibe los estilos "scoped". */
.description :deep(h2),
.description :deep(h3),
.description :deep(h4) {
  margin: 1.75rem 0 0.5rem;
  font-size: 1.125rem;
}

.description :deep(li) {
  margin-bottom: 0.25rem;
}

.description :deep(pre) {
  white-space: pre-wrap;
}
</style>
