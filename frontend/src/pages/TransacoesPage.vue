<script setup>
import { ref, onMounted, watch, inject } from 'vue'
import { useTransacoesStore } from '../stores/transacoes'
import { useContasStore } from '../stores/contas'
import { useCategoriasStore } from '../stores/categorias'
import AppModal from '../components/AppModal.vue'
import AppTable from '../components/AppTable.vue'
import AppBadge from '../components/AppBadge.vue'
import { uploadArquivo } from '../services/api'
import { formatarMoeda, formatarData } from '../utils/format'

const toast = inject('toast')
const store = useTransacoesStore()
const contasStore = useContasStore()
const categoriasStore = useCategoriasStore()

const modal = ref(false)
const editando = ref(null)
const confirmando = ref(null)
const salvando = ref(false)
const erro = ref('')
const page = ref(1)
const uploadando = ref(false)

const filtros = ref({ dataInicio: '', dataFim: '', contaId: '', tipo: '', status: '', page: 1, pageSize: 20 })

const form = ref({
  contaId: 0, categoriaId: 0, cartaoId: null, descricao: '', valor: 0,
  data: new Date().toISOString().split('T')[0], tipo: 1, formaPagamento: 0, status: 0,
  observacoes: '', comprovanteUrl: null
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

const statusNome = ['Pago', 'Pendente', 'Agendado']

const formasPag = [
  { value: 0, label: 'PIX' },
  { value: 6, label: 'Boleto' },
  { value: 1, label: 'Crédito' },
  { value: 2, label: 'Débito' },
  { value: 3, label: 'TED' },
  { value: 5, label: 'Dinheiro' },
]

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
    tipo: 1, formaPagamento: 0, status: 0, observacoes: '', comprovanteUrl: null
  }
  erro.value = ''
  modal.value = true
}

function abrirEditar(t) {
  editando.value = t
  form.value = {
    contaId: t.contaId, categoriaId: t.categoriaId, cartaoId: t.cartaoId,
    descricao: t.descricao, valor: t.valor, data: t.data.split('T')[0],
    tipo: t.tipo, formaPagamento: t.formaPagamento, status: t.status,
    observacoes: t.observacoes || '', comprovanteUrl: t.comprovanteUrl || null
  }
  erro.value = ''
  modal.value = true
}

async function handleComprovante(e) {
  const file = e.target.files[0]
  if (!file) return
  uploadando.value = true
  try {
    form.value.comprovanteUrl = await uploadArquivo(file)
  } catch {
    erro.value = 'Erro ao enviar comprovante.'
  } finally {
    uploadando.value = false
  }
}

async function salvar() {
  if (!form.value.descricao || !form.value.valor) { erro.value = 'Preencha descrição e valor.'; return }
  salvando.value = true
  try {
    if (editando.value) await store.atualizar(editando.value.id, form.value)
    else await store.criar(form.value)
    modal.value = false
    carregar()
    toast?.value?.show(editando.value ? 'Transação atualizada.' : 'Transação criada.')
  } catch (e) {
    erro.value = e.response?.data?.message || 'Erro ao salvar.'
  } finally { salvando.value = false }
}

async function excluir(id) {
  await store.excluir(id)
  confirmando.value = null
  carregar()
  toast?.value?.show('Transação excluída.')
}
</script>

