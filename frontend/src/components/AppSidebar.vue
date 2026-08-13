<script setup>
import { useAppMenu } from '../composables/useAppMenu'

const { menu, auth, darkMode, ativo, toggleDark, sair, iniciais } = useAppMenu()
</script>

<template>
  <aside class="hidden md:flex w-60 bg-white dark:bg-gray-900 border-r border-gray-100 dark:border-gray-800 flex-col h-screen sticky top-0 shrink-0">
    <div class="p-5 border-b border-gray-100 dark:border-gray-800">
      <h1 class="text-lg font-bold text-blue-600 dark:text-blue-400">💰 FinanceFlow</h1>
    </div>

    <nav class="flex-1 p-3 space-y-0.5 overflow-y-auto">
      <RouterLink v-for="item in menu" :key="item.rota" :to="item.rota"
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
</template>
