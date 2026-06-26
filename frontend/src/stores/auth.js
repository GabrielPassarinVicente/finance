import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '../services/api'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('token'))
  const usuario = ref(JSON.parse(localStorage.getItem('usuario') || 'null'))

  const logado = computed(() => !!token.value)

  async function login(email, senha) {
    const { data } = await api.post('/auth/login', { email, senha })
    _salvarSessao(data.data)
    return data
  }

  async function cadastrar(nome, email, senha) {
    const { data } = await api.post('/auth/cadastro', { nome, email, senha })
    _salvarSessao(data.data)
    return data
  }

  function logout() {
    token.value = null
    usuario.value = null
    localStorage.removeItem('token')
    localStorage.removeItem('usuario')
  }

  function _salvarSessao(data) {
    token.value = data.token
    usuario.value = { nome: data.nome, email: data.email, id: data.usuarioId }
    localStorage.setItem('token', data.token)
    localStorage.setItem('usuario', JSON.stringify(usuario.value))
  }

  return { token, usuario, logado, login, cadastrar, logout }
})
