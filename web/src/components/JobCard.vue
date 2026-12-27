<script setup lang="ts">
import { computed } from 'vue'
import type { JobSummary } from '../api'
import { formatDate, formatSalary } from '../format'
import { locale, t } from '../i18n'
import { WORK_MODE_ICONS } from '../icons'

/** Tarjeta de una oferta. En el detalle, el título es el h1 y no enlaza a sí mismo. */
const props = defineProps<{ job: JobSummary; detail?: boolean }>()

const salary = computed(() => formatSalary(props.job, locale.value))
const initial = computed(() => props.job.company.trim().charAt(0).toUpperCase())
const facts = computed(() => {
  const { seniority, employmentType, location } = props.job
  return [
    seniority && t(`seniority.${seniority}`),
    employmentType && t(`employment.${employmentType}`),
    location,
  ].filter((fact) => fact !== null)
})
</script>

<template>
  <article class="card job" :class="{ detail }">
    <span class="initial" aria-hidden="true">{{ initial }}</span>

    <div class="body">
      <div class="eyebrow">
        <span v-if="job.workMode" class="badge" :class="job.workMode">
          <span aria-hidden="true">{{ WORK_MODE_ICONS[job.workMode] }}</span>
          {{ t(`workMode.${job.workMode}`) }}
        </span>
        <span class="source">
          {{ t('source') }}
          <a :href="job.originalUrl" target="_blank" rel="noopener">{{ job.source }} ↗</a>
        </span>
        <time :datetime="job.publishedAt">{{ formatDate(job.publishedAt, locale) }}</time>
      </div>

      <h1 v-if="detail">{{ job.title }}</h1>
      <h2 v-else>
        <RouterLink :to="{ name: 'job', params: { id: job.id } }">{{ job.title }}</RouterLink>
      </h2>
      <p class="company">{{ job.company }}</p>

      <p class="meta">
        <strong v-if="salary" class="salary">{{ t('perMonth', { amount: salary }) }}</strong>
        <span v-else class="muted">{{ t('noSalary') }}</span>
      </p>
      <p class="facts">{{ facts.join(' · ') }}</p>

      <ul v-if="job.technologies.length">
        <li v-for="technology in job.technologies" :key="technology">{{ technology }}</li>
      </ul>

      <slot />
    </div>
  </article>
</template>

<style scoped>
.job {
  display: flex;
  align-items: flex-start;
  gap: 1.2rem;
  padding: 1.15rem;
  transition: border-color 0.16s ease, box-shadow 0.16s ease, background-color 0.16s ease;
}

.job:not(.detail):hover {
  border-color: var(--line-strong);
  box-shadow: var(--shadow-md);
  background: var(--surface-hover);
}

.initial {
  display: grid;
  flex: none;
  place-items: center;
  width: 4rem;
  height: 4rem;
  border: 1px solid var(--line);
  border-radius: 14px;
  background: var(--accent-soft);
  color: var(--accent);
  font-size: 1.6rem;
  font-weight: 800;
}

.body {
  flex: 1;
  min-width: 0;
  overflow-wrap: anywhere;
}

.eyebrow {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 0.45rem 0.6rem;
  color: var(--ink-muted);
  font-size: 0.78rem;
}

.badge {
  display: inline-flex;
  gap: 0.3rem;
  padding: 0.16rem 0.55rem;
  border-radius: 999px;
  font-weight: 700;
}

.Remote {
  background: var(--remote-bg);
  color: var(--remote-ink);
}

.Hybrid {
  background: var(--hybrid-bg);
  color: var(--hybrid-ink);
}

.OnSite {
  background: var(--onsite-bg);
  color: var(--onsite-ink);
}

.source a {
  font-weight: 600;
}

.source a:hover {
  color: var(--accent);
}

time {
  margin-left: auto;
}

h1,
h2 {
  margin: 0.42rem 0 0;
  font-size: 1.18rem;
  font-weight: 750;
  line-height: 1.28;
  letter-spacing: -0.015em;
}

h1 {
  font-size: clamp(1.3rem, 2.5vw, 1.75rem);
  text-wrap: balance;
}

h2 a {
  text-decoration: none;
}

h2 a:hover {
  color: var(--accent);
  text-decoration: underline;
  text-underline-offset: 3px;
}

p {
  margin: 0;
}

.company,
.facts,
.muted {
  color: var(--ink-muted);
  font-size: 0.92rem;
}

.meta {
  margin-top: 0.55rem;
}

.salary {
  display: inline-block;
  padding: 0.22rem 0.6rem;
  border-radius: 8px;
  background: var(--accent-soft);
  color: var(--accent);
  font-size: 0.92rem;
  font-variant-numeric: tabular-nums;
}

.facts {
  margin-top: 0.4rem;
}

ul {
  display: flex;
  flex-wrap: wrap;
  gap: 0.35rem;
  margin: 0.7rem 0 0;
  padding: 0;
  list-style: none;
}

li {
  padding: 0.1rem 0.55rem;
  border: 1px solid var(--line);
  border-radius: 8px;
  background: var(--surface-subtle);
  font-size: 0.8rem;
  font-weight: 600;
}

@media (max-width: 600px) {
  .job {
    gap: 0.9rem;
    padding: 0.95rem;
  }

  .initial {
    width: 2.75rem;
    height: 2.75rem;
    border-radius: 12px;
    font-size: 1.15rem;
  }

  time {
    margin-left: 0;
  }
}
</style>
