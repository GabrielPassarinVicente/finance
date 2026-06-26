<script setup>
import { ref, onMounted, watch } from 'vue'
import { useTransacoesStore } from '../stores/transacoes'
import { useContasStore } from '../stores/contas'
import { useCategoriasStore } from '../stores/categorias'
import AppModal from '../components/AppModal.vue'
import AppTable from '../components/AppTable.vue'
import AppBadge from '../components/AppBadge.vue'

const store = useTransacoesStore()
const contasStore = useContasStore()
const categoriasStore = useCategoriasStore()

const modal = ref(false)
const editando = ref(null)
const confirmando = ref(null)
const salvando = ref(false)
const erro = ref('')
const page = ref(1)

const filtros = ref({ dataInicio: '', dataFim: '', contaId: '', tipo: '', status: '', page: 1, pageSize: 20 })

const form = ref({
  contaId: 0, categoriaId: 0, cartaoId: null, descricao: '', valor: 0,
  data: new Date().toISOString().split('T')[0], tipo: 1, formaPagamento: 0, status: 0, observacoes: ''
})

const colunas = [
  { key: 'data', label: 'Data' },
  { key: 'descricao', label: 'Descrição' },
  { key: 'categoriaNome', label: 'Categoria' },
  { key: 'contaNome', label: 'Conta' },
  { key: 'valor', label: 'Valor' },
  { key: 'status', label: 'Status' },
  { key: 'acoes', label: '' }
]

const tiposNome = ['Entrada', 'Saída']
const statusNome = ['Pago', 'Pendente', 'Agendado']
const formasPagNome = ['PIX', 'Cartão Crédito', 'Cartão Débito', 'TED', 'DOC', 'Dinheiro', 'Boleto']

onMounted(async () => {
  await Promise.all([contasStore.carregar(), categoriasStore.carregar()])
  carregar()
})

function carregar() {
  const params = { page: page.value, pageSize: 20 }
  if (filtros.value.dataInicio) params.dataInicio = filtros.value.dataInicio
  if (filtros.value.dataFim) params.dataFim = filtros.value.dataFim
  if (filtros.value.contaId) params.contaId = filtros.value.contaId
  if (filtros.value.tipo !== '') params.tipo = filtros.value.tipo
  if (filtros.value.status !== '') params.status = filtros.value.status
  store.carregar(params)
}

watch(filtros, () => { page.value = 1; carregar() }, { deep: true })

function abrirNovo() {
  editando.value = null
  form.value = {
    contaId: contasStore.contas[0]?.id || 0,
    categoriaId: categoriasStore.categorias[0]?.id || 0,
    cartaoId: null, descricao: '', valor: 0,
    data: new Date().toISOString().split('T')[0],
    tipo: 1, formaPagamento: 0, status: 0, observacoes: ''
  }
  erro.value = ''
  modal.value = true
}

function abrirEditar(t) {
  editando.value = t
  form.value = {
    contaId: t.contaId, categoriaId: t.categoriaId, cartaoId: t.cartaoId,
    descricao: t.descricao, valor: t.valor, data: t.data.split('T')[0],
    tipo: t.tipo, formaPagamento: t.formaPagamento, status: t.status, observacoes: t.observacoes || ''
  }
  erro.value = ''
  modal.value = true
}

async function salvar() {
  if (!form.value.descricao || !form.value.valor) { erro.value = 'Preencha descrição e valor.'; return }
  salvando.value = true
  try {
    if (editando.value) await store.atualizar(editando.value.id, form.value)
    else await store.criar(form.value)
    modal.value = false
    carregar()
  } catch (e) {
    erro.value = e.response?.data?.message || 'Erro ao salvar.'
  } finally { salvando.value = false }
}

async function excluir(id) {
  await store.excluir(id)
  confirmando.value = null
  carregar()
}

function formatarMoeda(v) {
  return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(v || 0)
}
function formatarData(d) {
  return new Date(d).toLocaleDateString('pt-BR')
}
</script>

