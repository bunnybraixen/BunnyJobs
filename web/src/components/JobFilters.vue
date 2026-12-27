<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { SENIORITIES, WORK_MODES } from '../api'
import { emptyFilters, toQuery, type Filters } from '../filters'
import { t } from '../i18n'

const props = defineProps<{ filters: Filters }>()
const emit = defineEmits<{ change: [filters: Filters] }>()

// Copia editable: así los campos no modifican directamente el estado del padre.
const form = ref<Filters>({ ...props.filters })
watch(
  () => props.filters,
  (filters) => (form.value = { ...filters }),
)

const activeCount = computed(() => Object.keys(toQuery({ ...props.filters, page: 1 })).length)
const open = ref(false)

// Al cambiar un filtro se vuelve a la primera página.
const apply = () => emit('change', { ...form.value, minSalary: form.value.minSalary || null, page: 1 })
</script>

<template>
  <!-- "change" ocurre al marcar una casilla, o al salir de un campo o presionar Enter. -->
  <form class="filters" @change="apply" @submit.prevent="apply">
    <div>
      <label>
        <span class="label">{{ t('search') }}</span>
        <input v-model="form.search" type="search" maxlength="100" aria-describedby="search-hint" />
      </label>
      <small id="search-hint">{{ t('searchHint') }}</small>
    </div>

    <button type="button" class="button toggle" :aria-expanded="open" aria-controls="more-filters" @click="open = !open">
      {{ t('filters') }}<template v-if="activeCount"> ({{ activeCount }})</template>
    </button>

    <div id="more-filters" class="more" :class="{ open }">
      <fieldset>
        <legend class="label">{{ t('seniority') }}</legend>
        <label v-for="option in SENIORITIES" :key="option" class="option">
          <input v-model="form.seniority" type="checkbox" :value="option" />
          {{ t(`seniority.${option}`) }}
        </label>
      </fieldset>

      <fieldset>
        <legend class="label">{{ t('workMode') }}</legend>
        <label v-for="option in WORK_MODES" :key="option" class="option">
          <input v-model="form.workMode" type="checkbox" :value="option" />
          {{ t(`workMode.${option}`) }}
        </label>
      </fieldset>

      <div>
        <label>
          <span class="label">{{ t('technology') }}</span>
          <input v-model="form.technology" type="text" maxlength="100" aria-describedby="technology-hint" />
        </label>
        <small id="technology-hint">{{ t('technologyHint') }}</small>
      </div>

      <div>
        <label>
          <span class="label">{{ t('minSalary') }}</span>
          <input
            v-model.number="form.minSalary"
            type="number"
            min="0"
            max="999999999"
            step="1"
            inputmode="numeric"
            aria-describedby="salary-hint"
          />
        </label>
        <small id="salary-hint">{{ t('minSalaryHint') }}</small>
      </div>

      <button v-if="activeCount" type="button" class="button" @click="emit('change', emptyFilters())">
        {{ t('clear') }}
      </button>
    </div>
  </form>
</template>

<style scoped>
.filters,
.more {
  display: grid;
  gap: 1.25rem;
  align-content: start;
}

fieldset {
  margin: 0;
  padding: 0;
  border: 0;
}

.label {
  display: block;
  margin-bottom: 0.375rem;
  padding: 0;
  font-weight: 650;
}

.option {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  min-height: 2rem;
}

.option input {
  width: 1.125rem;
  height: 1.125rem;
  margin: 0;
  accent-color: var(--accent);
}

small {
  display: block;
  margin-top: 0.25rem;
  color: var(--muted);
}

.toggle {
  display: none;
}

@media (max-width: 56rem) {
  .toggle {
    display: block;
  }

  .more:not(.open) {
    display: none;
  }

  .option {
    min-height: 2.75rem;
  }
}
</style>
