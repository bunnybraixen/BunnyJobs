<script setup lang="ts">
import { computed } from 'vue'
import type { JobSummary } from '../api'
import { formatDate, formatSalary } from '../format'
import { locale, t } from '../i18n'

const props = defineProps<{ job: JobSummary }>()

const salary = computed(() => formatSalary(props.job, locale.value))
const facts = computed(() => {
  const { location, workMode, seniority, employmentType } = props.job
  return [
    location,
    workMode && t(`workMode.${workMode}`),
    seniority && t(`seniority.${seniority}`),
    employmentType && t(`employment.${employmentType}`),
  ].filter(Boolean)
})
</script>

<template>
  <p class="salary" :class="{ missing: !salary }">
    {{ salary ? t('perMonth', { amount: salary }) : t('noSalary') }}
  </p>
  <ul class="facts">
    <li v-for="fact in facts" :key="fact!">{{ fact }}</li>
  </ul>
  <ul v-if="job.technologies.length" class="technologies">
    <li v-for="technology in job.technologies" :key="technology">{{ technology }}</li>
  </ul>
  <p class="origin">
    <span>
      {{ t('source') }}
      <a :href="job.originalUrl" target="_blank" rel="noopener">{{ job.source }}</a>
    </span>
    <span>{{ t('published', { date: formatDate(job.publishedAt, locale) }) }}</span>
  </p>
</template>

<style scoped>
ul {
  display: flex;
  flex-wrap: wrap;
  margin: 0;
  padding: 0;
  list-style: none;
}

.salary {
  margin: 0.5rem 0 0.25rem;
  font-weight: 650;
  font-variant-numeric: tabular-nums;
}

.salary.missing {
  color: var(--muted);
  font-weight: 400;
}

.facts li:not(:last-child)::after {
  content: '/';
  margin-inline: 0.5rem;
  color: var(--muted);
}

.technologies {
  gap: 0.375rem;
  margin-top: 0.75rem;
}

.technologies li {
  padding: 0.125rem 0.5rem;
  border-radius: 0.25rem;
  background: var(--tag);
  font-size: 0.875rem;
}

.origin {
  display: flex;
  flex-wrap: wrap;
  gap: 0 1.25rem;
  margin: 0.75rem 0 0;
  color: var(--muted);
  font-size: 0.875rem;
}
</style>
