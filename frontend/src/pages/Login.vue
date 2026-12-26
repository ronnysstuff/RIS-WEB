<script setup>
import { ref } from 'vue'

const loginNotice = ref('')

function handleLoginDemo() {
  loginNotice.value = 'Демо-режим ЛР4: маршрут /login работает, настоящий вход появится позже.'
}
</script>

<template>
  <main class="content">
    <div class="section-head">
      <div>
        <h2>Вход в систему</h2>
        <p class="hint">Роли: диспетчер сетей и электромонтёр.</p>
      </div>
    </div>

    <div class="card form-card">
      <form @submit.prevent="handleLoginDemo">
        <div class="field">
          <label for="login">Логин</label>
          <input
            id="login"
            name="login"
            type="text"
            placeholder="Введите логин"
            autofocus
          >
        </div>

        <div class="field">
          <label for="password">Пароль</label>
          <input
            id="password"
            name="password"
            type="password"
            placeholder="Введите пароль"
          >
        </div>

        <div class="actions">
          <button type="submit" class="btn-primary">Войти</button>
        </div>

        <p v-if="loginNotice" class="notice">{{ loginNotice }}</p>
      </form>
    </div>
  </main>
</template>