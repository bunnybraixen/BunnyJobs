<script setup lang="ts">
import { locale, t, toggleLocale } from '../i18n'
import { theme, toggleTheme } from '../theme'
</script>

<template>
  <div class="preferences">
    <button type="button" class="pill" :aria-label="t('switchLanguage')" @click="toggleLocale">
      {{ locale === 'es' ? 'EN' : 'ES' }}
    </button>
    <button
      type="button"
      class="pill"
      :aria-label="theme === 'dark' ? t('useLight') : t('useDark')"
      @click="toggleTheme"
    >
      {{ theme === 'dark' ? '☀️' : '🌙' }}
    </button>
  </div>
</template>

<style scoped>
.preferences {
  display: flex;
  gap: 0.4rem;
}
</style>
