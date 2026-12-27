import { ref, watchEffect } from 'vue'

type Theme = 'light' | 'dark'

const saved = localStorage.getItem('theme')
const preferred: Theme = matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'

export const theme = ref<Theme>(saved === 'light' || saved === 'dark' ? saved : preferred)

// style.css define los colores según este atributo.
watchEffect(() => {
  document.documentElement.dataset.theme = theme.value
})

export function toggleTheme() {
  theme.value = theme.value === 'dark' ? 'light' : 'dark'
  localStorage.setItem('theme', theme.value)
}
