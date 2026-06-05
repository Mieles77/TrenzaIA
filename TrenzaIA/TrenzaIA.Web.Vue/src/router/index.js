import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'

const routes = [
  {
    path: '/login',
    name: 'Login',
    component: () => import('@/views/LoginView.vue'),
    meta: { requiresAuth: false }
  },
  {
    path: '/register',
    name: 'Register',
    component: () => import('@/views/RegisterView.vue'),
    meta: { requiresAuth: false }
  },
  {
    path: '/',
    component: () => import('@/views/DashboardLayout.vue'),
    meta: { requiresAuth: true },
    children: [
      {
        path: '',
        name: 'Home',
        component: () => import('@/views/HomeView.vue')
      },
      {
        path: 'simulacros',
        name: 'Simulacros',
        component: () => import('@/views/SimulacrosView.vue')
      },
      {
        path: 'estudio/:simulacroId?',
        name: 'Estudio',
        component: () => import('@/views/EstudioView.vue')
      },
      {
        path: 'analisis',
        name: 'Analisis',
        component: () => import('@/views/AnalisisView.vue')
      },
      {
        path: 'historial',
        name: 'Historial',
        component: () => import('@/views/HistorialView.vue')
      },
      {
        path: 'chatbot',
        name: 'Chatbot',
        component: () => import('@/views/ChatbotView.vue')
      },
      {
        path: 'config',
        name: 'Config',
        component: () => import('@/views/ConfigView.vue')
      }
    ]
  },
  {
    path: '/:pathMatch(.*)*',
    redirect: '/'
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  const auth = useAuthStore()
  if (to.meta.requiresAuth !== false && !auth.isAuthenticated) {
    next('/login')
  } else if ((to.name === 'Login' || to.name === 'Register') && auth.isAuthenticated) {
    next('/')
  } else {
    next()
  }
})

export default router
