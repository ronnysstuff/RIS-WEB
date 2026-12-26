<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/tickets.js'

const router = useRouter()
const loginValue = ref('')
const passwordValue = ref('')
const error = ref('')
const isLoading = ref(false)

async function handleLogin() {
  isLoading.value = true
  error.value = ''
  try {
    await login(loginValue.value, passwordValue.value)
    router.push('/')
  } catch (e) {
    if (e.status === 401) error.value = 'Неверный логин или пароль'
    else error.value = 'Ошибка входа'
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <main class="content">
    <div class="section-head">
      <div>
        <h2>Вход в систему</h2>
        <p class="hint">Учебные учётки: dispatcher_ivanova / electrician_petrov, пароль Passw0rd!</p>
      </div>
    </div>

    <div class="card form-card">
      <form @submit.prevent="handleLogin">
        <div class="field">
          <label for="login">Логин</label>
          <input id="login" v-model="loginValue" type="text" autofocus placeholder="Введите логин">
        </div>
        <div class="field">
          <label for="password">Пароль</label>
          <input id="password" v-model="passwordValue" type="password" placeholder="Введите пароль">
        </div>
        <div class="actions">
          <button type="submit" class="btn-primary" :disabled="isLoading">
            {{ isLoading ? 'Входим…' : 'Войти' }}
          </button>
        </div>
        <p v-if="error" class="server-error">{{ error }}</p>
      </form>
    </div>
  </main>
</template>

<style scoped>
.server-error {
  margin: 0;
  padding: 10px 12px;
  background: #fee2e2;
  border: 1px solid #fecaca;
  color: #b91c1c;
  border-radius: 8px;
  font-size: 0.9rem;
}
</style>