<script setup>
import { ref } from 'vue'

const screen = ref('list') // 'list' | 'new' | 'login'

const items = ref([
  { id: 1, number: 'CF-2026-0101', title: 'Повреждение кабеля в цехе №2', siteId: 3, status: 'New' },
  { id: 2, number: 'CF-2026-0102', title: 'Обрыв линии на складе', siteId: 1, status: 'InProgress' }
])

const createNotice = ref('')
const loginNotice = ref('')

function handleCreateDemo() {
  createNotice.value = 'Демо-режим ЛР3: форма работает, сохранение появится позже.'
}

function handleLoginDemo() {
  loginNotice.value = 'Демо-режим ЛР3: вход будет подключён к API позже.'
}

function switchScreen(target) {
  screen.value = target
  createNotice.value = ''
  loginNotice.value = ''
}
</script>

<template>
  <div class="app-shell">
    <header class="topbar">
      <div class="brand">
        <div class="brand-mark" aria-hidden="true">⚡</div>
        <div>
          <h1>Заявки на повреждение кабеля</h1>
          <p class="subtitle">ООО «Лойд Фиш» · Диспетчерская сетей</p>
        </div>
      </div>

      <nav class="tabs" aria-label="Разделы">
        <button
          type="button"
          class="tab"
          :class="{ active: screen === 'list' }"
          @click="switchScreen('list')"
        >
          Список
        </button>
        <button
          type="button"
          class="tab"
          :class="{ active: screen === 'new' }"
          @click="switchScreen('new')"
        >
          Создать
        </button>
        <button
          type="button"
          class="tab"
          :class="{ active: screen === 'login' }"
          @click="switchScreen('login')"
        >
          Вход
        </button>
      </nav>
    </header>

    <main v-if="screen === 'list'" class="content">
      <div class="section-head">
        <div>
          <h2>Список заявок</h2>
          <p class="hint">Всего записей: {{ items.length }}</p>
        </div>
      </div>

      <div class="card table-wrap">
        <table>
          <thead>
            <tr>
              <th>Номер</th>
              <th>Тема</th>
              <th>Участок (siteId)</th>
              <th>Статус</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in items" :key="item.id">
              <td class="mono">{{ item.number }}</td>
              <td>{{ item.title }}</td>
              <td>
                <span class="site-badge">#{{ item.siteId }}</span>
              </td>
              <td>
                <span class="status-badge" :class="'status-' + item.status.toLowerCase()">
                  {{ item.status }}
                </span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </main>

    <main v-else-if="screen === 'new'" class="content">
      <div class="section-head">
        <div>
          <h2>Создать заявку</h2>
          <p class="hint">Заполните поля — на ЛР3 данные пока не отправляются на сервер.</p>
        </div>
      </div>

      <div class="card form-card">
        <form @submit.prevent="handleCreateDemo">
          <div class="field">
            <label for="title">Тема <span class="range">(5–80 символов)</span></label>
            <input
              id="title"
              name="title"
              type="text"
              placeholder="Например: повреждение кабеля в цехе №2"
              autofocus
            >
          </div>

          <div class="field">
            <label for="siteId">Номер участка (справочник)</label>
            <input
              id="siteId"
              name="siteId"
              type="number"
              min="1"
              placeholder="Например: 3"
            >
          </div>

          <div class="field">
            <label for="description">Описание <span class="range">(10–500 символов)</span></label>
            <textarea
              id="description"
              name="description"
              rows="4"
              placeholder="Что произошло и какие последствия"
            ></textarea>
          </div>

          <div class="actions">
            <button type="submit" class="btn-primary">Создать</button>
          </div>

          <p v-if="createNotice" class="notice">{{ createNotice }}</p>
        </form>
      </div>
    </main>

    <main v-else class="content">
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
  </div>
</template>

<style scoped>
:global(body) {
  margin: 0;
  background: #f1f5f9;
  color: #0f172a;
  font-family: system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif;
}

.app-shell {
  min-height: 100vh;
  padding: 24px;
  box-sizing: border-box;
}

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

