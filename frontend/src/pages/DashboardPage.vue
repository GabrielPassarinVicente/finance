<script setup>
import { ref, onMounted, computed } from 'vue'
import api from '../services/api'
import AppChart from '../components/AppChart.vue'
import AppBadge from '../components/AppBadge.vue'

const dados = ref(null)
const carregando = ref(true)

onMounted(async () => {
  try {
    const { data } = await api.get('/dashboard')
    dados.value = data.data
  } finally { carregando.value = false }
})

const graficoBarras = computed(() => {
  if (!dados.value) return null
  return {
    labels: dados.value.graficoMensal.meses,
    datasets: [
      { label: 'Entradas', data: dados.value.graficoMensal.entradas, backgroundColor: '#22c55e' },
      { label: 'Saídas', data: dados.value.graficoMensal.saidas, backgroundColor: '#ef4444' },
    ]
  }
})

const graficoPizza = computed(() => {
  if (!dados.value) return null
  return {
    labels: dados.value.graficoCategorias.categorias,
    datasets: [{
      data: dados.value.graficoCategorias.valores,
      backgroundColor: dados.value.graficoCategorias.cores,
    }]
  }
})

function formatarMoeda(v) {
  return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(v || 0)
}

function formatarData(d) {
  return new Date(d).toLocaleDateString('pt-BR')
}
</script>

<template>
  <div class="p-4 md:p-6 space-y-4 md:space-y-6">
    <h1 class="text-xl md:text-2xl font-bold text-gray-900 dark:text-white">Dashboard</h1>

    <div v-if="carregando" class="text-center py-12 text-gray-400 text-sm">Carregando...</div>

    <template v-else-if="dados">
      <!-- Cards resumo -->
      <div class="grid grid-cols-2 lg:grid-cols-4 gap-3 md:gap-4">
        <div class="card">
          <p class="text-xs text-gray-500 dark:text-gray-400 font-medium">Saldo Total</p>
          <p class="text-xl md:text-2xl font-bold mt-1" :class="dados.resumo.saldoTotal >= 0 ? 'text-green-600' : 'text-red-600'">
            {{ formatarMoeda(dados.resumo.saldoTotal) }}
          </p>
        </div>
        <div class="card">
          <p class="text-xs text-gray-500 dark:text-gray-400 font-medium">Entradas</p>
          <p class="text-xl md:text-2xl font-bold mt-1 text-green-600">{{ formatarMoeda(dados.resumo.entradasMes) }}</p>
        </div>
        <div class="card">
          <p class="text-xs text-gray-500 dark:text-gray-400 font-medium">Saídas</p>
          <p class="text-xl md:text-2xl font-bold mt-1 text-red-500">{{ formatarMoeda(dados.resumo.saidasMes) }}</p>
        </div>
        <div class="card col-span-2 lg:col-span-1">
          <p class="text-xs text-gray-500 dark:text-gray-400 font-medium">Saldo do Mês</p>
          <p class="text-xl md:text-2xl font-bold mt-1" :class="dados.resumo.saldoMes >= 0 ? 'text-blue-600' : 'text-red-500'">
            {{ formatarMoeda(dados.resumo.saldoMes) }}
          </p>
        </div>
      </div>

      <!-- Alertas -->
      <div v-if="dados.faturasAVencer.length" class="card border-l-4 border-yellow-400">
        <h3 class="font-semibold text-yellow-700 dark:text-yellow-400 mb-2 text-sm">⚠️ Faturas a vencer em 7 dias</h3>
        <div v-for="f in dados.faturasAVencer" :key="f.cartaoId" class="text-sm text-gray-700 dark:text-gray-300">
          {{ f.cartaoNome }}: {{ formatarMoeda(f.valor) }} — vence em {{ f.diasParaVencer }} dia(s)
        </div>
      </div>

      <!-- Gráficos -->
      <div class="grid grid-cols-1 lg:grid-cols-2 gap-4 md:gap-6">
        <div class="card">
          <h2 class="text-sm font-semibold text-gray-700 dark:text-white mb-4">Últimos 6 meses</h2>
          <AppChart v-if="graficoBarras" type="bar" :data="graficoBarras" />
        </div>
        <div class="card">
          <h2 class="text-sm font-semibold text-gray-700 dark:text-white mb-4">Despesas por categoria</h2>
          <AppChart v-if="graficoPizza" type="doughnut" :data="graficoPizza"
            :options="{ plugins: { legend: { position: 'bottom' } } }" />
          <p v-else class="text-gray-400 text-center py-8 text-sm">Nenhuma despesa este mês.</p>
        </div>
      </div>

      <!-- Últimas transações -->
      <div class="card">
        <h2 class="text-sm font-semibold text-gray-700 dark:text-white mb-4">Últimas transações</h2>
        <div class="space-y-0">
          <div v-for="t in dados.ultimasTransacoes" :key="t.id"
            class="flex items-center justify-between py-3 border-b border-gray-50 dark:border-gray-700 last:border-0">
            <div class="flex items-center gap-3 min-w-0">
              <div class="w-2.5 h-2.5 rounded-full shrink-0" :style="{ backgroundColor: t.categoriaCor }"></div>
              <div class="min-w-0">
                <p class="text-sm font-medium text-gray-900 dark:text-white truncate">{{ t.descricao }}</p>
                <p class="text-xs text-gray-400">{{ t.categoriaNome }} · {{ formatarData(t.data) }}</p>
              </div>
            </div>
            <div class="text-right shrink-0 ml-3">
              <p class="text-sm font-bold" :class="t.tipo === 0 ? 'text-green-600' : 'text-red-500'">
                {{ t.tipo === 0 ? '+' : '-' }}{{ formatarMoeda(t.valor) }}
              </p>
              <AppBadge :label="t.status === 0 ? 'Pago' : t.status === 1 ? 'Pendente' : 'Agendado'"
                :color="t.status === 0 ? 'green' : t.status === 1 ? 'yellow' : 'blue'" />
            </div>
          </div>
          <p v-if="!dados.ultimasTransacoes.length" class="text-gray-400 text-sm text-center py-4">Nenhuma transação ainda.</p>
        </div>
      </div>
    </template>
  </div>
</template>
