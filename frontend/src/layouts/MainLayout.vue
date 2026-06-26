<script setup>
import { ref } from 'vue'
import AppSidebar from '../components/AppSidebar.vue'
import AppToast from '../components/AppToast.vue'

const toast = ref(null)

// Provide toast globally via app.config.globalProperties não funciona em setup,
// então exponho via provide/inject
import { provide } from 'vue'
provide('toast', toast)
</script>

<template>
  <div class="flex min-h-screen bg-gray-50 dark:bg-gray-900">
    <AppSidebar />
    <main class="flex-1 overflow-y-auto">
      <RouterView />
    </main>
    <AppToast ref="toast" />
  </div>
</template>
