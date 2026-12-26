<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { addItem } from '../ticketsStore.js'

const router = useRouter()

const form = ref({
  title: '',
  siteId: '',
  description: ''
})

const errors = ref({
  title: '',
  siteId: '',
  description: ''
})

function onCreate() {
  errors.value = { title: '', siteId: '', description: '' }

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

  if (!isValid) {
    return
  }

  addItem({ title, siteId, description })

  form.value = { title: '', siteId: '', description: '' }
  router.push('/')
}
</script>

<template>
  <main class="content">
    <div class="section-head">
      <div>
        <h2>Создать заявку</h2>
        <p class="hint">Заполните поля — запись сохранится в памяти браузера (до F5).</p>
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
          <button type="submit" class="btn-primary">Создать</button>
        </div>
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
</style>