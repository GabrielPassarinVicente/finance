import { ref, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'

export const MENU_ITEMS = [
  { nome: 'Dashboard', rota: '/', icone: '📊' },
  { nome: 'Contas', rota: '/contas', icone: '🏦' },
  { nome: 'Transações', rota: '/transacoes', icone: '↔️' },
  { nome: 'Cartões', rota: '/cartoes', icone: '💳' },
  { nome: 'Categorias', rota: '/categorias', icone: '🏷️' },
  { nome: 'Notas Fiscais', rota: '/notas-fiscais', icone: '🧾' },
  { nome: 'Relatórios', rota: '/relatorios', icone: '📈' },
]

export function useAppMenu() {
  const router = useRouter()
  const route = useRoute()
  const auth = useAuthStore()
  const darkMode = ref(document.documentElement.classList.contains('dark'))

  function ativo(rota) {
    return rota === '/' ? route.path === '/' : route.path.startsWith(rota)
  }

  function toggleDark() {
    darkMode.value = !darkMode.value
    document.documentElement.classList.toggle('dark', darkMode.value)
  }

  function sair() {
    auth.logout()
    router.push('/login')
  }

  const iniciais = computed(() => auth.usuario?.nome?.split(' ').map(n => n[0]).slice(0, 2).join('').toUpperCase() || '??')

  return { menu: MENU_ITEMS, auth, darkMode, ativo, toggleDark, sair, iniciais }
}
