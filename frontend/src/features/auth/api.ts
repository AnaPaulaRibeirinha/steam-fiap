import { request } from '../../services/api'
import type { Login, Registration } from './schemas'

export type User = {
  id: string
  name: string
  email: string
  role: 'User' | 'Administrator'
  isActive: boolean
}

export type Session = { accessToken: string; expiresAt: string; user: User }

function post<T>(path: string, body: object) {
  return request<T>(path, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
}

export const login = (data: Login) => post<Session>('/auth/login', data)
export const register = ({ name, email, password }: Registration) =>
  post<User>('/auth/register', { name, email, password })
export const me = (token: string) => request<User>('/auth/me', {
  headers: { Authorization: 'Bearer ' + token },
})