.brand {
  display: flex;
  align-items: center;
  gap: 12px;
}

.brand-mark {
  width: 40px;
  height: 40px;
  border-radius: 10px;
  background: #dbeafe;
  color: #1d4ed8;
  display: grid;
  place-items: center;
  font-size: 20px;
}

h1 {
  margin: 0;
  font-size: 1.25rem;
  line-height: 1.2;
}

.subtitle {
  margin: 2px 0 0;
  color: #64748b;
  font-size: 0.85rem;
}

.tabs {
  display: flex;
  gap: 8px;
}

.tab {
  border: 1px solid #cbd5e1;
  background: #f8fafc;
  color: #334155;
  padding: 8px 16px;
  border-radius: 999px;
  font: inherit;
  font-size: 0.9rem;
  cursor: pointer;
  transition: background 0.15s, border-color 0.15s, color 0.15s;
}

.tab:hover {
  background: #e2e8f0;
}

.tab.active {
  background: #2563eb;
  border-color: #2563eb;
  color: #ffffff;
}

.content {
  max-width: 960px;
  margin: 0 auto;
}

.section-head {
  display: flex;
  justify-content: space-between;
  align-items: flex-end;
  margin-bottom: 12px;
}

h2 {
  margin: 0;
  font-size: 1.1rem;
}

.hint {
  margin: 4px 0 0;
  color: #64748b;
  font-size: 0.85rem;
}

.card {
  background: #ffffff;
  border: 1px solid #e2e8f0;
  border-radius: 14px;
  box-shadow: 0 4px 16px rgba(15, 23, 42, 0.05);
}

.table-wrap {
  overflow-x: auto;
}

table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.95rem;
}

th,
td {
  padding: 12px 16px;
  text-align: left;
  border-bottom: 1px solid #e2e8f0;
}

thead th {
  background: #f8fafc;
  color: #475569;
  font-weight: 600;
  font-size: 0.8rem;
  text-transform: uppercase;
  letter-spacing: 0.03em;
}

tbody tr:last-child td {
  border-bottom: none;
}

tbody tr:hover {
  background: #f8fafc;
}

.mono {
  font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
  font-size: 0.85rem;
  color: #334155;
}

.site-badge {
  display: inline-block;
  padding: 2px 8px;
  border-radius: 6px;
  background: #f1f5f9;
  color: #475569;
  font-size: 0.85rem;
}

.status-badge {
  display: inline-block;
  padding: 3px 10px;
  border-radius: 999px;
  font-size: 0.78rem;
  font-weight: 600;
}

.status-new {
  background: #dbeafe;
  color: #1d4ed8;
}

.status-inprogress {
  background: #fef3c7;
  color: #b45309;
}

.status-closed {
  background: #dcfce7;
  color: #15803d;
}

.status-cancelled {
  background: #fee2e2;
  color: #b91c1c;
}

.form-card {
  padding: 20px;
  max-width: 520px;
}

form {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.field {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

label {
  font-size: 0.9rem;
  font-weight: 600;
  color: #334155;
}

.range {
  font-weight: 400;
  color: #64748b;
  font-size: 0.8rem;
}

input,
textarea {
  width: 100%;
  box-sizing: border-box;
  padding: 10px 12px;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  font: inherit;
  font-size: 0.95rem;
  background: #ffffff;
  color: #0f172a;
}

input:focus,
textarea:focus {
  outline: 2px solid #93c5fd;
  border-color: #3b82f6;
}

textarea {
  resize: vertical;
}

.actions {
  display: flex;
  gap: 8px;
}

.btn-primary {
  border: none;
  background: #2563eb;
  color: #ffffff;
  padding: 10px 18px;
  border-radius: 8px;
  font: inherit;
  font-size: 0.95rem;
  font-weight: 600;
  cursor: pointer;
}

.btn-primary:hover {
  background: #1d4ed8;
}

.notice {
  margin: 0;
  padding: 10px 12px;
  background: #eff6ff;
  border: 1px solid #bfdbfe;
  color: #1e40af;
  border-radius: 8px;
  font-size: 0.85rem;
}
</style>