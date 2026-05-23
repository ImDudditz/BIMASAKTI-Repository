<template>
  <header class="main-header animate-fade-in">
    <div style="display: flex; align-items: center; gap: 16px;">
      <!-- Collapse Sidebar Toggler -->
      <button class="btn-sidebar-toggle" @click="$emit('toggle-sidebar')" title="Collapse Menu">
        <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
          <line x1="3" y1="12" x2="21" y2="12"></line>
          <line x1="3" y1="6" x2="21" y2="6"></line>
          <line x1="3" y1="18" x2="21" y2="18"></line>
        </svg>
      </button>
      
      <!-- Page Breadcrumb path -->
      <nav aria-label="breadcrumb">
        <ol class="breadcrumb">
          <li class="breadcrumb-item"><a href="#/dashboard">Bimasakti Hub</a></li>
          <li class="breadcrumb-item active" aria-current="page">Dashboard Workspace</li>
        </ol>
      </nav>
    </div>

    <!-- Right Header Actions -->
    <div style="display: flex; align-items: center; gap: 16px;">
      <div v-if="user" style="font-size: 0.85rem; color: var(--text-muted); font-weight: 550;">
        <span class="user-badge" style="padding: 4px 10px; background: var(--bg-main); border-radius: 4px; border: 1px solid var(--border-color); color: var(--text-main); font-weight: 600;">
          👤 {{ user.username }} ({{ user.role }})
        </span>
      </div>

      <button class="btn btn-secondary btn-sm" @click="handleLogout" style="padding: 6px 12px; gap: 6px; border-radius: 4px; font-size: 0.85rem;">
        <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
          <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path>
          <polyline points="16 17 21 12 16 7"></polyline>
          <line x1="21" y1="12" x2="9" y2="12"></line>
        </svg>
        Sign Out
      </button>
    </div>
  </header>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const user = ref(null)

defineEmits(['toggle-sidebar'])

onMounted(() => {
  const userJson = localStorage.getItem('bimasakti_user')
  if (userJson) {
    user.value = JSON.parse(userJson)
  }
})

const handleLogout = () => {
  localStorage.removeItem('bimasakti_token')
  localStorage.removeItem('bimasakti_user')
  router.push('/')
}
</script>

<style scoped>
/* Styled scoped headers as resets */
</style>
