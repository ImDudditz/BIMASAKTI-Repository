<template>
  <div class="login-wrapper">
    <div class="glass-card login-card animate-fade-in">
      <div class="login-header">
        <img src="../Assets/img/BIMASAKTI_logo.png" class="logo-img login-logo" alt="BIMASAKTI Logo" />
        <h1 class="login-title">BIMASAKTI</h1>
        <p class="login-subtitle">Document Administration Hub</p>
      </div>

      <div class="alert alert-danger" v-if="errorMessage">
        <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"></circle><line x1="12" y1="8" x2="12" y2="12"></line><line x1="12" y1="16" x2="12.01" y2="16"></line></svg>
        <span>{{ errorMessage }}</span>
      </div>

      <form @submit.prevent="handleLogin" class="login-form">
        <div class="form-group">
          <label class="form-label" for="username">Username</label>
          <input 
            type="text" 
            id="username" 
            class="form-control" 
            v-model="username" 
            placeholder="Enter username" 
            required 
          />
        </div>

        <div class="form-group">
          <label class="form-label" for="password">Password</label>
          <input 
            type="password" 
            id="password" 
            class="form-control" 
            v-model="password" 
            placeholder="Enter password" 
            required 
          />
        </div>

        <button type="submit" class="btn btn-primary w-100" :disabled="loading">
          <span v-if="loading" class="spinner"></span>
          <span v-else>Access Repository</span>
        </button>
      </form>

      <!-- Quick Access Accounts Panel (extremely helpful for review) -->
      <div class="quick-access">
        <div class="divider">
          <span>QUICK TESTING ACCOUNTS</span>
        </div>
        <div class="account-buttons">
          <button class="quick-btn staff" @click="fillAndLogin('staff', 'password')">
            <span class="role-icon">✍️</span>
            <span class="role-name">Staff</span>
          </button>
          <button class="quick-btn superior" @click="fillAndLogin('superior', 'password')">
            <span class="role-icon">🔍</span>
            <span class="role-name">Superior</span>
          </button>
          <button class="quick-btn customer" @click="fillAndLogin('customer', 'password')">
            <span class="role-icon">💼</span>
            <span class="role-name">Customer</span>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import api from '../src/api.js'

const router = useRouter()

const username = ref('')
const password = ref('')
const loading = ref(false)
const errorMessage = ref('')

const handleLogin = async () => {
  if (!username.value || !password.value) return
  
  loading.value = true
  errorMessage.value = ''
  
  try {
    const response = await api.post('/api/auth/login', {
      username: username.value,
      password: password.value
    })
    
    // Save state
    localStorage.setItem('bimasakti_token', response.data.token)
    localStorage.setItem('bimasakti_user', JSON.stringify(response.data.user))
    
    // Direct user to secure dashboard
    router.push('/dashboard')
  } catch (error) {
    console.error(error)
    if (error.response && error.response.data && error.response.data.message) {
      errorMessage.value = error.response.data.message
    } else {
      errorMessage.value = 'Failed to connect to the authentication server.'
    }
  } finally {
    loading.value = false
  }
}

// Auto fills credentials and triggers instant login
const fillAndLogin = (u, p) => {
  username.value = u
  password.value = p
  handleLogin()
}
</script>

<style scoped>
.login-wrapper {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: calc(100vh - 80px);
}

.login-card {
  width: 100%;
  max-width: 440px;
  text-align: center;
  border-radius: 8px;
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  box-shadow: 0 16px 36px rgba(112, 144, 192, 0.12);
}

.login-header {
  margin-bottom: 32px;
  display: flex;
  flex-direction: column;
  align-items: center;
}

.login-logo {
  width: 56px;
  height: 56px;
  margin-bottom: 16px;
  object-fit: contain;
}

.login-title {
  font-size: 2.2rem;
  letter-spacing: 0.1em;
  font-weight: 850;
  color: var(--text-dark);
}

.login-subtitle {
  font-size: 0.9rem;
  color: var(--text-muted);
  letter-spacing: 0.05em;
  margin-top: 4px;
}

.login-form {
  text-align: left;
}

.w-100 {
  width: 100%;
}

.quick-access {
  margin-top: 36px;
}

.divider {
  display: flex;
  align-items: center;
  text-align: center;
  margin-bottom: 16px;
}

.divider::before, .divider::after {
  content: '';
  flex: 1;
  border-bottom: 1px solid var(--border-color);
}

.divider:not(:empty)::before {
  margin-right: .55em;
}

.divider:not(:empty)::after {
  margin-left: .55em;
}

.divider span {
  font-size: 0.72rem;
  font-weight: 700;
  letter-spacing: 0.08em;
  color: var(--text-muted);
}

.account-buttons {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 12px;
}

.quick-btn {
  background: #ffffff;
  border: 1px solid var(--border-color);
  border-radius: 8px;
  padding: 12px 8px;
  cursor: pointer;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 6px;
  transition: all var(--transition-fast);
}

.quick-btn:hover {
  background: #f1f6ff;
  border-color: var(--border-hover);
  transform: translateY(-2px);
  box-shadow: 0 4px 12px var(--primary-glow);
}

.role-icon {
  font-size: 1.4rem;
}

.role-name {
  font-size: 0.75rem;
  font-weight: 600;
  color: var(--text-main);
  text-transform: capitalize;
}

/* Spinner */
.spinner {
  display: inline-block;
  width: 20px;
  height: 20px;
  border: 3px solid rgba(255, 255, 255, 0.3);
  border-radius: 50%;
  border-top-color: #fff;
  animation: spin 1s ease-in-out infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}
</style>
