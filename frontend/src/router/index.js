import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const routes = [
  { path: '/login', name: 'Login', component: () => import('../pages/LoginPage.vue'), meta: { public: true } },
  { path: '/cadastro', name: 'Cadastro', component: () => import('../pages/CadastroPage.vue'), meta: { public: true } },
  {
    path: '/', component: () => import('../layouts/MainLayout.vue'),
    children: [
      { path: '', name: 'Dashboard', component: () => import('../pages/DashboardPage.vue') },
      { path: 'contas', name: 'Contas', component: () => import('../pages/ContasPage.vue') },
      { path: 'transacoes', name: 'Transacoes', component: () => import('../pages/TransacoesPage.vue') },
      { path: 'cartoes', name: 'Cartoes', component: () => import('../pages/CartoesPage.vue') },
      { path: 'categorias', name: 'Categorias', component: () => import('../pages/CategoriasPage.vue') },
      { path: 'notas-fiscais', name: 'NotasFiscais', component: () => import('../pages/NotasFiscaisPage.vue') },
      { path: 'relatorios', name: 'Relatorios', component: () => import('../pages/RelatoriosPage.vue') },
    ]
  }
]

const router = createRouter({ history: createWebHistory(), routes })

router.beforeEach((to) => {
  const auth = useAuthStore()
  if (!to.meta.public && !auth.token) return '/login'
  if (to.meta.public && auth.token) return '/'
})

export default router
