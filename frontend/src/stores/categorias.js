import { defineStore } from 'pinia'
import { ref } from 'vue'
import api from '../services/api'

export const useCategoriasStore = defineStore('categorias', () => {
  const categorias = ref([])
  const carregando = ref(false)

  async function carregar() {
    carregando.value = true
    try {
      const { data } = await api.get('/categorias')
      categorias.value = data.data
    } finally { carregando.value = false }
  }

  async function criar(payload) {
    const { data } = await api.post('/categorias', payload)
    categorias.value.push(data.data)
    return data.data
  }

  async function atualizar(id, payload) {
    const { data } = await api.put(`/categorias/${id}`, payload)
    const idx = categorias.value.findIndex(c => c.id === id)
    if (idx !== -1) categorias.value[idx] = data.data
    return data.data
  }

  async function excluir(id) {
    await api.delete(`/categorias/${id}`)
    categorias.value = categorias.value.filter(c => c.id !== id)
  }

  return { categorias, carregando, carregar, criar, atualizar, excluir }
})
