import { mockGetTickets, mockCreateTicket, mockState } from './mockTickets.js'

export const apiConfig = { useMock: true }

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

function makeHttpError(status, data) {
    const err = new Error(`HTTP ${status}`)
    err.status = status
    err.data = data
    return err
}

export async function getTickets() {
    if (apiConfig.useMock) {
        const res = await mockGetTickets()
        if (!res.ok) throw makeHttpError(res.status, res.data)
        return res.data
    }

    let response
    try {
        response = await fetch(`${baseUrl}/api/tickets`)
    } catch (e) {
        const err = new Error('Нет связи с сервером')
        err.isNetworkError = true
        throw err
    }

    if (!response.ok) {
        let data = null
        try { data = await response.json() } catch (e) { /* ignore */ }
        throw makeHttpError(response.status, data)
    }
    return response.json()
}

export async function createTicket(body) {
    if (apiConfig.useMock) {
        const res = await mockCreateTicket(body)
        if (!res.ok) throw makeHttpError(res.status, res.data)
        return res.data
    }

    let response
    try {
        response = await fetch(`${baseUrl}/api/tickets`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(body)
        })
    } catch (e) {
        const err = new Error('Нет связи с сервером')
        err.isNetworkError = true
        throw err
    }

    if (!response.ok) {
        let data = null
        try { data = await response.json() } catch (e) { /* ignore */ }
        throw makeHttpError(response.status, data)
    }
    return response.json()
}

export { mockState }