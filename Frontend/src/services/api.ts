import axios from 'axios'

const base = import.meta.env.VITE_API_URL || 'http://localhost:5000/api'

const instance = axios.create({
  baseURL: base,
  headers: { 'Content-Type': 'application/json' },
})

const handleError = (err: any) => {
  if (err.response && err.response.data) {
    return Promise.reject(err.response.data)
  }
  return Promise.reject(err)
}

export const api = {
  get: async (url: string, params?: any) => {
    try {
      const r = await instance.get(url, { params })
      return r.data
    } catch (e) {
      return handleError(e)
    }
  },
  post: async (url: string, body?: any) => {
    try {
      const r = await instance.post(url, body)
      return r.data
    } catch (e) {
      return handleError(e)
    }
  },
  put: async (url: string, body?: any) => {
    try {
      const r = await instance.put(url, body)
      return r.data
    } catch (e) {
      return handleError(e)
    }
  },
  delete: async (url: string) => {
    try {
      const r = await instance.delete(url)
      return r.data
    } catch (e) {
      return handleError(e)
    }
  },
}

export default api
