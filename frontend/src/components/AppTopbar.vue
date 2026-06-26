<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'

defineEmits(['toggle'])

const route = useRoute()
const auth = useAuthStore()
const iniciais = computed(() => auth.usuario?.nome?.split(' ').map(n => n[0]).slice(0, 2).join('').toUpperCase() || '??')
</script>

<template>
  <header class="md:hidden fixed top-0 inset-x-0 z-30 h-14 bg-white dark:bg-gray-900 border-b border-gray-100 dark:border-gray-800 flex items-center px-4 gap-3">
    <button @click="$emit('toggle')"
      class="p-1.5 rounded-lg text-gray-500 hover:text-gray-900 hover:bg-gray-100 dark:text-gray-400 dark:hover:bg-gray-800 transition-colors">
      <svg xmlns="http://www.w3.org/2000/svg" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
        <path stroke-linecap="round" stroke-linejoin="round" d="M4 6h16M4 12h16M4 18h16" />
      </svg>
    </button>
    <span class="flex-1 font-semibold text-gray-900 dark:text-white text-base">{{ route.meta.title || 'FinanceFlow' }}</span>
    <div class="w-8 h-8 rounded-full bg-blue-600 flex items-center justify-center text-white text-xs font-bold shrink-0">
      {{ iniciais }}
    </div>
  </header>
</template>
