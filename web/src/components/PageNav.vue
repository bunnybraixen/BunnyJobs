<script setup lang="ts">
import type { RouteLocationRaw } from 'vue-router'
import { t } from '../i18n'
import { pageItems } from '../pages'

defineProps<{ page: number; total: number; link: (page: number) => RouteLocationRaw }>()
</script>

<template>
  <nav :aria-label="t('pages')">
    <RouterLink v-if="page > 1" class="page wide" :to="link(page - 1)">← {{ t('previous') }}</RouterLink>
    <template v-for="item in pageItems(page, total)" :key="item">
      <span v-if="typeof item === 'string'" class="gap" aria-hidden="true">…</span>
      <RouterLink
        v-else
        class="page"
        :class="{ current: item === page }"
        :to="link(item)"
        :aria-current="item === page ? 'page' : undefined"
        :aria-label="t('page', { page: item })"
      >
        {{ item }}
      </RouterLink>
    </template>
    <RouterLink v-if="page < total" class="page wide" :to="link(page + 1)">{{ t('next') }} →</RouterLink>
  </nav>
</template>

<style scoped>
nav {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: center;
  gap: 0.35rem;
  margin-top: 1.75rem;
  font-variant-numeric: tabular-nums;
}

.page {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 2.35rem;
  height: 2.35rem;
  padding: 0 0.7rem;
  border: 1px solid var(--line);
  border-radius: 10px;
  background: var(--surface);
  font-size: 0.88rem;
  font-weight: 650;
  text-decoration: none;
}

.page:hover {
  border-color: var(--accent);
}

.page.current {
  border-color: var(--accent);
  background: var(--accent);
  color: var(--accent-ink);
}

.gap {
  color: var(--ink-muted);
}

@media (pointer: coarse) {
  .page {
    min-width: 2.75rem;
    height: 2.75rem;
  }
}
</style>
