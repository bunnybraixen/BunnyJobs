<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { SENIORITIES, WORK_MODES } from '../api'
import { emptyFilters, toQuery, type Filters } from '../filters'
import { t } from '../i18n'
import { WORK_MODE_ICONS } from '../icons'

const props = defineProps<{ filters: Filters }>()
const emit = defineEmits<{ change: [filters: Filters] }>()

// Copia editable: así los campos no modifican directamente el estado del padre.
const form = ref<Filters>({ ...props.filters })
watch(
  () => props.filters,
  (filters) => (form.value = { ...filters }),
)

const activeCount = computed(() => Object.keys(toQuery({ ...props.filters, search: '', page: 1 })).length)
const open = ref(false)

// Al cambiar un filtro se vuelve a la primera página.
const apply = () => emit('change', { ...form.value, minSalary: form.value.minSalary || null, page: 1 })

function clearSearch() {
  form.value.search = ''
  apply()
}
</script>

<template>
  <!-- "change" ocurre al marcar una opción, o al salir de un campo o presionar Enter. -->
  <form role="search" @change="apply" @submit.prevent="apply">
    <div class="search">
      <div class="search-field">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true">
          <circle cx="11" cy="11" r="7" />
          <path d="M20 20L16.2 16.2" stroke-linecap="round" />
        </svg>
        <input
          v-model="form.search"
          type="search"
          class="text-input"
          maxlength="100"
          :placeholder="t('searchHint')"
          :aria-label="t('searchHint')"
        />
        <button v-if="filters.search" type="button" class="clear" :aria-label="t('clearSearch')" @click="clearSearch">
          ✕
        </button>
      </div>
      <button type="submit" class="submit">{{ t('search') }}</button>
    </div>

    <button type="button" class="pill toggle" :aria-expanded="open" aria-controls="more-filters" @click="open = !open">
      <span aria-hidden="true">🎛️</span>
      {{ t('filters') }}<template v-if="activeCount"> ({{ activeCount }})</template>
    </button>

    <div id="more-filters" class="more" :class="{ open }">
      <fieldset>
        <legend>{{ t('seniority') }}</legend>
        <label
          v-for="option in SENIORITIES"
          :key="option"
          class="pill"
          :class="{ 'is-active': form.seniority.includes(option) }"
        >
          <input v-model="form.seniority" type="checkbox" :value="option" />
          {{ t(`seniority.${option}`) }}
        </label>
      </fieldset>

      <fieldset>
        <legend>{{ t('workMode') }}</legend>
        <label
          v-for="option in WORK_MODES"
          :key="option"
          class="pill"
          :class="{ 'is-active': form.workMode.includes(option) }"
        >
          <input v-model="form.workMode" type="checkbox" :value="option" />
          <span aria-hidden="true">{{ WORK_MODE_ICONS[option] }}</span>
          {{ t(`workMode.${option}`) }}
        </label>
      </fieldset>

      <div class="fields">
        <div>
          <label for="technology">{{ t('technology') }}</label>
          <input
            id="technology"
            v-model="form.technology"
            type="text"
            class="text-input"
            maxlength="100"
            aria-describedby="technology-hint"
          />
          <small id="technology-hint">{{ t('technologyHint') }}</small>
        </div>
        <div>
          <label for="min-salary">{{ t('minSalary') }}</label>
          <input
            id="min-salary"
            v-model.number="form.minSalary"
            type="number"
            class="text-input"
            min="0"
            max="999999999"
            step="1"
            inputmode="numeric"
            aria-describedby="salary-hint"
          />
          <small id="salary-hint">{{ t('minSalaryHint') }}</small>
        </div>
      </div>

      <button v-if="activeCount" type="button" class="pill reset" @click="emit('change', emptyFilters())">
        {{ t('clear') }}
      </button>
    </div>
  </form>
</template>

<style scoped>
.search {
  display: flex;
  gap: 0.55rem;
  margin-top: 1.15rem;
}

.search-field {
  position: relative;
  display: flex;
  flex: 1;
  align-items: center;
}

.search-field svg {
  position: absolute;
  left: 0.85rem;
  width: 1.05rem;
  height: 1.05rem;
  color: var(--ink-muted);
  pointer-events: none;
}

.search-field .text-input {
  padding-inline: 2.45rem 2.6rem;
}

/* Se reemplaza la ✕ del navegador, que no avisa el cambio hasta salir del campo. */
.search-field input::-webkit-search-cancel-button {
  appearance: none;
}

.clear {
  position: absolute;
  right: 0.45rem;
  display: grid;
  place-items: center;
  width: 1.75rem;
  height: 1.75rem;
  border: 0;
  border-radius: 999px;
  background: rgba(127, 127, 127, 0.14);
  color: var(--ink-muted);
  font: inherit;
  font-size: 0.8rem;
  cursor: pointer;
}

.clear:hover {
  color: var(--ink);
}

.submit {
  padding: 0.62rem 1.05rem;
  border: 1px solid var(--accent);
  border-radius: 12px;
  background: var(--accent);
  color: var(--accent-ink);
  font: inherit;
  font-size: 0.9rem;
  font-weight: 700;
  cursor: pointer;
}

.submit:hover {
  opacity: 0.92;
}

.more {
  display: grid;
  gap: 0.95rem;
  margin-top: 0.95rem;
  padding-top: 0.95rem;
  border-top: 1px solid var(--line);
}

fieldset {
  display: flex;
  flex-wrap: wrap;
  gap: 0.45rem;
  min-width: 0;
  margin: 0;
  padding: 0;
  border: 0;
}

legend,
.fields label {
  display: block;
  margin-bottom: 0.4rem;
  padding: 0;
  color: var(--ink-muted);
  font-size: 0.84rem;
  font-weight: 700;
}

/* La casilla sigue existiendo para el teclado y los lectores de pantalla. */
.pill input {
  position: absolute;
  width: 1px;
  height: 1px;
  margin: 0;
  opacity: 0;
}

label.pill {
  position: relative;
}

.pill:has(input:focus-visible) {
  outline: 2px solid var(--accent);
  outline-offset: 2px;
}

.fields {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 0.95rem;
}

small {
  display: block;
  margin-top: 0.3rem;
  color: var(--ink-muted);
}

.reset {
  justify-self: start;
}

.toggle {
  display: none;
}

@media (max-width: 600px) {
  .toggle {
    display: flex;
    width: 100%;
    margin-top: 0.75rem;
  }

  .more:not(.open) {
    display: none;
  }

  .fields {
    grid-template-columns: 1fr;
  }
}
</style>
