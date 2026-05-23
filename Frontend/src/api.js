import axios from 'axios'

const api = axios.create({
  baseURL: '', // vite proxy will route it automatically to http://localhost:5000
  timeout: 15000,
})

// Attach JWT token to all requests automatically
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('bimasakti_token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

// Intercept 401 Unauthorized errors to automatically log out user
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response && error.response.status === 401) {
      localStorage.removeItem('bimasakti_token')
      localStorage.removeItem('bimasakti_user')
      // Redirect to landing if router is active
      window.location.href = '#/'
    }
    return Promise.reject(error)
  }
)

export default api
