<script setup lang="ts">
import { t } from '../i18n'
</script>

<template>
  <div class="empty-state">
    <p>{{ t('pageNotFound') }}</p>
    <RouterLink class="pill is-active" to="/">{{ t('back') }}</RouterLink>
  </div>
</template>
