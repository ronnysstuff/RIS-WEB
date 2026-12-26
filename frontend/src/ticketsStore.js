import { ref } from 'vue'

export const items = ref([
    { id: 1, number: 'CF-2026-0101', title: 'Повреждение кабеля в цехе №2', siteId: 3, status: 'New' },
    { id: 2, number: 'CF-2026-0102', title: 'Обрыв линии на складе', siteId: 1, status: 'InProgress' }
])