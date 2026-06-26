import { defineStore } from 'pinia'
import { ref } from 'vue'
import api from '../services/api'

export const useTransacoesStore = defineStore('transacoes', () => {
  const transacoes = ref([])
  const total = ref(0)
  const totalPages = ref(1)
  const carregando = ref(false)

  async function carregar(filtros = {}) {
    carregando.value = true
    try {
      const { data } = await api.get('/transacoes', { params: filtros })
      transacoes.value = data.data.items
      total.value = data.data.total
      totalPages.value = data.data.totalPages
    } finally { carregando.value = false }
  }

  async function criar(payload) {
    const { data } = await api.post('/transacoes', payload)
    return data.data
  }

  async function atualizar(id, payload) {
    const { data } = await api.put(`/transacoes/${id}`, payload)
    return data.data
  }

  async function excluir(id) {
    await api.delete(`/transacoes/${id}`)
  }

  return { transacoes, total, totalPages, carregando, carregar, criar, atualizar, excluir }
})
