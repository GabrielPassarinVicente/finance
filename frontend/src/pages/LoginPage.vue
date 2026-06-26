<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const auth = useAuthStore()
const email = ref('')
const senha = ref('')
const erro = ref('')
const carregando = ref(false)

async function entrar() {
  erro.value = ''
  if (!email.value || !senha.value) { erro.value = 'Preencha todos os campos.'; return }
  carregando.value = true
  try {
    await auth.login(email.value, senha.value)
    router.push('/')
  } catch (e) {
    erro.value = e.response?.data?.message || 'Erro ao fazer login.'
  } finally { carregando.value = false }
}
</script>

<template>
  <div class="min-h-screen bg-gradient-to-br from-indigo-50 to-purple-50 dark:from-gray-900 dark:to-gray-800 flex items-center justify-center p-4">
    <div class="w-full max-w-sm">
      <div class="text-center mb-8">
        <h1 class="text-3xl font-bold text-indigo-600 dark:text-indigo-400">💰 FinanceFlow</h1>
        <p class="text-gray-500 dark:text-gray-400 mt-2">Controle financeiro inteligente</p>
      </div>
      <div class="card">
        <h2 class="text-xl font-semibold text-gray-900 dark:text-white mb-6">Entrar na conta</h2>
        <form @submit.prevent="entrar" class="space-y-4">
          <div>
            <label class="label">E-mail</label>
            <input v-model="email" type="email" class="input" placeholder="seu@email.com" required />
          </div>
          <div>
            <label class="label">Senha</label>
            <input v-model="senha" type="password" class="input" placeholder="••••••••" required />
          </div>
          <div v-if="erro" class="p-3 bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800 rounded-lg text-red-700 dark:text-red-400 text-sm">
            {{ erro }}
          </div>
          <button type="submit" class="btn-primary w-full justify-center" :disabled="carregando">
            {{ carregando ? 'Entrando...' : 'Entrar' }}
          </button>
        </form>
        <p class="text-center text-sm text-gray-500 dark:text-gray-400 mt-4">
          Não tem conta?
          <RouterLink to="/cadastro" class="text-indigo-600 dark:text-indigo-400 font-medium hover:underline">Cadastre-se</RouterLink>
        </p>
      </div>
    </div>
  </div>
</template>
