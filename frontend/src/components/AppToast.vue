<script setup>
import { ref } from 'vue'

const toasts = ref([])

function show(message, type = 'success') {
  const id = Date.now()
  toasts.value.push({ id, message, type })
  setTimeout(() => { toasts.value = toasts.value.filter(t => t.id !== id) }, 3500)
}

defineExpose({ show })
</script>

<template>
  <div class="fixed top-4 right-4 z-50 flex flex-col gap-2">
    <Transition name="slide" v-for="toast in toasts" :key="toast.id">
      <div :class="['px-4 py-3 rounded-lg shadow-lg text-white text-sm font-medium flex items-center gap-2',
        toast.type === 'success' ? 'bg-green-600' : toast.type === 'error' ? 'bg-red-600' : 'bg-blue-600']">
        <span>{{ toast.type === 'success' ? '✓' : toast.type === 'error' ? '✗' : 'ℹ' }}</span>
        {{ toast.message }}
      </div>
    </Transition>
  </div>
</template>

<style scoped>
.slide-enter-active, .slide-leave-active { transition: all 0.3s ease; }
.slide-enter-from { transform: translateX(100%); opacity: 0; }
.slide-leave-to { transform: translateX(100%); opacity: 0; }
</style>
