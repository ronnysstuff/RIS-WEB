<script setup>
import { ref, onMounted } from 'vue'
import { getTickets } from '../api/tickets.js'
import { items, setItems } from '../ticketsStore.js'
import TicketTable from '../components/TicketTable.vue'

const state = ref('loading') // loading | empty | data | error
const errorMessage = ref('')

async function loadTickets() {
  state.value = 'loading'
  errorMessage.value = ''
  try {
    const list = await getTickets()
    setItems(list)
    state.value = list.length > 0 ? 'data' : 'empty'
  } catch (err) {
    state.value = 'error'
    if (err.status === 401) errorMessage.value = 'Требуется вход — перейдите на /login'
    else if (err.status === 403) errorMessage.value = 'Нет доступа'
    else if (err.status === 400) errorMessage.value = 'Проверьте параметры запроса'
    else if (err.status === 500) errorMessage.value = 'Сервер не смог обработать запрос'
    else errorMessage.value = 'Нет связи с сервером'
  }
}

onMounted(loadTickets)
</script>

<template>
  <main class="content">
    <div class="section-head">
      <div>
        <h2>Список заявок</h2>
        <p class="hint" v-if="state === 'data'">Всего записей: {{ items.length }}</p>
      </div>
      <button type="button" class="btn-secondary" @click="loadTickets">Обновить</button>
    </div>

    <div v-if="state === 'loading'" class="card state-box">
      Загрузка…
    </div>

    <div v-else-if="state === 'empty'" class="card state-box">
      Записей пока нет
    </div>

    <div v-else-if="state === 'error'" class="card state-box state-error">
      <p>{{ errorMessage }}</p>
      <button type="button" class="btn-primary" @click="loadTickets">Повторить</button>
    </div>

    <TicketTable v-else :items="items" @updated="loadTickets" />
  </main>
</template>

<style scoped>
.btn-secondary {
  border: 1px solid #cbd5e1;
  background: #ffffff;
  color: #334155;
  padding: 8px 14px;
  border-radius: 8px;
  font: inherit;
  font-size: 0.9rem;
  cursor: pointer;
}
.btn-secondary:hover {
  background: #f8fafc;
}
.state-box {
  padding: 24px;
  text-align: center;
  color: #475569;
  font-size: 1rem;
}
.state-error {
  color: #b91c1c;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 12px;
}
</style>