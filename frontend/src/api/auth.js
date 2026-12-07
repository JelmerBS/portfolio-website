import { apiRequest } from './client.js'

// De Identity-routes uit opdracht 4 (AuthController).
export const register = (data) => apiRequest('/auth/register', { method: 'POST', body: data })
export const login = (data) => apiRequest('/auth/login', { method: 'POST', body: data })
export const logout = () => apiRequest('/auth/logout', { method: 'POST' })
// Wie ben ik? Geeft { email, roles } of 401 als je niet ingelogd bent.
export const getMe = () => apiRequest('/auth/me')
