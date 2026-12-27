<script setup lang="ts">
import { t } from '../i18n'
</script>

<template>
  <div class="notice">
    <p>{{ t('pageNotFound') }}</p>
    <RouterLink class="button" to="/">{{ t('back') }}</RouterLink>
  </div>
</template>
