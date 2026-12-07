import { apiRequest } from './client.js'

// Alle API-functies voor blogposts.
export const getBlogposts = (signal) => apiRequest('/blogposts', { signal })
export const getBlogpost = (id, signal) => apiRequest(`/blogposts/${id}`, { signal })
export const createBlogpost = (data) => apiRequest('/blogposts', { method: 'POST', body: data })
export const updateBlogpost = (id, data) => apiRequest(`/blogposts/${id}`, { method: 'PUT', body: data })
export const deleteBlogpost = (id) => apiRequest(`/blogposts/${id}`, { method: 'DELETE' })
