import { defineStore } from 'pinia'
import { ref } from 'vue'
import api from '../services/api'

export const useContasStore = defineStore('contas', () => {
  const contas = ref([])
  const carregando = ref(false)

  async function carregar() {
    carregando.value = true
    try {
      const { data } = await api.get('/contas')
      contas.value = data.data
    } finally { carregando.value = false }
  }

  async function criar(payload) {
    const { data } = await api.post('/contas', payload)
    contas.value.push(data.data)
    return data.data
  }

  async function atualizar(id, payload) {
    const { data } = await api.put(`/contas/${id}`, payload)
    const idx = contas.value.findIndex(c => c.id === id)
    if (idx !== -1) contas.value[idx] = data.data
    return data.data
  }

  async function excluir(id) {
    await api.delete(`/contas/${id}`)
    contas.value = contas.value.filter(c => c.id !== id)
  }

  return { contas, carregando, carregar, criar, atualizar, excluir }
})
