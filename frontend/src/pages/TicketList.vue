<script setup>
import { items } from '../ticketsStore.js'
import TicketTable from '../components/TicketTable.vue'
</script>

<template>
  <main class="content">
    <div class="section-head">
      <div>
        <h2>Список заявок</h2>
        <p class="hint">Всего записей: {{ items.length }}</p>
      </div>
    </div>

    <TicketTable :items="items" />
  </main>
</template>