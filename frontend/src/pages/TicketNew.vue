<script setup>
import { ref } from 'vue'

const createNotice = ref('')

function handleCreateDemo() {
  createNotice.value = 'Демо-режим ЛР4: маршрут /new работает, сохранение на сервер появится позже.'
}
</script>

<template>
  <main class="content">
    <div class="section-head">
      <div>
        <h2>Создать заявку</h2>
        <p class="hint">Заполните поля — на ЛР4 данные пока не отправляются на сервер.</p>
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
</template>