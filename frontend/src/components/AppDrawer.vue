<script setup>
import { ref, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'

defineProps({ open: Boolean })
const emit = defineEmits(['close'])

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
  emit('close')
}

const iniciais = computed(() => auth.usuario?.nome?.split(' ').map(n => n[0]).slice(0, 2).join('').toUpperCase() || '??')
</script>

<template>
  <Teleport to="body">
    <Transition name="overlay">
      <div v-if="open" class="md:hidden fixed inset-0 z-40 bg-black/40" @click="$emit('close')" />
    </Transition>
    <Transition name="drawer">
      <aside v-if="open"
        class="md:hidden fixed inset-y-0 left-0 z-50 w-72 bg-white dark:bg-gray-900 flex flex-col shadow-xl">
        <div class="p-5 border-b border-gray-100 dark:border-gray-800">
          <h1 class="text-lg font-bold text-blue-600 dark:text-blue-400">💰 FinanceFlow</h1>
        </div>

        <nav class="flex-1 p-3 space-y-0.5 overflow-y-auto">
          <RouterLink v-for="item in menu" :key="item.rota" :to="item.rota"
            @click="$emit('close')"
            :class="['flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-colors',
              ativo(item.rota)
                ? 'bg-blue-50 dark:bg-blue-900/30 text-blue-600 dark:text-blue-400'
                : 'text-gray-600 dark:text-gray-400 hover:bg-gray-100 dark:hover:bg-gray-800']">
            <span class="text-base">{{ item.icone }}</span>
            {{ item.nome }}
          </RouterLink>
        </nav>

        <div class="p-4 border-t border-gray-100 dark:border-gray-800 space-y-3">
          <div class="flex items-center gap-3">
            <div class="w-9 h-9 rounded-full bg-blue-600 flex items-center justify-center text-white text-sm font-bold shrink-0">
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
    </Transition>
  </Teleport>
</template>

<style scoped>
.overlay-enter-active, .overlay-leave-active { transition: opacity 0.25s ease; }
.overlay-enter-from, .overlay-leave-to { opacity: 0; }

.drawer-enter-active, .drawer-leave-active { transition: transform 0.25s ease; }
.drawer-enter-from, .drawer-leave-to { transform: translateX(-100%); }
</style>
