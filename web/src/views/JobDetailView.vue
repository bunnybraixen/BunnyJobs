<script setup lang="ts">
import { ref, watch, watchEffect } from 'vue'
import { useRouter } from 'vue-router'
import { ApiError, getJob, type JobDetail } from '../api'
import JobCard from '../components/JobCard.vue'
import LoadingMessage from '../components/LoadingMessage.vue'
import PreferenceButtons from '../components/PreferenceButtons.vue'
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
  <div class="topbar">
    <button type="button" class="pill" @click="goBack">← {{ t('back') }}</button>
    <RouterLink to="/" class="pill brand"><span aria-hidden="true">🐇</span> BunnyJobs</RouterLink>
    <PreferenceButtons />
  </div>

  <div v-if="problem" class="empty-state" role="alert">
    <p>{{ t(problem) }}</p>
    <button v-if="problem === 'error'" type="button" class="pill is-active" @click="attempt++">
      {{ t('retry') }}
    </button>
  </div>

  <p v-else-if="!job" role="status"><LoadingMessage /></p>

  <template v-else>
    <JobCard :job="job" detail>
      <a class="pill is-active apply" :href="job.originalUrl" target="_blank" rel="noopener">
        {{ t('apply', { source: job.source }) }} ↗
      </a>
    </JobCard>
    <!-- v-html no limpia nada: es seguro porque el Worker ya sanitizó este HTML. -->
    <section class="card description" :aria-label="t('description')" v-html="job.description"></section>
  </template>
</template>

<style scoped>
.topbar {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
  margin-bottom: 1rem;
}

.brand {
  margin-left: auto;
}

.apply {
  margin-top: 1rem;
}

.description {
  margin-top: 1.35rem;
  padding: 1.4rem;
  font-size: 0.95rem;
  line-height: 1.62;
  overflow-wrap: anywhere;
}

/* :deep alcanza el HTML insertado con v-html, que no recibe los estilos "scoped". */
.description :deep(> :first-child) {
  margin-top: 0;
}

.description :deep(h2),
.description :deep(h3),
.description :deep(h4) {
  margin: 1.6rem 0 0.5rem;
  font-size: 1.12rem;
  letter-spacing: -0.015em;
}

.description :deep(li) {
  margin-bottom: 0.25rem;
}

.description :deep(a) {
  color: var(--accent);
}

.description :deep(pre) {
  white-space: pre-wrap;
}

@media (max-width: 600px) {
  .brand {
    display: none;
  }
}
</style>
