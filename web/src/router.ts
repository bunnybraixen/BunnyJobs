import { createRouter, createWebHistory } from 'vue-router'
import JobDetailView from './views/JobDetailView.vue'
import JobListView from './views/JobListView.vue'
import NotFoundView from './views/NotFoundView.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'jobs', component: JobListView },
    { path: '/jobs/:id(\\d+)', name: 'job', component: JobDetailView, props: true },
    { path: '/:path(.*)*', component: NotFoundView },
  ],
  scrollBehavior: () => ({ top: 0 }),
})