<template>
  <div class="p-4 md:p-6 space-y-4 md:space-y-6">
    <div class="flex items-center justify-between">
      <h1 class="text-xl md:text-2xl font-bold text-gray-900 dark:text-white">Transações</h1>
      <button class="btn-primary text-sm" @click="abrirNovo">+ Nova</button>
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

    <!-- Lista -->
    <div class="card p-0 overflow-hidden">
      <AppTable :columns="colunas" :rows="store.transacoes" :loading="store.carregando">
        <!-- Desktop slots -->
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
          <div class="flex gap-3 justify-end">
            <button @click="abrirEditar(row)" class="text-blue-600 hover:text-blue-800 dark:text-blue-400 text-sm font-medium">Editar</button>
            <button @click="confirmando = row.id" class="text-red-500 hover:text-red-700 text-sm font-medium">Excluir</button>
          </div>
        </template>

        <!-- Mobile card slot -->
        <template #mobile-card="{ row }">
          <div class="px-4 py-3.5">
            <div class="flex items-start justify-between gap-2">
              <div class="flex items-center gap-2.5 min-w-0">
                <div class="w-2.5 h-2.5 rounded-full shrink-0 mt-0.5" :style="{ backgroundColor: row.categoriaCor }"></div>
                <div class="min-w-0">
                  <p class="text-sm font-medium text-gray-900 dark:text-white truncate">{{ row.descricao }}</p>
                  <p class="text-xs text-gray-400 dark:text-gray-500 mt-0.5">{{ row.categoriaNome }} · {{ formatarData(row.data) }}</p>
                </div>
              </div>
              <div class="text-right shrink-0">
                <p class="text-sm font-bold" :class="row.tipo === 0 ? 'text-green-600' : 'text-red-500'">
                  {{ row.tipo === 0 ? '+' : '-' }}{{ formatarMoeda(row.valor) }}
                </p>
                <AppBadge class="mt-1" :label="statusNome[row.status]"
                  :color="row.status === 0 ? 'green' : row.status === 1 ? 'yellow' : 'blue'" />
              </div>
            </div>
            <div class="flex items-center gap-3 mt-2.5">
              <button @click="abrirEditar(row)" class="text-xs text-blue-600 font-medium">Editar</button>
              <button @click="confirmando = row.id" class="text-xs text-red-500 font-medium">Excluir</button>
              <a v-if="row.comprovanteUrl" :href="row.comprovanteUrl" target="_blank"
                class="text-xs text-gray-400 font-medium">📎 Comprovante</a>
            </div>
          </div>
        </template>
      </AppTable>

      <!-- Paginação -->
      <div v-if="store.totalPages > 1" class="flex items-center justify-between p-4 border-t border-gray-50 dark:border-gray-700">
        <p class="text-sm text-gray-400">{{ store.total }} registros</p>
        <div class="flex gap-2">
          <button @click="page--; carregar()" :disabled="page <= 1" class="btn-secondary text-sm px-3 py-1">‹</button>
          <span class="text-sm text-gray-600 dark:text-gray-300 px-2 py-1">{{ page }} / {{ store.totalPages }}</span>
          <button @click="page++; carregar()" :disabled="page >= store.totalPages" class="btn-secondary text-sm px-3 py-1">›</button>
        </div>
      </div>
    </div>

    <!-- Modal criar/editar -->
    <AppModal :show="modal" :title="editando ? 'Editar Transação' : 'Nova Transação'" @close="modal = false">
      <form @submit.prevent="salvar" class="space-y-4">
        <!-- Tipo -->
        <div class="grid grid-cols-2 gap-2">
          <button type="button" @click="form.tipo = 1"
            :class="['py-2.5 rounded-lg text-sm font-semibold transition-colors',
              form.tipo === 1 ? 'bg-red-500 text-white' : 'bg-gray-100 text-gray-600 dark:bg-gray-700 dark:text-gray-300']">
            ↑ Saída
          </button>
          <button type="button" @click="form.tipo = 0"
            :class="['py-2.5 rounded-lg text-sm font-semibold transition-colors',
              form.tipo === 0 ? 'bg-green-500 text-white' : 'bg-gray-100 text-gray-600 dark:bg-gray-700 dark:text-gray-300']">
            ↓ Entrada
          </button>
        </div>

        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="label">Valor (R$)</label>
            <input v-model.number="form.valor" type="number" step="0.01" min="0"
              inputmode="decimal" class="input" required />
          </div>
          <div>
            <label class="label">Data</label>
            <input v-model="form.data" type="date" class="input" required />
          </div>
        </div>

        <div>
          <label class="label">Descrição</label>
          <input v-model="form.descricao" class="input" placeholder="Ex: Conta de água" required />
        </div>

        <!-- Forma de pagamento chips -->
        <div>
          <label class="label">Forma de Pagamento</label>
          <div class="flex flex-wrap gap-2">
            <button v-for="f in formasPag" :key="f.value" type="button"
              @click="form.formaPagamento = f.value"
              :class="['px-3 py-1.5 rounded-full text-xs font-medium border transition-colors',
                form.formaPagamento === f.value
                  ? 'bg-blue-600 text-white border-blue-600'
                  : 'bg-white text-gray-600 border-gray-200 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600']">
              {{ f.label }}
            </button>
          </div>
        </div>

        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="label">Status</label>
            <select v-model.number="form.status" class="input">
              <option :value="0">Pago</option>
              <option :value="1">Pendente</option>
              <option :value="2">Agendado</option>
            </select>
          </div>
          <div>
            <label class="label">Conta</label>
            <select v-model.number="form.contaId" class="input" required>
              <option v-for="c in contasStore.contas" :key="c.id" :value="c.id">{{ c.nome }}</option>
            </select>
          </div>
        </div>

        <div>
          <label class="label">Categoria</label>
          <select v-model.number="form.categoriaId" class="input" required>
            <option v-for="c in categoriasStore.categorias" :key="c.id" :value="c.id">{{ c.nome }}</option>
          </select>
        </div>

        <!-- Comprovante -->
        <div>
          <label class="label">Comprovante</label>
          <div v-if="form.comprovanteUrl" class="flex items-center gap-2 p-2.5 bg-gray-50 dark:bg-gray-700 rounded-lg">
            <a :href="form.comprovanteUrl" target="_blank" class="text-sm text-blue-600 dark:text-blue-400 flex-1 truncate">
              📎 Ver comprovante
            </a>
            <button type="button" @click="form.comprovanteUrl = null"
              class="text-gray-400 hover:text-red-500 text-sm">✕</button>
          </div>
          <label v-else
            class="flex items-center gap-2 px-3 py-2.5 border border-dashed border-gray-300 dark:border-gray-600 rounded-lg cursor-pointer hover:border-blue-400 transition-colors">
            <span class="text-sm text-gray-500">{{ uploadando ? 'Enviando...' : '📎 Anexar comprovante (foto, PDF)' }}</span>
            <input type="file" class="hidden" accept="image/*,application/pdf" capture="environment"
              @change="handleComprovante" :disabled="uploadando" />
          </label>
        </div>

        <div>
          <label class="label">Observações</label>
          <textarea v-model="form.observacoes" class="input" rows="2" placeholder="Opcional"></textarea>
        </div>

        <div v-if="erro" class="text-red-600 text-sm">{{ erro }}</div>
        <div class="flex gap-3 pt-1">
          <button type="button" class="btn-secondary flex-1 justify-center" @click="modal = false">Cancelar</button>
          <button type="submit" class="btn-primary flex-1 justify-center" :disabled="salvando || uploadando">
            {{ salvando ? 'Salvando...' : 'Salvar' }}
          </button>
        </div>
      </form>
    </AppModal>

    <AppModal :show="!!confirmando" title="Confirmar exclusão" @close="confirmando = null">
      <p class="mb-4 text-gray-600 dark:text-gray-300 text-sm">Deseja excluir esta transação?</p>
      <div class="flex gap-3 justify-end">
        <button class="btn-secondary" @click="confirmando = null">Cancelar</button>
        <button class="btn-danger" @click="excluir(confirmando)">Excluir</button>
      </div>
    </AppModal>
  </div>
</template>
