<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket, apiConfig, mockState } from '../api/tickets.js'
import { addTicket } from '../ticketsStore.js'

const router = useRouter()

const form = ref({
  title: '',
  siteId: '',
  description: ''
})

const errors = ref({ title: '', siteId: '', description: '' })
const serverError = ref('')
const isSubmitting = ref(false)

const demoForceError = ref(0)

function applyDemoError() {
  mockState.forceError = Number(demoForceError.value)
}

async function onCreate() {
  if (isSubmitting.value) return

  errors.value = { title: '', siteId: '', description: '' }
  serverError.value = ''

  let isValid = true

  const title = form.value.title.trim()
  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    isValid = false
  }

  const siteId = form.value.siteId
  if (!Number.isInteger(siteId) || siteId <= 0) {
    errors.value.siteId = 'Укажите целое число больше 0'
    isValid = false
  }

  const description = form.value.description.trim()
  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    isValid = false
  }

  if (!isValid) return

  isSubmitting.value = true
  try {
    const created = await createTicket({ title, siteId, description })
    addTicket(created)
    form.value = { title: '', siteId: '', description: '' }
    router.push('/')
  } catch (err) {
    if (err.status === 400) {
      serverError.value = 'Проверьте поля'
    } else if (err.status === 500) {
      serverError.value = 'Сервер не смог обработать запрос'
    } else {
      serverError.value = 'Нет связи с сервером'
    }
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main class="content">
    <div class="section-head">
      <div>
        <h2>Создать заявку</h2>
        <p class="hint">Заполните поля — запись отправится через API-модуль (mock).</p>
      </div>
    </div>

    <div class="card form-card">
      <form @submit.prevent="onCreate">
        <div class="field">
          <label for="title">Тема <span class="range">(5–80 символов)</span></label>
          <input
            id="title"
            name="title"
            type="text"
            v-model="form.title"
            placeholder="Например: повреждение кабеля в цехе №2"
            autofocus
          >
          <p v-if="errors.title" class="field-error">{{ errors.title }}</p>
        </div>

        <div class="field">
          <label for="siteId">Номер участка (справочник)</label>
          <input
            id="siteId"
            name="siteId"
            type="number"
            min="1"
            v-model.number="form.siteId"
            placeholder="Например: 3"
          >
          <p v-if="errors.siteId" class="field-error">{{ errors.siteId }}</p>
        </div>

        <div class="field">
          <label for="description">Описание <span class="range">(10–500 символов)</span></label>
          <textarea
            id="description"
            name="description"
            rows="4"
            v-model="form.description"
            placeholder="Что произошло и какие последствия"
          ></textarea>
          <p v-if="errors.description" class="field-error">{{ errors.description }}</p>
        </div>

        <div class="actions">
          <button type="submit" class="btn-primary" :disabled="isSubmitting">
            {{ isSubmitting ? 'Создаём…' : 'Создать' }}
          </button>
        </div>

        <p v-if="serverError" class="server-error">{{ serverError }}</p>

        <details class="demo-box">
          <summary>Демо-режим ошибок (для защиты)</summary>
          <div class="demo-controls">
            <label for="demoError">Симулировать отказ mock:</label>
            <select id="demoError" v-model="demoForceError" @change="applyDemoError">
              <option :value="0">Нет (обычный режим)</option>
              <option :value="400">400 — ошибка полей</option>
              <option :value="500">500 — ошибка сервера</option>
            </select>

            <label class="checkbox-label">
              <input type="checkbox" v-model="apiConfig.useMock" @change="applyDemoError">
              Использовать mock (снимите галочку для проверки «нет связи»)
            </label>
          </div>
        </details>
      </form>
    </div>
  </main>
</template>

<style scoped>
.field-error {
  margin: 0;
  color: #b91c1c;
  font-size: 0.82rem;
}
.server-error {
  margin: 0;
  padding: 10px 12px;
  background: #fee2e2;
  border: 1px solid #fecaca;
  color: #b91c1c;
  border-radius: 8px;
  font-size: 0.9rem;
}
.btn-primary:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
.demo-box {
  margin-top: 8px;
  font-size: 0.85rem;
  color: #475569;
  border-top: 1px dashed #cbd5e1;
  padding-top: 10px;
}
.demo-box summary {
  cursor: pointer;
  font-weight: 600;
}
.demo-controls {
  display: flex;
  flex-direction: column;
  gap: 8px;
  margin-top: 8px;
}
.demo-controls select {
  padding: 6px 8px;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  font: inherit;
}
.checkbox-label {
  display: flex;
  align-items: center;
  gap: 6px;
  font-weight: 400;
}
</style>