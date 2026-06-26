import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const routes = [
  { path: '/login', name: 'Login', component: () => import('../pages/LoginPage.vue'), meta: { public: true, title: 'Login' } },
  { path: '/cadastro', name: 'Cadastro', component: () => import('../pages/CadastroPage.vue'), meta: { public: true, title: 'Cadastro' } },
  {
    path: '/', component: () => import('../layouts/MainLayout.vue'),
    children: [
      { path: '', name: 'Dashboard', component: () => import('../pages/DashboardPage.vue'), meta: { title: 'Dashboard' } },
      { path: 'contas', name: 'Contas', component: () => import('../pages/ContasPage.vue'), meta: { title: 'Contas' } },
      { path: 'transacoes', name: 'Transacoes', component: () => import('../pages/TransacoesPage.vue'), meta: { title: 'Transações' } },
      { path: 'cartoes', name: 'Cartoes', component: () => import('../pages/CartoesPage.vue'), meta: { title: 'Cartões' } },
      { path: 'categorias', name: 'Categorias', component: () => import('../pages/CategoriasPage.vue'), meta: { title: 'Categorias' } },
      { path: 'notas-fiscais', name: 'NotasFiscais', component: () => import('../pages/NotasFiscaisPage.vue'), meta: { title: 'Notas Fiscais' } },
      { path: 'relatorios', name: 'Relatorios', component: () => import('../pages/RelatoriosPage.vue'), meta: { title: 'Relatórios' } },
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
