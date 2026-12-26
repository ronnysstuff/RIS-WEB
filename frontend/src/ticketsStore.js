import { ref } from 'vue'

export const items = ref([])

export function setItems(list) {
    items.value = list
}

export function addTicket(ticket) {
    items.value.push(ticket)
}