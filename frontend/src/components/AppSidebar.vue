<script setup>
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const route = useRoute()
const auth = useAuthStore()
const darkMode = ref(document.documentElement.classList.contains('dark'))

const menu = [
  { nome: 'Dashboard', rota: '/', icone: '📊' },
  { nome: 'Contas', rota: '/contas', icone: '🏦' },
  { nome: 'Transações', rota: '/transacoes', icone: '↔️' },
  { nome: 'Cartões', rota: '/cartoes', icone: '💳' },
  { nome: 'Categorias', rota: '/categorias', icone: '🏷️' },
  { nome: 'Notas Fiscais', rota: '/notas-fiscais', icone: '🧾' },
  { nome: 'Relatórios', rota: '/relatorios', icone: '📈' },
]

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

const iniciais = auth.usuario?.nome?.split(' ').map(n => n[0]).slice(0, 2).join('').toUpperCase() || '??'
</script>

<template>
  <aside class="w-64 bg-white dark:bg-gray-900 border-r border-gray-200 dark:border-gray-700 flex flex-col h-screen sticky top-0">
    <!-- Logo -->
    <div class="p-6 border-b border-gray-200 dark:border-gray-700">
      <h1 class="text-xl font-bold text-indigo-600 dark:text-indigo-400">💰 FinanceFlow</h1>
    </div>

    <!-- Menu -->
    <nav class="flex-1 p-4 space-y-1 overflow-y-auto">
      <RouterLink v-for="item in menu" :key="item.rota" :to="item.rota"
        :class="['flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-colors',
          ativo(item.rota)
            ? 'bg-indigo-50 dark:bg-indigo-900/30 text-indigo-600 dark:text-indigo-400'
            : 'text-gray-600 dark:text-gray-400 hover:bg-gray-100 dark:hover:bg-gray-800']">
        <span>{{ item.icone }}</span>
        {{ item.nome }}
      </RouterLink>
    </nav>

    <!-- Rodapé -->
    <div class="p-4 border-t border-gray-200 dark:border-gray-700 space-y-3">
      <div class="flex items-center gap-3">
        <div class="w-9 h-9 rounded-full bg-indigo-600 flex items-center justify-center text-white text-sm font-bold">
          {{ iniciais }}
        </div>
        <div class="flex-1 min-w-0">
          <p class="text-sm font-medium text-gray-900 dark:text-white truncate">{{ auth.usuario?.nome }}</p>
          <p class="text-xs text-gray-500 dark:text-gray-400 truncate">{{ auth.usuario?.email }}</p>
        </div>
      </div>
      <div class="flex gap-2">
        <button @click="toggleDark" class="flex-1 btn-secondary text-sm justify-center">
          {{ darkMode ? '☀️' : '🌙' }}
        </button>
        <button @click="sair" class="flex-1 btn-secondary text-sm text-red-600 dark:text-red-400 justify-center">
          Sair
        </button>
      </div>
    </div>
  </aside>
</template>
