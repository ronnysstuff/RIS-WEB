import { ref } from 'vue'

export const items = ref([
    {
        id: 1,
        number: 'CF-2026-0101',
        title: 'Повреждение кабеля в цехе №2',
        siteId: 3,
        description: 'Обрыв линии, нет питания на складе',
        status: 'New'
    },
    {
        id: 2,
        number: 'CF-2026-0102',
        title: 'Обрыв линии на складе',
        siteId: 1,
        description: 'Проверить кабельный ввод у ворот',
        status: 'InProgress'
    }
])

let nextId = 3

export function addItem({ title, siteId, description }) {
    const newItem = {
        id: nextId,
        number: `TMP-${nextId}`,
        title,
        siteId,
        description,
        status: 'New'
    }
    nextId += 1
    items.value.push(newItem)
    return newItem
}