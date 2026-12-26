const delay = (ms) => new Promise((resolve) => setTimeout(resolve, ms))

let nextId = 3
let items = [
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
]

export const mockState = { forceError: 0 }

export async function mockGetTickets() {
    await delay(500)
    if (mockState.forceError === 500) {
        return { ok: false, status: 500, data: { message: 'Внутренняя ошибка сервера' } }
    }
    return { ok: true, status: 200, data: [...items] }
}

export async function mockCreateTicket(body) {
    await delay(500)

    if (mockState.forceError === 400) {
        return { ok: false, status: 400, data: { title: 'Слишком короткая тема' } }
    }
    if (mockState.forceError === 500) {
        return { ok: false, status: 500, data: { message: 'Внутренняя ошибка сервера' } }
    }

    const title = (body.title || '').trim()
    if (title.length < 5 || title.length > 80) {
        return { ok: false, status: 400, data: { title: 'Тема: от 5 до 80 символов' } }
    }
    if (!Number.isInteger(body.siteId) || body.siteId <= 0) {
        return { ok: false, status: 400, data: { siteId: 'Укажите целое число больше 0' } }
    }
    const description = (body.description || '').trim()
    if (description.length < 10 || description.length > 500) {
        return { ok: false, status: 400, data: { description: 'Описание: от 10 до 500 символов' } }
    }

    const id = nextId++
    const created = {
        id,
        number: `CF-2026-${String(1000 + id).padStart(4, '0')}`,
        title,
        siteId: body.siteId,
        description,
        status: 'New'
    }
    items.push(created)
    return { ok: true, status: 201, data: created }
}