<script setup>
import { ref, onMounted } from 'vue'
import api from '../services/api'
import AppModal from '../components/AppModal.vue'
import AppTable from '../components/AppTable.vue'

const notas = ref([])
const carregando = ref(false)
const modal = ref(false)
const salvando = ref(false)
const erro = ref('')

const filtros = ref({ dataInicio: '', dataFim: '', fornecedor: '' })

const form = ref({
  transacaoId: null, numeroNF: '', fornecedor: '', cnpj: '',
  dataEmissao: new Date().toISOString().split('T')[0],
  valorTotal: 0, descricao: '', arquivoUrl: ''
})

const colunas = [
  { key: 'numeroNF', label: 'NF' },
  { key: 'fornecedor', label: 'Fornecedor' },
  { key: 'cnpj', label: 'CNPJ' },
  { key: 'dataEmissao', label: 'Emissão' },
  { key: 'valorTotal', label: 'Valor' },
  { key: 'transacaoDescricao', label: 'Transação' },
  { key: 'acoes', label: '' }
]

onMounted(() => carregar())

async function carregar() {
  carregando.value = true
  try {
    const params = {}
    if (filtros.value.dataInicio) params.dataInicio = filtros.value.dataInicio
    if (filtros.value.dataFim) params.dataFim = filtros.value.dataFim
    if (filtros.value.fornecedor) params.fornecedor = filtros.value.fornecedor
    const { data } = await api.get('/notas-fiscais', { params })
    notas.value = data.data
  } finally { carregando.value = false }
}

function abrirNovo() {
  form.value = { transacaoId: null, numeroNF: '', fornecedor: '', cnpj: '',
    dataEmissao: new Date().toISOString().split('T')[0], valorTotal: 0, descricao: '', arquivoUrl: '' }
  erro.value = ''
  modal.value = true
}

async function salvar() {
  if (!form.value.numeroNF || !form.value.fornecedor) { erro.value = 'NF e fornecedor são obrigatórios.'; return }
  salvando.value = true
  try {
    await api.post('/notas-fiscais', form.value)
    modal.value = false
    await carregar()
  } catch (e) { erro.value = e.response?.data?.message || 'Erro.' } finally { salvando.value = false }
}

async function excluir(id) {
  if (!confirm('Excluir esta nota fiscal?')) return
  await api.delete(`/notas-fiscais/${id}`)
  await carregar()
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
      <h1 class="text-xl md:text-2xl font-bold text-gray-900 dark:text-white">Notas Fiscais</h1>
      <button class="btn-primary" @click="abrirNovo">+ Registrar NF</button>
    </div>

    <div class="card">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-3">
        <div>
          <label class="label">Data início</label>
          <input v-model="filtros.dataInicio" type="date" class="input" @change="carregar" />
        </div>
        <div>
          <label class="label">Data fim</label>
          <input v-model="filtros.dataFim" type="date" class="input" @change="carregar" />
        </div>
        <div>
          <label class="label">Fornecedor</label>
          <input v-model="filtros.fornecedor" class="input" placeholder="Buscar..." @input="carregar" />
        </div>
      </div>
    </div>

    <div class="card p-0">
      <AppTable :columns="colunas" :rows="notas" :loading="carregando">
        <template #dataEmissao="{ value }">{{ formatarData(value) }}</template>
        <template #valorTotal="{ value }">{{ formatarMoeda(value) }}</template>
        <template #transacaoDescricao="{ value }">{{ value || '—' }}</template>
        <template #acoes="{ row }">
          <button @click="excluir(row.id)" class="text-red-600 hover:text-red-800 text-sm">Excluir</button>
        </template>
        <template #mobile-card="{ row }">
          <div class="px-4 py-3.5 flex items-center justify-between gap-2">
            <div class="min-w-0">
              <p class="text-sm font-medium text-gray-900 dark:text-white">NF {{ row.numeroNF }}</p>
              <p class="text-xs text-gray-400 mt-0.5 truncate">{{ row.fornecedor }}</p>
              <p class="text-xs text-gray-400">{{ formatarData(row.dataEmissao) }}</p>
            </div>
            <div class="text-right shrink-0">
              <p class="text-sm font-bold text-gray-700 dark:text-gray-200">{{ formatarMoeda(row.valorTotal) }}</p>
              <div class="flex gap-3 mt-1 justify-end">
                <button @click="excluir(row.id)" class="text-xs text-red-500 font-medium">Excluir</button>
              </div>
            </div>
          </div>
        </template>
      </AppTable>
    </div>

    <AppModal :show="modal" title="Registrar Nota Fiscal" @close="modal = false">
      <form @submit.prevent="salvar" class="space-y-4">
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="label">Número da NF</label>
            <input v-model="form.numeroNF" class="input" placeholder="12345" required />
          </div>
          <div>
            <label class="label">Valor Total (R$)</label>
            <input v-model.number="form.valorTotal" type="number" step="0.01" class="input" />
          </div>
        </div>
        <div>
          <label class="label">Fornecedor</label>
          <input v-model="form.fornecedor" class="input" placeholder="Razão social" required />
        </div>
        <div>
          <label class="label">CNPJ</label>
          <input v-model="form.cnpj" class="input" placeholder="00.000.000/0001-00" />
        </div>
        <div>
          <label class="label">Data de Emissão</label>
          <input v-model="form.dataEmissao" type="date" class="input" />
        </div>
        <div>
          <label class="label">Descrição</label>
          <textarea v-model="form.descricao" class="input" rows="2"></textarea>
        </div>
        <div>
          <label class="label">URL do arquivo (opcional)</label>
          <input v-model="form.arquivoUrl" class="input" placeholder="https://..." />
        </div>
        <div v-if="erro" class="text-red-600 text-sm">{{ erro }}</div>
        <div class="flex gap-3 justify-end">
          <button type="button" class="btn-secondary" @click="modal = false">Cancelar</button>
          <button type="submit" class="btn-primary" :disabled="salvando">Salvar</button>
        </div>
      </form>
    </AppModal>
  </div>
</template>