<template>
  <div class="p-6 space-y-6">
    <div class="flex items-center justify-between">
      <h1 class="text-2xl font-bold text-gray-900 dark:text-white">Transações</h1>
      <button class="btn-primary" @click="abrirNovo">+ Nova Transação</button>
    </div>

    <!-- Filtros -->
    <div class="card">
      <div class="grid grid-cols-2 md:grid-cols-4 gap-3">
        <div>
          <label class="label">Data início</label>
          <input v-model="filtros.dataInicio" type="date" class="input" />
        </div>
        <div>
          <label class="label">Data fim</label>
          <input v-model="filtros.dataFim" type="date" class="input" />
        </div>
        <div>
          <label class="label">Conta</label>
          <select v-model="filtros.contaId" class="input">
            <option value="">Todas</option>
            <option v-for="c in contasStore.contas" :key="c.id" :value="c.id">{{ c.nome }}</option>
          </select>
        </div>
        <div>
          <label class="label">Tipo</label>
          <select v-model="filtros.tipo" class="input">
            <option value="">Todos</option>
            <option value="0">Entrada</option>
            <option value="1">Saída</option>
          </select>
        </div>
      </div>
    </div>

    <!-- Tabela -->
    <div class="card p-0">
      <AppTable :columns="colunas" :rows="store.transacoes" :loading="store.carregando">
        <template #data="{ value }">{{ formatarData(value) }}</template>
        <template #valor="{ row }">
          <span :class="row.tipo === 0 ? 'text-green-600 font-semibold' : 'text-red-600 font-semibold'">
            {{ row.tipo === 0 ? '+' : '-' }}{{ formatarMoeda(row.valor) }}
          </span>
        </template>
        <template #status="{ value }">
          <AppBadge :label="statusNome[value]"
            :color="value === 0 ? 'green' : value === 1 ? 'yellow' : 'blue'" />
        </template>
        <template #acoes="{ row }">
          <div class="flex gap-2 justify-end">
            <button @click="abrirEditar(row)" class="text-indigo-600 hover:text-indigo-800 dark:text-indigo-400 text-sm">Editar</button>
            <button @click="confirmando = row.id" class="text-red-600 hover:text-red-800 dark:text-red-400 text-sm">Excluir</button>
          </div>
        </template>
      </AppTable>

      <!-- Paginação -->
      <div v-if="store.totalPages > 1" class="flex items-center justify-between p-4 border-t border-gray-100 dark:border-gray-700">
        <p class="text-sm text-gray-500 dark:text-gray-400">{{ store.total }} registros</p>
        <div class="flex gap-2">
          <button @click="page--; carregar()" :disabled="page <= 1" class="btn-secondary text-sm px-3 py-1">‹</button>
          <span class="text-sm text-gray-700 dark:text-gray-300 px-3 py-1">{{ page }} / {{ store.totalPages }}</span>
          <button @click="page++; carregar()" :disabled="page >= store.totalPages" class="btn-secondary text-sm px-3 py-1">›</button>
        </div>
      </div>
    </div>

    <!-- Modal -->
    <AppModal :show="modal" :title="editando ? 'Editar Transação' : 'Nova Transação'" @close="modal = false">
      <form @submit.prevent="salvar" class="space-y-4">
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="label">Tipo</label>
            <select v-model.number="form.tipo" class="input">
              <option :value="0">Entrada</option>
              <option :value="1">Saída</option>
            </select>
          </div>
          <div>
            <label class="label">Valor (R$)</label>
            <input v-model.number="form.valor" type="number" step="0.01" min="0" class="input" required />
          </div>
        </div>
        <div>
          <label class="label">Descrição</label>
          <input v-model="form.descricao" class="input" placeholder="Ex: Supermercado" required />
        </div>
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="label">Data</label>
            <input v-model="form.data" type="date" class="input" required />
          </div>
          <div>
            <label class="label">Status</label>
            <select v-model.number="form.status" class="input">
              <option :value="0">Pago</option>
              <option :value="1">Pendente</option>
              <option :value="2">Agendado</option>
            </select>
          </div>
        </div>
        <div>
          <label class="label">Conta</label>
          <select v-model.number="form.contaId" class="input" required>
            <option v-for="c in contasStore.contas" :key="c.id" :value="c.id">{{ c.nome }}</option>
          </select>
        </div>
        <div>
          <label class="label">Categoria</label>
          <select v-model.number="form.categoriaId" class="input" required>
            <option v-for="c in categoriasStore.categorias" :key="c.id" :value="c.id">{{ c.nome }}</option>
          </select>
        </div>
        <div>
          <label class="label">Forma de Pagamento</label>
          <select v-model.number="form.formaPagamento" class="input">
            <option :value="0">PIX</option>
            <option :value="1">Cartão de Crédito</option>
            <option :value="2">Cartão de Débito</option>
            <option :value="3">TED</option>
            <option :value="4">DOC</option>
            <option :value="5">Dinheiro</option>
            <option :value="6">Boleto</option>
          </select>
        </div>
        <div>
          <label class="label">Observações</label>
          <textarea v-model="form.observacoes" class="input" rows="2"></textarea>
        </div>
        <div v-if="erro" class="text-red-600 text-sm">{{ erro }}</div>
        <div class="flex gap-3 justify-end">
          <button type="button" class="btn-secondary" @click="modal = false">Cancelar</button>
          <button type="submit" class="btn-primary" :disabled="salvando">{{ salvando ? 'Salvando...' : 'Salvar' }}</button>
        </div>
      </form>
    </AppModal>

    <AppModal :show="!!confirmando" title="Confirmar exclusão" @close="confirmando = null">
      <p class="mb-4 text-gray-700 dark:text-gray-300">Deseja excluir esta transação?</p>
      <div class="flex gap-3 justify-end">
        <button class="btn-secondary" @click="confirmando = null">Cancelar</button>
        <button class="btn-danger" @click="excluir(confirmando)">Excluir</button>
      </div>
    </AppModal>
  </div>
</template>
