<script setup>
import { ref, onMounted, inject } from 'vue'
import { useCartoesStore } from '../stores/cartoes'
import { useContasStore } from '../stores/contas'
import AppModal from '../components/AppModal.vue'
import AppTable from '../components/AppTable.vue'
import { formatarMoeda } from '../utils/format'

const toast = inject('toast')
const store = useCartoesStore()
const contasStore = useContasStore()

const modal = ref(false)
const modalLancamento = ref(false)
const modalPagamento = ref(false)
const modalFaturas = ref(false)
const editando = ref(null)
const cartaoSelecionado = ref(null)
const faturaAtual = ref(null)
const faturas = ref([])
const salvando = ref(false)
const erro = ref('')

const form = ref({ contaId: 0, nome: '', bandeira: 0, limiteTotal: 0, diaFechamento: 1, diaVencimento: 10 })
const formLancamento = ref({ faturaId: 0, descricao: '', valor: 0, data: '', parcelas: 1, numeroParcela: 1 })
const formPagamento = ref({ faturaId: 0, contaDebitoId: 0 })

const colunas = [
  { key: 'nome', label: 'Cartão' },
  { key: 'bandeira', label: 'Bandeira' },
  { key: 'limiteTotal', label: 'Limite Total' },
  { key: 'limiteDisponivel', label: 'Disponível' },
  { key: 'diaVencimento', label: 'Vencimento' },
  { key: 'acoes', label: '' }
]

const bandeirasNome = ['Visa', 'Mastercard', 'Elo', 'Amex', 'Hipercard', 'Outros']

onMounted(async () => {
  await Promise.all([store.carregar(), contasStore.carregar()])
})

async function abrirFaturaAtual(cartao) {
  cartaoSelecionado.value = cartao
  faturaAtual.value = await store.obterFaturaAtual(cartao.id)
  formLancamento.value.faturaId = faturaAtual.value.id
  formLancamento.value.data = new Date().toISOString().split('T')[0]
  modalLancamento.value = true
}

async function abrirHistorico(cartao) {
  cartaoSelecionado.value = cartao
  faturas.value = await store.listarFaturas(cartao.id)
  modalFaturas.value = true
}

function abrirPagamento(cartao, fatura) {
  cartaoSelecionado.value = cartao
  formPagamento.value = { faturaId: fatura.id, contaDebitoId: cartao.contaId }
  modalPagamento.value = true
}

function abrirNovo() {
  editando.value = null
  form.value = { contaId: contasStore.contas[0]?.id || 0, nome: '', bandeira: 0, limiteTotal: 0, diaFechamento: 1, diaVencimento: 10 }
  erro.value = ''
  modal.value = true
}

function abrirEditar(c) {
  editando.value = c
  form.value = { contaId: c.contaId, nome: c.nome, bandeira: c.bandeira, limiteTotal: c.limiteTotal, diaFechamento: c.diaFechamento, diaVencimento: c.diaVencimento }
  erro.value = ''
  modal.value = true
}

async function salvar() {
  salvando.value = true
  try {
    if (editando.value) await store.atualizar(editando.value.id, form.value)
    else await store.criar(form.value)
    modal.value = false
    toast?.value?.show(editando.value ? 'Cartão atualizado.' : 'Cartão criado.')
  } catch (e) { erro.value = e.response?.data?.message || 'Erro.' } finally { salvando.value = false }
}

async function salvarLancamento() {
  salvando.value = true
  try {
    await store.adicionarLancamento(formLancamento.value)
    faturaAtual.value = await store.obterFaturaAtual(cartaoSelecionado.value.id)
    formLancamento.value = { faturaId: faturaAtual.value.id, descricao: '', valor: 0, data: new Date().toISOString().split('T')[0], parcelas: 1, numeroParcela: 1 }
    toast?.value?.show('Lançamento adicionado.')
  } catch (e) { erro.value = 'Erro ao adicionar.' } finally { salvando.value = false }
}

async function pagarFatura() {
  salvando.value = true
  try {
    await store.pagarFatura(formPagamento.value)
    await store.carregar()
    modalPagamento.value = false
    toast?.value?.show('Fatura paga com sucesso.')
  } catch (e) { erro.value = 'Erro ao pagar.' } finally { salvando.value = false }
}
</script>

