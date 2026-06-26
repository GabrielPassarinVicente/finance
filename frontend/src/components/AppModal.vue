<script setup>
defineProps({ title: String, show: Boolean })
defineEmits(['close'])
</script>

<template>
  <Teleport to="body">
    <Transition name="fade">
      <div v-if="show" class="fixed inset-0 z-40 flex items-end md:items-center justify-center"
        @click.self="$emit('close')">
        <div class="absolute inset-0 bg-black/50" @click="$emit('close')"></div>

        <!-- Mobile: bottom sheet | Desktop: centered modal -->
        <div class="relative bg-white dark:bg-gray-800 w-full md:rounded-xl md:shadow-2xl md:max-w-lg
          rounded-t-2xl shadow-2xl max-h-[92vh] overflow-y-auto">

          <!-- Handle bar (mobile only) -->
          <div class="md:hidden flex justify-center pt-3 pb-1">
            <div class="w-10 h-1 rounded-full bg-gray-200 dark:bg-gray-600"></div>
          </div>

          <div class="flex items-center justify-between px-4 py-3 border-b border-gray-200 dark:border-gray-700">
            <h2 class="text-base font-semibold text-gray-900 dark:text-white">{{ title }}</h2>
            <button @click="$emit('close')"
              class="w-7 h-7 flex items-center justify-center rounded-full text-gray-400 hover:text-gray-600 hover:bg-gray-100 dark:hover:bg-gray-700 transition-colors text-lg">
              ×
            </button>
          </div>
          <div class="p-4">
            <slot />
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.fade-enter-active, .fade-leave-active { transition: opacity 0.2s ease; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
</style>
