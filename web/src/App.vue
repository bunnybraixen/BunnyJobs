<script setup lang="ts">
import { onMounted } from 'vue'
import { formatDateTime } from './format'
import { locale, t } from './i18n'
import { loadSources, sources, updatedAt } from './sources'

onMounted(loadSources)
</script>

<template>
  <div class="page-shell">
    <main>
      <RouterView />
    </main>

    <footer v-if="sources.length">
      <p>{{ t('credit', { sources: sources.map((source) => source.name).join(', ') }) }}</p>
      <p v-if="updatedAt">{{ t('updated', { date: formatDateTime(updatedAt, locale) }) }}</p>
    </footer>
  </div>
</template>

<style scoped>
footer {
  margin-top: 2.5rem;
  padding-top: 1.25rem;
  border-top: 1px solid var(--line);
  color: var(--ink-muted);
  font-size: 0.84rem;
  text-align: center;
}

p {
  margin: 0 0 0.25rem;
}
</style>
