<script setup>
import { ref, onMounted, inject } from 'vue'
import { useContasStore } from '../stores/contas'
import AppModal from '../components/AppModal.vue'
import AppTable from '../components/AppTable.vue'
import { formatarMoeda } from '../utils/format'

const toast = inject('toast')
const store = useContasStore()
const modal = ref(false)
const editando = ref(null)
const confirmando = ref(null)
const form = ref({ nome: '', banco: '', tipo: 0, saldoInicial: 0 })
const erro = ref('')
const salvando = ref(false)

const colunas = [
  { key: 'nome', label: 'Conta' },
  { key: 'banco', label: 'Banco' },
  { key: 'tipo', label: 'Tipo' },
  { key: 'saldoAtual', label: 'Saldo Atual' },
  { key: 'acoes', label: '' }
]

const tiposNome = ['Corrente', 'Poupança', 'Carteira', 'Digital']

onMounted(() => store.carregar())

function abrirNovo() {
  editando.value = null
  form.value = { nome: '', banco: '', tipo: 0, saldoInicial: 0 }
  erro.value = ''
  modal.value = true
}

function abrirEditar(c) {
  editando.value = c
  form.value = { nome: c.nome, banco: c.banco, tipo: c.tipo, saldoInicial: c.saldoInicial }
  erro.value = ''
  modal.value = true
}

async function salvar() {
  if (!form.value.nome) { erro.value = 'Nome é obrigatório.'; return }
  salvando.value = true
  try {
    if (editando.value) await store.atualizar(editando.value.id, form.value)
    else await store.criar(form.value)
    modal.value = false
    toast?.value?.show(editando.value ? 'Conta atualizada.' : 'Conta criada.')
  } catch (e) {
    erro.value = e.response?.data?.message || 'Erro ao salvar.'
  } finally { salvando.value = false }
}

async function excluir(id) {
  await store.excluir(id)
  confirmando.value = null
  toast?.value?.show('Conta excluída.')
}
</script>

<template>
  <div class="p-4 md:p-6 space-y-6">
    <div class="flex items-center justify-between">
      <h1 class="text-xl md:text-2xl font-bold text-gray-900 dark:text-white">Contas</h1>
      <button class="btn-primary" @click="abrirNovo">+ Nova Conta</button>
    </div>

    <div class="card p-0">
      <AppTable :columns="colunas" :rows="store.contas" :loading="store.carregando">
        <template #tipo="{ value }">{{ tiposNome[value] }}</template>
        <template #saldoAtual="{ value }">
          <span :class="value >= 0 ? 'text-green-600 font-semibold' : 'text-red-600 font-semibold'">{{ formatarMoeda(value) }}</span>
        </template>
        <template #acoes="{ row }">
          <div class="flex gap-2 justify-end">
            <button @click="abrirEditar(row)" class="text-blue-600 hover:text-blue-800 dark:text-blue-400 text-sm">Editar</button>
            <button @click="confirmando = row.id" class="text-red-600 hover:text-red-800 dark:text-red-400 text-sm">Excluir</button>
          </div>
        </template>
        <template #mobile-card="{ row }">
          <div class="px-4 py-3.5 flex items-center justify-between gap-2">
            <div>
              <p class="text-sm font-medium text-gray-900 dark:text-white">{{ row.nome }}</p>
              <p class="text-xs text-gray-400 mt-0.5">{{ row.banco }} · {{ tiposNome[row.tipo] }}</p>
            </div>
            <div class="text-right shrink-0">
              <p class="text-sm font-bold" :class="row.saldoAtual >= 0 ? 'text-green-600' : 'text-red-500'">
                {{ formatarMoeda(row.saldoAtual) }}
              </p>
              <div class="flex gap-3 mt-1 justify-end">
                <button @click="abrirEditar(row)" class="text-xs text-blue-600 font-medium">Editar</button>
                <button @click="confirmando = row.id" class="text-xs text-red-500 font-medium">Excluir</button>
              </div>
            </div>
          </div>
        </template>
      </AppTable>
    </div>

    <!-- Modal criar/editar -->
    <AppModal :show="modal" :title="editando ? 'Editar Conta' : 'Nova Conta'" @close="modal = false">
      <form @submit.prevent="salvar" class="space-y-4">
        <div>
          <label class="label">Nome</label>
          <input v-model="form.nome" class="input" placeholder="Ex: Conta Corrente Bradesco" required />
        </div>
        <div>
          <label class="label">Banco</label>
          <input v-model="form.banco" class="input" placeholder="Ex: Bradesco" />
        </div>
        <div>
          <label class="label">Tipo</label>
          <select v-model="form.tipo" class="input">
            <option :value="0">Corrente</option>
            <option :value="1">Poupança</option>
            <option :value="2">Carteira</option>
            <option :value="3">Digital</option>
          </select>
        </div>
        <div>
          <label class="label">Saldo Inicial (R$)</label>
          <input v-model.number="form.saldoInicial" type="number" step="0.01" class="input" />
        </div>
        <div v-if="erro" class="text-red-600 text-sm">{{ erro }}</div>
        <div class="flex gap-3 justify-end">
          <button type="button" class="btn-secondary" @click="modal = false">Cancelar</button>
          <button type="submit" class="btn-primary" :disabled="salvando">{{ salvando ? 'Salvando...' : 'Salvar' }}</button>
        </div>
      </form>
    </AppModal>

    <!-- Confirmação exclusão -->
    <AppModal :show="!!confirmando" title="Confirmar exclusão" @close="confirmando = null">
      <p class="text-gray-700 dark:text-gray-300 mb-4">Deseja desativar esta conta?</p>
      <div class="flex gap-3 justify-end">
        <button class="btn-secondary" @click="confirmando = null">Cancelar</button>
        <button class="btn-danger" @click="excluir(confirmando)">Excluir</button>
      </div>
    </AppModal>
  </div>
</template>
