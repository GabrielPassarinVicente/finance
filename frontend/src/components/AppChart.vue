<script setup>
import { ref, onMounted, watch } from 'vue'
import { Chart, registerables } from 'chart.js'

Chart.register(...registerables)

const props = defineProps({
  type: { type: String, default: 'bar' },
  data: Object,
  options: { type: Object, default: () => ({}) }
})

const canvas = ref(null)
let chart = null

function renderizar() {
  if (chart) chart.destroy()
  if (!canvas.value || !props.data) return
  chart = new Chart(canvas.value, {
    type: props.type,
    data: props.data,
    options: { responsive: true, maintainAspectRatio: false, ...props.options }
  })
}

onMounted(renderizar)
watch(() => props.data, renderizar, { deep: true })
</script>

<template>
  <div class="relative" style="height: 300px">
    <canvas ref="canvas"></canvas>
  </div>
</template>
