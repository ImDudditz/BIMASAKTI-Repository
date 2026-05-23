<template>
  <aside class="main-sidebar">
    <!-- Brand Header -->
    <router-link to="/" class="brand-link">
      <img src="../Assets/img/BIMASAKTI_logo.png" class="brand-logo" alt="BIMASAKTI Logo" />
      <span class="brand-text">BIMASAKTI <span style="color: var(--primary);">SYS</span></span>
    </router-link>

    <!-- Active User Widget -->
    <div class="sidebar-user" v-if="user">
      <div class="sidebar-user-avatar">
        {{ user.username.charAt(0) }}
      </div>
      <div class="sidebar-user-info">
        <span class="sidebar-user-name">{{ user.username }}</span>
        <span class="badge badge-role" style="font-size: 0.65rem; padding: 2px 6px;">{{ user.role }}</span>
      </div>
    </div>

    <!-- Navigation Menu stack -->
    <div class="sidebar-nav">
      <ul class="nav-sidebar">
        <li class="nav-item" :class="{ active: route.path === '/dashboard' }">
          <router-link to="/dashboard">
            <span class="nav-icon">📊</span>
            <span>Dashboard Workspace</span>
          </router-link>
        </li>
        
        <!-- Scalar API docs shortcut -->
        <li class="nav-item">
          <a href="http://localhost:5000/scalar/v1" target="_blank">
            <span class="nav-icon">🔮</span>
            <span>Scalar API Reference</span>
          </a>
        </li>
      </ul>
    </div>
  </aside>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const user = ref(null)

onMounted(() => {
  const userJson = localStorage.getItem('bimasakti_user')
  if (userJson) {
    user.value = JSON.parse(userJson)
  }
})
</script>

<style scoped>
/* Scoped adjustments if any */
</style>
