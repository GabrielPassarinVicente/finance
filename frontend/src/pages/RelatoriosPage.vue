<script setup>
import { ref, onMounted } from 'vue'
import api from '../services/api'
import { useContasStore } from '../stores/contas'
import { useCategoriasStore } from '../stores/categorias'
import AppTable from '../components/AppTable.vue'
import AppBadge from '../components/AppBadge.vue'

const contasStore = useContasStore()
const categoriasStore = useCategoriasStore()
const transacoes = ref([])
const carregando = ref(false)

const filtros = ref({ dataInicio: '', dataFim: '', contaId: '', categoriaId: '', formaPagamento: '', tipo: '' })

const colunas = [
  { key: 'data', label: 'Data' },
  { key: 'descricao', label: 'Descrição' },
  { key: 'categoriaNome', label: 'Categoria' },
  { key: 'contaNome', label: 'Conta' },
  { key: 'formaPagamento', label: 'Forma Pag.' },
  { key: 'valor', label: 'Valor' },
  { key: 'status', label: 'Status' },
]

const statusNome = ['Pago', 'Pendente', 'Agendado']
const formasPagNome = ['PIX', 'Cartão Crédito', 'Cartão Débito', 'TED', 'DOC', 'Dinheiro', 'Boleto']

onMounted(async () => {
  await Promise.all([contasStore.carregar(), categoriasStore.carregar()])
})

async function buscar() {
  carregando.value = true
  try {
    const params = { page: 1, pageSize: 500 }
    if (filtros.value.dataInicio) params.dataInicio = filtros.value.dataInicio
    if (filtros.value.dataFim) params.dataFim = filtros.value.dataFim
    if (filtros.value.contaId) params.contaId = filtros.value.contaId
    if (filtros.value.categoriaId) params.categoriaId = filtros.value.categoriaId
    if (filtros.value.tipo !== '') params.tipo = filtros.value.tipo
    if (filtros.value.formaPagamento !== '') params.formaPagamento = filtros.value.formaPagamento
    const { data } = await api.get('/transacoes', { params })
    transacoes.value = data.data.items
  } finally { carregando.value = false }
}

function exportarCSV() {
  const headers = ['Data', 'Descrição', 'Categoria', 'Conta', 'Tipo', 'Forma Pagamento', 'Valor', 'Status']
  const tiposNome = ['Entrada', 'Saída']
  const rows = transacoes.value.map(t => [
    new Date(t.data).toLocaleDateString('pt-BR'),
    `"${t.descricao}"`,
    t.categoriaNome,
    t.contaNome,
    tiposNome[t.tipo],
    formasPagNome[t.formaPagamento],
    t.valor.toFixed(2).replace('.', ','),
    statusNome[t.status]
  ])
  const csv = [headers.join(';'), ...rows.map(r => r.join(';'))].join('\n')
  const blob = new Blob(['﻿' + csv], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = `relatorio-${new Date().toISOString().split('T')[0]}.csv`
  a.click()
  URL.revokeObjectURL(url)
}

function formatarMoeda(v) {
  return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(v || 0)
}
function formatarData(d) {
  return new Date(d).toLocaleDateString('pt-BR')
}
</script>

<template>
  <div class="p-4 md:p-6 space-y-6">
    <div class="flex items-center justify-between">
      <h1 class="text-xl md:text-2xl font-bold text-gray-900 dark:text-white">Relatórios</h1>
      <button v-if="transacoes.length" @click="exportarCSV" class="btn-secondary">⬇ Exportar CSV</button>
    </div>

    <div class="card">
      <div class="grid grid-cols-2 md:grid-cols-3 gap-3 mb-4">
        <div>
          <label class="label">Data início</label>
          <input v-model="filtros.dataInicio" type="date" class="input" />
        </div>
        <div>
          <label class="label">Data fim</label>
          <input v-model="filtros.dataFim" type="date" class="input" />
        </div>
        <div>
          <label class="label">Tipo</label>
          <select v-model="filtros.tipo" class="input">
            <option value="">Todos</option>
            <option value="0">Entrada</option>
            <option value="1">Saída</option>
          </select>
        </div>
        <div>
          <label class="label">Conta</label>
          <select v-model="filtros.contaId" class="input">
            <option value="">Todas</option>
            <option v-for="c in contasStore.contas" :key="c.id" :value="c.id">{{ c.nome }}</option>
          </select>
        </div>
        <div>
          <label class="label">Categoria</label>
          <select v-model="filtros.categoriaId" class="input">
            <option value="">Todas</option>
            <option v-for="c in categoriasStore.categorias" :key="c.id" :value="c.id">{{ c.nome }}</option>
          </select>
        </div>
        <div>
          <label class="label">Forma de pagamento</label>
          <select v-model="filtros.formaPagamento" class="input">
            <option value="">Todas</option>
            <option v-for="(f, i) in formasPagNome" :key="i" :value="i">{{ f }}</option>
          </select>
        </div>
      </div>
      <button class="btn-primary" @click="buscar" :disabled="carregando">
        {{ carregando ? 'Buscando...' : '🔍 Buscar' }}
      </button>
    </div>

    <div v-if="transacoes.length" class="card p-0">
      <AppTable :columns="colunas" :rows="transacoes" :loading="carregando">
        <template #data="{ value }">{{ formatarData(value) }}</template>
        <template #formaPagamento="{ value }">{{ formasPagNome[value] }}</template>
        <template #valor="{ row }">
          <span :class="row.tipo === 0 ? 'text-green-600 font-semibold' : 'text-red-600 font-semibold'">
            {{ row.tipo === 0 ? '+' : '-' }}{{ formatarMoeda(row.valor) }}
          </span>
        </template>
        <template #status="{ value }">
          <AppBadge :label="statusNome[value]"
            :color="value === 0 ? 'green' : value === 1 ? 'yellow' : 'blue'" />
        </template>
        <template #mobile-card="{ row }">
          <div class="px-4 py-3.5 flex items-center justify-between gap-2">
            <div class="min-w-0">
              <p class="text-sm font-medium text-gray-900 dark:text-white truncate">{{ row.descricao }}</p>
              <p class="text-xs text-gray-400 mt-0.5">{{ row.categoriaNome }} · {{ formatarData(row.data) }}</p>
              <p class="text-xs text-gray-400">{{ formasPagNome[row.formaPagamento] }}</p>
            </div>
            <div class="text-right shrink-0">
              <p class="text-sm font-bold" :class="row.tipo === 0 ? 'text-green-600' : 'text-red-500'">
                {{ row.tipo === 0 ? '+' : '-' }}{{ formatarMoeda(row.valor) }}
              </p>
              <AppBadge :label="statusNome[row.status]"
                :color="row.status === 0 ? 'green' : row.status === 1 ? 'yellow' : 'blue'" />
            </div>
          </div>
        </template>
      </AppTable>
    </div>

    <div v-else-if="!carregando" class="text-center py-12 text-gray-400">
      Use os filtros acima e clique em Buscar.
    </div>
  </div>
</template>
