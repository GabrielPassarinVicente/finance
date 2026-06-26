<script setup>
defineProps({
  columns: Array,
  rows: Array,
  loading: Boolean,
  emptyText: { type: String, default: 'Nenhum registro encontrado.' }
})
</script>

<template>
  <div class="overflow-x-auto">
    <table class="w-full text-sm">
      <thead>
        <tr class="border-b border-gray-200 dark:border-gray-700">
          <th v-for="col in columns" :key="col.key"
            class="px-4 py-3 text-left text-xs font-semibold text-gray-500 dark:text-gray-400 uppercase tracking-wider">
            {{ col.label }}
          </th>
        </tr>
      </thead>
      <tbody>
        <tr v-if="loading">
          <td :colspan="columns.length" class="px-4 py-8 text-center text-gray-400">Carregando...</td>
        </tr>
        <tr v-else-if="!rows?.length">
          <td :colspan="columns.length" class="px-4 py-8 text-center text-gray-400">{{ emptyText }}</td>
        </tr>
        <tr v-else v-for="(row, i) in rows" :key="i"
          class="border-b border-gray-100 dark:border-gray-700 hover:bg-gray-50 dark:hover:bg-gray-700/50 transition-colors">
          <td v-for="col in columns" :key="col.key" class="px-4 py-3 text-gray-900 dark:text-gray-200">
            <slot :name="col.key" :row="row" :value="row[col.key]">{{ row[col.key] }}</slot>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
