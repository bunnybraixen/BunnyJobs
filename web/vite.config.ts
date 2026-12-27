import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [vue()],
  server: {
    // El navegador ve un solo origen, así que la API no necesita CORS.
    proxy: { '/api': process.env.API_URL ?? 'http://localhost:5176' },
  },
})
