<script setup>
import { ref, onMounted, computed, inject } from 'vue'
import { useCategoriasStore } from '../stores/categorias'
import AppModal from '../components/AppModal.vue'

const toast = inject('toast')
const store = useCategoriasStore()
const modal = ref(false)
const editando = ref(null)
const confirmando = ref(null)
const salvando = ref(false)
const erro = ref('')

const form = ref({ nome: '', tipo: 1, cor: '#6366f1', icone: 'tag' })

const despesas = computed(() => store.categorias.filter(c => c.tipo === 1))
const receitas = computed(() => store.categorias.filter(c => c.tipo === 0))

onMounted(() => store.carregar())

function abrirNovo() {
  editando.value = null
  form.value = { nome: '', tipo: 1, cor: '#6366f1', icone: 'tag' }
  erro.value = ''
  modal.value = true
}

function abrirEditar(c) {
  editando.value = c
  form.value = { nome: c.nome, tipo: c.tipo, cor: c.cor, icone: c.icone }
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
    toast?.value?.show(editando.value ? 'Categoria atualizada.' : 'Categoria criada.')
  } catch (e) { erro.value = e.response?.data?.message || 'Erro.' } finally { salvando.value = false }
}

async function excluir(id) {
  try {
    await store.excluir(id)
    toast?.value?.show('Categoria excluída.')
  } catch (e) { alert(e.response?.data?.message || 'Erro.') }
  confirmando.value = null
}
</script>

<template>
  <div class="p-4 md:p-6 space-y-6">
    <div class="flex items-center justify-between">
      <h1 class="text-xl md:text-2xl font-bold text-gray-900 dark:text-white">Categorias</h1>
      <button class="btn-primary" @click="abrirNovo">+ Nova Categoria</button>
    </div>

    <div v-if="store.carregando" class="text-center py-12 text-gray-400">Carregando...</div>

    <template v-else>
      <div>
        <h2 class="text-lg font-semibold text-gray-700 dark:text-gray-300 mb-3">🔻 Despesas</h2>
        <div class="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-5 gap-3">
          <div v-for="cat in despesas" :key="cat.id"
            class="card flex flex-col items-center gap-2 text-center p-4 cursor-pointer hover:shadow-md transition-shadow"
            @click="abrirEditar(cat)">
            <div class="w-10 h-10 rounded-full flex items-center justify-center text-white text-lg"
              :style="{ backgroundColor: cat.cor }">
              🏷️
            </div>
            <p class="text-sm font-medium text-gray-800 dark:text-white">{{ cat.nome }}</p>
            <span v-if="cat.padrao" class="text-xs text-gray-400">padrão</span>
            <button v-if="!cat.padrao" @click.stop="confirmando = cat.id"
              class="text-xs text-red-500 hover:text-red-700">excluir</button>
          </div>
        </div>
      </div>

      <div>
        <h2 class="text-lg font-semibold text-gray-700 dark:text-gray-300 mb-3">🔺 Receitas</h2>
        <div class="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-5 gap-3">
          <div v-for="cat in receitas" :key="cat.id"
            class="card flex flex-col items-center gap-2 text-center p-4 cursor-pointer hover:shadow-md transition-shadow"
            @click="abrirEditar(cat)">
            <div class="w-10 h-10 rounded-full flex items-center justify-center text-white text-lg"
              :style="{ backgroundColor: cat.cor }">
              💰
            </div>
            <p class="text-sm font-medium text-gray-800 dark:text-white">{{ cat.nome }}</p>
            <span v-if="cat.padrao" class="text-xs text-gray-400">padrão</span>
            <button v-if="!cat.padrao" @click.stop="confirmando = cat.id"
              class="text-xs text-red-500 hover:text-red-700">excluir</button>
          </div>
        </div>
      </div>
    </template>

    <AppModal :show="modal" :title="editando ? 'Editar Categoria' : 'Nova Categoria'" @close="modal = false">
      <form @submit.prevent="salvar" class="space-y-4">
        <div>
          <label class="label">Nome</label>
          <input v-model="form.nome" class="input" placeholder="Ex: Academia" required />
        </div>
        <div>
          <label class="label">Tipo</label>
          <select v-model.number="form.tipo" class="input">
            <option :value="0">Receita</option>
            <option :value="1">Despesa</option>
          </select>
        </div>
        <div>
          <label class="label">Cor</label>
          <div class="flex items-center gap-3">
            <input v-model="form.cor" type="color" class="h-10 w-16 rounded cursor-pointer" />
            <span class="text-sm text-gray-500">{{ form.cor }}</span>
          </div>
        </div>
        <div>
          <label class="label">Ícone (nome)</label>
          <input v-model="form.icone" class="input" placeholder="tag" />
        </div>
        <div v-if="erro" class="text-red-600 text-sm">{{ erro }}</div>
        <div class="flex gap-3 justify-end">
          <button type="button" class="btn-secondary" @click="modal = false">Cancelar</button>
          <button type="submit" class="btn-primary" :disabled="salvando">Salvar</button>
        </div>
      </form>
    </AppModal>

    <AppModal :show="!!confirmando" title="Confirmar exclusão" @close="confirmando = null">
      <p class="mb-4 text-gray-700 dark:text-gray-300">Deseja excluir esta categoria?</p>
      <div class="flex gap-3 justify-end">
        <button class="btn-secondary" @click="confirmando = null">Cancelar</button>
        <button class="btn-danger" @click="excluir(confirmando)">Excluir</button>
      </div>
    </AppModal>
  </div>
</template>
