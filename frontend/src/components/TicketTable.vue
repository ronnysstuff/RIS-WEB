<script setup>
import { ref, onMounted } from 'vue'
import { getUsers, assignTicket, changeStatus, getCurrentUser } from '../api/tickets.js'

const props = defineProps({
  items: { type: Array, required: true }
})

const emit = defineEmits(['updated'])

const currentUser = ref(getCurrentUser())
const electricians = ref([])
const selectedAssignee = ref({})
const actionError = ref('')

onMounted(async () => {
  if (currentUser.value?.role === 'Диспетчер') {
    try {
      const users = await getUsers()
      electricians.value = users.filter(u => u.role === 'Электромонтёр')
    } catch (e) {
      actionError.value = 'Не удалось загрузить исполнителей'
    }
  }
})

async function onAssign(ticketId) {
  const assigneeUserId = selectedAssignee.value[ticketId]
  if (!assigneeUserId) return
  actionError.value = ''
  try {
    await assignTicket(ticketId, Number(assigneeUserId))
    emit('updated')
  } catch (e) {
    actionError.value = 'Ошибка назначения'
  }
}

async function onInProgress(ticketId) {
  actionError.value = ''
  try {
    await changeStatus(ticketId, 'InProgress')
    emit('updated')
  } catch (e) {
    actionError.value = 'Ошибка смены статуса'
  }
}
</script>

<template>
  <div class="card table-wrap">
    <table>
      <thead>
        <tr>
          <th>Номер</th>
          <th>Тема</th>
          <th>Описание</th>
          <th>Участок</th>
          <th>Статус</th>
          <th>Исполнитель</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td class="mono">{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <td>{{ item.description }}</td>
          <td>#{{ item.siteId }}</td>
          <td>
            <span class="status-badge" :class="'status-' + item.status.toLowerCase()">
              {{ item.status }}
            </span>
          </td>
          <td>{{ item.assigneeUserId ?? '—' }}</td>
          <td>
            <template v-if="currentUser?.role === 'Диспетчер' && item.status === 'New'">
              <select v-model="selectedAssignee[item.id]">
                <option value="">Выбрать</option>
                <option v-for="u in electricians" :key="u.id" :value="u.id">
                  {{ u.login }}
                </option>
              </select>
              <button type="button" class="btn-small" @click="onAssign(item.id)">Назначить</button>
            </template>

            <template v-else-if="currentUser?.role === 'Электромонтёр' && item.assigneeUserId === currentUser.id && item.status === 'New'">
              <button type="button" class="btn-small" @click="onInProgress(item.id)">В работу</button>
            </template>

            <span v-else>—</span>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-if="actionError" class="error-text">{{ actionError }}</p>
  </div>
</template>

<style scoped>
.table-wrap { overflow-x: auto; }
table { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
th, td { padding: 10px 12px; text-align: left; border-bottom: 1px solid #e2e8f0; }
thead th { background: #f8fafc; color: #475569; font-weight: 600; font-size: 0.78rem; text-transform: uppercase; }
.mono { font-family: ui-monospace, Menlo, monospace; font-size: 0.82rem; }
.status-badge { display: inline-block; padding: 3px 10px; border-radius: 999px; font-size: 0.78rem; font-weight: 600; }
.status-new { background: #dbeafe; color: #1d4ed8; }
.status-inprogress { background: #fef3c7; color: #b45309; }
.status-closed { background: #dcfce7; color: #15803d; }
.status-cancelled { background: #fee2e2; color: #b91c1c; }
.btn-small { padding: 4px 8px; font-size: 0.8rem; border: 1px solid #cbd5e1; background: #fff; border-radius: 6px; cursor: pointer; }
.error-text { color: #b91c1c; padding: 8px 12px; margin: 0; }
</style>