<template>
  <div class="p-4 md:p-6 space-y-6">
    <div class="flex items-center justify-between">
      <h1 class="text-xl md:text-2xl font-bold text-gray-900 dark:text-white">Cartões</h1>
      <button class="btn-primary" @click="abrirNovo">+ Novo Cartão</button>
    </div>

    <div class="card p-0">
      <AppTable :columns="colunas" :rows="store.cartoes" :loading="store.carregando">
        <template #bandeira="{ value }">{{ bandeirasNome[value] }}</template>
        <template #limiteTotal="{ value }">{{ formatarMoeda(value) }}</template>
        <template #limiteDisponivel="{ value }">
          <span :class="value >= 0 ? 'text-green-600' : 'text-red-600'">{{ formatarMoeda(value) }}</span>
        </template>
        <template #diaVencimento="{ value }">Dia {{ value }}</template>
        <template #acoes="{ row }">
          <div class="flex flex-wrap gap-2 justify-end">
            <button @click="abrirFaturaAtual(row)" class="text-blue-600 dark:text-blue-400 text-sm">Fatura</button>
            <button @click="abrirHistorico(row)" class="text-blue-600 dark:text-blue-400 text-sm">Histórico</button>
            <button @click="abrirEditar(row)" class="text-gray-600 dark:text-gray-400 text-sm">Editar</button>
          </div>
        </template>
        <template #mobile-card="{ row }">
          <div class="px-4 py-3.5">
            <div class="flex justify-between items-start">
              <div>
                <p class="text-sm font-medium text-gray-900 dark:text-white">{{ row.nome }}</p>
                <p class="text-xs text-gray-400 mt-0.5">{{ bandeirasNome[row.bandeira] }} · Vence dia {{ row.diaVencimento }}</p>
              </div>
              <div class="text-right shrink-0">
                <p class="text-xs text-gray-400">Limite</p>
                <p class="text-sm font-bold text-gray-700 dark:text-gray-200">{{ formatarMoeda(row.limiteTotal) }}</p>
              </div>
            </div>
            <div class="flex gap-3 mt-2">
              <button @click="abrirFaturaAtual(row)" class="text-xs text-blue-600 font-medium">Fatura</button>
              <button @click="abrirHistorico(row)" class="text-xs text-blue-600 font-medium">Histórico</button>
              <button @click="abrirEditar(row)" class="text-xs text-gray-600 font-medium">Editar</button>
            </div>
          </div>
        </template>
      </AppTable>
    </div>

    <!-- Modal novo/editar cartão -->
    <AppModal :show="modal" :title="editando ? 'Editar Cartão' : 'Novo Cartão'" @close="modal = false">
      <form @submit.prevent="salvar" class="space-y-4">
        <div>
          <label class="label">Nome do cartão</label>
          <input v-model="form.nome" class="input" placeholder="Ex: Nubank Platinum" required />
        </div>
        <div>
          <label class="label">Conta vinculada</label>
          <select v-model.number="form.contaId" class="input">
            <option v-for="c in contasStore.contas" :key="c.id" :value="c.id">{{ c.nome }}</option>
          </select>
        </div>
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="label">Bandeira</label>
            <select v-model.number="form.bandeira" class="input">
              <option v-for="(b, i) in bandeirasNome" :key="i" :value="i">{{ b }}</option>
            </select>
          </div>
          <div>
            <label class="label">Limite (R$)</label>
            <input v-model.number="form.limiteTotal" type="number" step="0.01" class="input" />
          </div>
        </div>
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="label">Dia fechamento</label>
            <input v-model.number="form.diaFechamento" type="number" min="1" max="31" class="input" />
          </div>
          <div>
            <label class="label">Dia vencimento</label>
            <input v-model.number="form.diaVencimento" type="number" min="1" max="31" class="input" />
          </div>
        </div>
        <div v-if="erro" class="text-red-600 text-sm">{{ erro }}</div>
        <div class="flex gap-3 justify-end">
          <button type="button" class="btn-secondary" @click="modal = false">Cancelar</button>
          <button type="submit" class="btn-primary" :disabled="salvando">Salvar</button>
        </div>
      </form>
    </AppModal>

    <!-- Modal fatura atual + lançamento -->
    <AppModal :show="modalLancamento" :title="`Fatura Atual — ${cartaoSelecionado?.nome}`" @close="modalLancamento = false">
      <div v-if="faturaAtual">
        <div class="flex items-center justify-between mb-4 p-3 bg-gray-50 dark:bg-gray-700 rounded-lg">
          <span class="text-gray-600 dark:text-gray-300">Total da fatura</span>
          <span class="text-xl font-bold text-red-600">{{ formatarMoeda(faturaAtual.valorTotal) }}</span>
        </div>

        <div class="space-y-2 mb-4 max-h-40 overflow-y-auto">
          <div v-for="l in faturaAtual.lancamentos" :key="l.id" class="flex justify-between text-sm py-1 border-b border-gray-100 dark:border-gray-700">
            <span class="text-gray-700 dark:text-gray-300">{{ l.descricao }}</span>
            <span class="font-medium">{{ formatarMoeda(l.valor) }}</span>
          </div>
          <p v-if="!faturaAtual.lancamentos.length" class="text-gray-400 text-sm text-center py-2">Nenhum lançamento.</p>
        </div>

        <div class="border-t border-gray-200 dark:border-gray-700 pt-4">
          <h3 class="font-medium text-gray-900 dark:text-white mb-3">Adicionar lançamento</h3>
          <div class="space-y-3">
            <input v-model="formLancamento.descricao" class="input" placeholder="Descrição" />
            <div class="grid grid-cols-2 gap-2">
              <input v-model.number="formLancamento.valor" type="number" step="0.01" class="input" placeholder="Valor R$" />
              <input v-model="formLancamento.data" type="date" class="input" />
            </div>
            <button @click="salvarLancamento" class="btn-primary w-full justify-center" :disabled="salvando">Adicionar</button>
          </div>
        </div>

        <div v-if="!faturaAtual.paga" class="mt-4">
          <button @click="abrirPagamento(cartaoSelecionado, faturaAtual)" class="btn-secondary w-full justify-center text-green-600 dark:text-green-400">
            💳 Pagar fatura
          </button>
        </div>
        <div v-else class="mt-4 p-2 bg-green-50 dark:bg-green-900/20 rounded text-green-700 dark:text-green-400 text-sm text-center">
          ✓ Fatura paga
        </div>
      </div>
    </AppModal>

    <!-- Modal pagar fatura -->
    <AppModal :show="modalPagamento" title="Pagar Fatura" @close="modalPagamento = false">
      <p class="text-gray-700 dark:text-gray-300 mb-4">
        Pagar {{ formatarMoeda(faturaAtual?.valorTotal) }} da fatura de {{ cartaoSelecionado?.nome }}?
      </p>
      <div class="mb-4">
        <label class="label">Débitar da conta</label>
        <select v-model.number="formPagamento.contaDebitoId" class="input">
          <option v-for="c in contasStore.contas" :key="c.id" :value="c.id">{{ c.nome }}</option>
        </select>
      </div>
      <div v-if="erro" class="text-red-600 text-sm mb-2">{{ erro }}</div>
      <div class="flex gap-3 justify-end">
        <button class="btn-secondary" @click="modalPagamento = false">Cancelar</button>
        <button class="btn-primary" @click="pagarFatura" :disabled="salvando">Confirmar Pagamento</button>
      </div>
    </AppModal>

    <!-- Modal histórico de faturas -->
    <AppModal :show="modalFaturas" :title="`Histórico — ${cartaoSelecionado?.nome}`" @close="modalFaturas = false">
      <div class="space-y-3">
        <div v-for="f in faturas" :key="f.id" class="p-3 rounded-lg border border-gray-200 dark:border-gray-700">
          <div class="flex items-center justify-between">
            <span class="font-medium text-gray-900 dark:text-white">{{ String(f.mes).padStart(2,'0') }}/{{ f.ano }}</span>
            <span :class="f.paga ? 'text-green-600' : 'text-red-600'" class="font-bold">{{ formatarMoeda(f.valorTotal) }}</span>
          </div>
          <span :class="f.paga ? 'text-green-600' : 'text-yellow-600'" class="text-xs">{{ f.paga ? '✓ Paga' : '○ Em aberto' }}</span>
        </div>
        <p v-if="!faturas.length" class="text-gray-400 text-center py-4">Nenhum histórico.</p>
      </div>
    </AppModal>
  </div>
</template>
