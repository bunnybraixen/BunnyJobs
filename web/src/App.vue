<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { getSources, type SourceStatus } from './api'
import { formatDateTime } from './format'
import { locale, t, toggleLocale } from './i18n'
import { theme, toggleTheme } from './theme'

const sources = ref<SourceStatus[]>([])

// Con varias fuentes se muestra la fecha más antigua, para no prometer de más.
const updatedAt = computed(() =>
  sources.value
    .map((source) => source.lastSucceededAt)
    .filter((date) => date !== null)
    .sort()
    .at(0),
)

onMounted(async () => {
  try {
    sources.value = await getSources()
  } catch {
    // Es un dato secundario: si falla, el pie de página simplemente no lo muestra.
  }
})
</script>

<template>
  <header class="site-header">
    <div class="wrap">
      <RouterLink to="/" class="brand">
        <img src="/favicon.svg" alt="" width="32" height="32" />
        <span>BunnyJobs</span>
      </RouterLink>
      <p class="tagline">{{ t('tagline') }}</p>
      <button type="button" class="button" :aria-label="t('switchLanguage')" @click="toggleLocale">
        {{ locale === 'es' ? 'EN' : 'ES' }}
      </button>
      <button
        type="button"
        class="button"
        :aria-label="theme === 'dark' ? t('useLight') : t('useDark')"
        @click="toggleTheme"
      >
        {{ theme === 'dark' ? '☀' : '☾' }}
      </button>
    </div>
  </header>

  <main class="wrap">
    <RouterView />
  </main>

  <footer v-if="sources.length" class="wrap site-footer">
    <p>{{ t('credit', { sources: sources.map((source) => source.name).join(', ') }) }}</p>
    <p v-if="updatedAt">{{ t('updated', { date: formatDateTime(updatedAt, locale) }) }}</p>
  </footer>
</template>

<style scoped>
.site-header {
  background: var(--surface);
  border-bottom: 1px solid var(--line);
}

.site-header .wrap {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding-block: 0.75rem;
}

.brand {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  color: var(--ink);
  font-size: 1.25rem;
  font-weight: 750;
  letter-spacing: -0.02em;
  text-decoration: none;
}

.tagline {
  flex: 1;
  margin: 0 0 0 0.5rem;
  color: var(--muted);
}

.button {
  min-width: 2.75rem;
}

.site-footer {
  margin-top: 3rem;
  padding-block: 1.5rem;
  border-top: 1px solid var(--line);
  color: var(--muted);
  font-size: 0.875rem;
}

.site-footer p {
  margin: 0 0 0.25rem;
}

@media (max-width: 40rem) {
  .brand {
    flex: 1;
  }

  .tagline {
    display: none;
  }
}
</style>
