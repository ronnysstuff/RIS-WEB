export const apiConfig = { useMock: import.meta.env.VITE_USE_MOCK === 'true' }

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

function authHeaders() {
    const token = localStorage.getItem('token')
    return token ? { Authorization: `Bearer ${token}` } : {}
}

function makeHttpError(status, data) {
    const err = new Error(`HTTP ${status}`)
    err.status = status
    err.data = data
    return err
}

export function getCurrentUser() {
    try {
        return JSON.parse(localStorage.getItem('user') || 'null')
    } catch {
        return null
    }
}

export function logout() {
    localStorage.removeItem('token')
    localStorage.removeItem('user')
    window.dispatchEvent(new Event('auth-changed'))
}

export async function login(loginValue, passwordValue) {
    const response = await fetch(`${baseUrl}/api/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ login: loginValue, password: passwordValue })
    })
    if (!response.ok) throw makeHttpError(response.status, null)
    const data = await response.json()
    localStorage.setItem('token', data.token)
    localStorage.setItem('user', JSON.stringify(data.user))
    window.dispatchEvent(new Event('auth-changed'))
    return data
}

export async function getTickets() {
    const response = await fetch(`${baseUrl}/api/tickets`, { headers: { ...authHeaders() } })
    if (!response.ok) throw makeHttpError(response.status, null)
    return response.json()
}

export async function createTicket(body) {
    const response = await fetch(`${baseUrl}/api/tickets`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', ...authHeaders() },
        body: JSON.stringify(body)
    })
    if (!response.ok) throw makeHttpError(response.status, null)
    return response.json()
}

export async function getUsers() {
    const response = await fetch(`${baseUrl}/api/users`, { headers: { ...authHeaders() } })
    if (!response.ok) throw makeHttpError(response.status, null)
    return response.json()
}

export async function assignTicket(id, assigneeUserId) {
    const response = await fetch(`${baseUrl}/api/tickets/${id}/assignee`, {
        method: 'PATCH',
        headers: { 'Content-Type': 'application/json', ...authHeaders() },
        body: JSON.stringify({ assigneeUserId })
    })
    if (!response.ok) throw makeHttpError(response.status, null)
    return response.json()
}

export async function changeStatus(id, status) {
    const response = await fetch(`${baseUrl}/api/tickets/${id}/status`, {
        method: 'PATCH',
        headers: { 'Content-Type': 'application/json', ...authHeaders() },
        body: JSON.stringify({ status })
    })
    if (!response.ok) throw makeHttpError(response.status, null)
    return response.json()
}