import { apiRequest } from './client.js'

// Alle API-functies voor projecten. signal = om een verzoek te kunnen annuleren (AbortController).
export const getProjects = (signal) => apiRequest('/projects', { signal })
export const getProject = (id, signal) => apiRequest(`/projects/${id}`, { signal })
export const createProject = (data) => apiRequest('/projects', { method: 'POST', body: data })
export const updateProject = (id, data) => apiRequest(`/projects/${id}`, { method: 'PUT', body: data })
export const deleteProject = (id) => apiRequest(`/projects/${id}`, { method: 'DELETE' })
