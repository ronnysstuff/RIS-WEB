<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { getCurrentUser, logout } from '../api/tickets.js'

const router = useRouter()
const user = ref(getCurrentUser())

function refreshUser() {
  user.value = getCurrentUser()
}

function handleLogout() {
  logout()
  router.push('/login')
}

onMounted(() => window.addEventListener('auth-changed', refreshUser))
onUnmounted(() => window.removeEventListener('auth-changed', refreshUser))
</script>

<template>
  <header class="topbar">
    <div class="brand">
      <div class="brand-mark" aria-hidden="true">⚡</div>
      <div>
        <h1>Заявки на повреждение кабеля</h1>
        <p class="subtitle">ООО «Лойд Фиш» · Диспетчерская сетей</p>
      </div>
    </div>

    <div class="right-side">
      <nav class="tabs" aria-label="Разделы">
        <router-link class="tab" to="/">Список</router-link>
        <router-link class="tab" to="/new">Создать</router-link>
        <router-link class="tab" to="/login">Вход</router-link>
      </nav>

      <div v-if="user" class="user-box">
        <span class="user-name">{{ user.login }} ({{ user.role }})</span>
        <button type="button" class="logout-btn" @click="handleLogout">Выйти</button>
      </div>
    </div>
  </header>
</template>

<style scoped>
.topbar {
  max-width: 960px;
  margin: 0 auto 24px;
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  background: #ffffff;
  border: 1px solid #e2e8f0;
  border-radius: 16px;
  padding: 16px 20px;
  box-shadow: 0 4px 16px rgba(15, 23, 42, 0.06);
}
.brand { display: flex; align-items: center; gap: 12px; }
.brand-mark { width: 40px; height: 40px; border-radius: 10px; background: #dbeafe; color: #1d4ed8; display: grid; place-items: center; font-size: 20px; }
h1 { margin: 0; font-size: 1.25rem; line-height: 1.2; }
.subtitle { margin: 2px 0 0; color: #64748b; font-size: 0.85rem; }
.right-side { display: flex; flex-wrap: wrap; align-items: center; gap: 12px; }
.tabs { display: flex; gap: 8px; }
.tab { border: 1px solid #cbd5e1; background: #f8fafc; color: #334155; padding: 8px 16px; border-radius: 999px; font-size: 0.9rem; text-decoration: none; transition: background 0.15s, border-color 0.15s, color 0.15s; }
.tab:hover { background: #e2e8f0; }
.tab.router-link-active { background: #2563eb; border-color: #2563eb; color: #ffffff; }
.user-box { display: flex; align-items: center; gap: 8px; padding-left: 8px; border-left: 1px solid #e2e8f0; }
.user-name { font-size: 0.85rem; color: #334155; }
.logout-btn { border: 1px solid #cbd5e1; background: #ffffff; color: #b91c1c; padding: 6px 12px; border-radius: 8px; font: inherit; font-size: 0.85rem; cursor: pointer; }
.logout-btn:hover { background: #fee2e2; }
</style>