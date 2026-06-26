import axios from 'axios'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || '/api',
  timeout: 15000
})

api.interceptors.request.use(config => {
  const token = localStorage.getItem('token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

api.interceptors.response.use(
  res => res,
  err => {
    if (err.response?.status === 401) {
      localStorage.removeItem('token')
      window.location.href = '/login'
    }
    return Promise.reject(err)
  }
)

export async function uploadArquivo(file) {
  const form = new FormData()
  form.append('file', file)
  const { data } = await api.post('/uploads', form, {
    headers: { 'Content-Type': 'multipart/form-data' }
  })
  return data.data.url
}

export default api
