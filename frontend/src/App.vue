<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <div class="app-shell">
    <AppHeader />
    <router-view />
  </div>
</template>

<style>
body {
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