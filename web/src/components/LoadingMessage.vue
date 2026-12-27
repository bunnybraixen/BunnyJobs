<script setup lang="ts">
import { onUnmounted, ref } from 'vue'
import { t } from '../i18n'

// La API de la demo se duerme sin visitas: si tarda, se explica por qué.
const slow = ref(false)
const timer = setTimeout(() => (slow.value = true), 4000)
onUnmounted(() => clearTimeout(timer))
</script>

<template>
  <span>{{ slow ? t('loadingSlow') : t('loading') }}</span>
</template>
