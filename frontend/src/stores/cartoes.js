import { defineStore } from 'pinia'
import { ref } from 'vue'
import api from '../services/api'

export const useCartoesStore = defineStore('cartoes', () => {
  const cartoes = ref([])
  const carregando = ref(false)

  async function carregar() {
    carregando.value = true
    try {
      const { data } = await api.get('/cartoes')
      cartoes.value = data.data
    } finally { carregando.value = false }
  }

  async function criar(payload) {
    const { data } = await api.post('/cartoes', payload)
    cartoes.value.push(data.data)
    return data.data
  }

  async function atualizar(id, payload) {
    const { data } = await api.put(`/cartoes/${id}`, payload)
    const idx = cartoes.value.findIndex(c => c.id === id)
    if (idx !== -1) cartoes.value[idx] = data.data
    return data.data
  }

  async function excluir(id) {
    await api.delete(`/cartoes/${id}`)
    cartoes.value = cartoes.value.filter(c => c.id !== id)
  }

  async function obterFaturaAtual(cartaoId) {
    const { data } = await api.get(`/cartoes/${cartaoId}/fatura-atual`)
    return data.data
  }

  async function listarFaturas(cartaoId) {
    const { data } = await api.get(`/cartoes/${cartaoId}/faturas`)
    return data.data
  }

  async function adicionarLancamento(payload) {
    await api.post('/cartoes/lancamento', payload)
  }

  async function pagarFatura(payload) {
    await api.post('/cartoes/pagar-fatura', payload)
  }

  return { cartoes, carregando, carregar, criar, atualizar, excluir, obterFaturaAtual, listarFaturas, adicionarLancamento, pagarFatura }
})
