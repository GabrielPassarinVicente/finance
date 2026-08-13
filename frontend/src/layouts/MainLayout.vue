<script setup>
import { ref, provide, onMounted } from 'vue'
import AppSidebar from '../components/AppSidebar.vue'
import AppTopbar from '../components/AppTopbar.vue'
import AppDrawer from '../components/AppDrawer.vue'
import AppToast from '../components/AppToast.vue'
import AppModal from '../components/AppModal.vue'
import { useTransacoesStore } from '../stores/transacoes'
import { useContasStore } from '../stores/contas'
import { useCategoriasStore } from '../stores/categorias'

const toast = ref(null)
provide('toast', toast)

const drawerOpen = ref(false)
const fabOpen = ref(false)
const salvando = ref(false)
const erro = ref('')

const transacoesStore = useTransacoesStore()
const contasStore = useContasStore()
const categoriasStore = useCategoriasStore()

onMounted(async () => {
  try {
    await Promise.all([contasStore.carregar(), categoriasStore.carregar()])
  } catch {
    // stores will be empty — selects show no options, user can still type
  }
})

const quickForm = ref({
  tipo: 1,
  valor: '',
  descricao: '',
  contaId: 0,
  categoriaId: 0,
  formaPagamento: 0,
  status: 0,
  data: new Date().toISOString().split('T')[0],
  observacoes: '',
  comprovanteUrl: null,
  cartaoId: null
})

function abrirFab() {
  quickForm.value = {
    tipo: 1, valor: '', descricao: '',
    contaId: contasStore.contas[0]?.id || 0,
    categoriaId: categoriasStore.categorias[0]?.id || 0,
    formaPagamento: 0, status: 0,
    data: new Date().toISOString().split('T')[0],
    observacoes: '', comprovanteUrl: null, cartaoId: null
  }
  erro.value = ''
  fabOpen.value = true
}

async function salvarQuick() {
  if (!quickForm.value.descricao || !quickForm.value.valor) {
    erro.value = 'Preencha descrição e valor.'
    return
  }
  salvando.value = true
  try {
    await transacoesStore.criar({
      ...quickForm.value,
      valor: parseFloat(quickForm.value.valor)
    })
    fabOpen.value = false
    toast.value?.show('Transação criada.')
  } catch (e) {
    erro.value = e?.response?.data?.message || 'Erro ao salvar. Tente novamente.'
  } finally {
    salvando.value = false
  }
}

const formasPag = [
  { value: 0, label: 'PIX' },
  { value: 6, label: 'Boleto' },
  { value: 1, label: 'Crédito' },
  { value: 2, label: 'Débito' },
  { value: 5, label: 'Dinheiro' },
]
</script>

<template>
  <div class="flex min-h-screen bg-gray-50 dark:bg-gray-900">
    <AppSidebar />
    <AppTopbar @toggle="drawerOpen = true" />
    <AppDrawer :open="drawerOpen" @close="drawerOpen = false" />

    <main class="flex-1 overflow-y-auto pt-14 md:pt-0 min-w-0">
      <RouterView />
    </main>

    <!-- FAB mobile -->
    <button @click="abrirFab"
      class="md:hidden fixed bottom-6 right-5 z-40 w-14 h-14 rounded-full bg-blue-600 text-white shadow-lg flex items-center justify-center text-2xl font-light hover:bg-blue-700 active:scale-95 transition-all">
      +
    </button>

    <!-- Quick Add Modal -->
    <AppModal :show="fabOpen" title="Nova Transação" @close="fabOpen = false">
      <form @submit.prevent="salvarQuick" class="space-y-4">
        <!-- Tipo toggle -->
        <div class="grid grid-cols-2 gap-2">
          <button type="button" @click="quickForm.tipo = 1"
            :class="['py-2.5 rounded-lg text-sm font-semibold transition-colors',
              quickForm.tipo === 1 ? 'bg-red-500 text-white' : 'bg-gray-100 text-gray-600 dark:bg-gray-700 dark:text-gray-300']">
            ↑ Saída
          </button>
          <button type="button" @click="quickForm.tipo = 0"
            :class="['py-2.5 rounded-lg text-sm font-semibold transition-colors',
              quickForm.tipo === 0 ? 'bg-green-500 text-white' : 'bg-gray-100 text-gray-600 dark:bg-gray-700 dark:text-gray-300']">
            ↓ Entrada
          </button>
        </div>

        <!-- Valor -->
        <div>
          <label class="label">Valor (R$)</label>
          <input v-model="quickForm.valor" type="number" step="0.01" min="0"
            inputmode="decimal" class="input text-lg font-semibold" placeholder="0,00" autofocus />
        </div>

        <!-- Descrição -->
        <div>
          <label class="label">Descrição</label>
          <input v-model="quickForm.descricao" class="input" placeholder="Ex: Supermercado" />
        </div>

        <!-- Forma de pagamento — chips -->
        <div>
          <label class="label">Forma de Pagamento</label>
          <div class="flex flex-wrap gap-2">
            <button v-for="f in formasPag" :key="f.value" type="button"
              @click="quickForm.formaPagamento = f.value"
              :class="['px-3 py-1.5 rounded-full text-xs font-medium border transition-colors',
                quickForm.formaPagamento === f.value
                  ? 'bg-blue-600 text-white border-blue-600'
                  : 'bg-white text-gray-600 border-gray-200 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600']">
              {{ f.label }}
            </button>
          </div>
        </div>

        <!-- Conta -->
        <div>
          <label class="label">Conta</label>
          <select v-model.number="quickForm.contaId" class="input">
            <option v-for="c in contasStore.contas" :key="c.id" :value="c.id">{{ c.nome }}</option>
          </select>
        </div>

        <!-- Categoria -->
        <div>
          <label class="label">Categoria</label>
          <select v-model.number="quickForm.categoriaId" class="input">
            <option v-for="c in categoriasStore.categorias" :key="c.id" :value="c.id">{{ c.nome }}</option>
          </select>
        </div>

        <!-- Data -->
        <div>
          <label class="label">Data</label>
          <input v-model="quickForm.data" type="date" class="input" />
        </div>

        <div v-if="erro" class="text-red-600 text-sm">{{ erro }}</div>

        <div class="flex gap-3 pt-1">
          <button type="button" class="btn-secondary flex-1 justify-center" @click="fabOpen = false">Cancelar</button>
          <button type="submit" class="btn-primary flex-1 justify-center" :disabled="salvando">
            {{ salvando ? 'Salvando...' : 'Salvar' }}
          </button>
        </div>
      </form>
    </AppModal>

    <AppToast ref="toast" />
  </div>
</template>
