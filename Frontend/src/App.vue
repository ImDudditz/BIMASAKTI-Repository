<template>
  <div :class="[showNavbar ? 'adminlte-layout' : 'app-layout', { 'sidebar-collapse': isSidebarCollapsed }]">
    <!-- Top Navbar Header dynamically rendered when logged in -->
    <Navbar v-if="showNavbar" @toggle-sidebar="isSidebarCollapsed = !isSidebarCollapsed" />
    
    <!-- Left Menu Sidebar dynamically rendered when logged in -->
    <Sidebar v-if="showNavbar" />
    
    <!-- Content Wrapper containing views -->
    <div :class="{ 'content-wrapper': showNavbar }">
      <main class="main-content">
        <router-view v-slot="{ Component }">
          <transition name="fade" mode="out-in">
            <component :is="Component" />
          </transition>
        </router-view>
      </main>
    </div>

    <!-- Main Footer -->
    <footer class="main-footer" v-if="showNavbar">
      <strong>Copyright &copy; 2026 <a href="#/dashboard">Bimasakti Repository</a>.</strong> All rights reserved.
    </footer>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { useRoute } from 'vue-router'
import Navbar from '../component/Navbar.vue'
import Sidebar from '../component/Sidebar.vue'

const route = useRoute()
const isSidebarCollapsed = ref(false)

// Show navbar and sidebar only if authenticated (i.e. not on /login, /register, or landing /)
const showNavbar = computed(() => {
  return route.path !== '/login' && route.path !== '/' && route.path !== '/register'
})
</script>

<style>
/* Import CSS global styling */
@import '../Assets/main.css';

.app-layout {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}

.main-content {
  flex: 1;
  position: relative;
}

/* Routing view transitions */
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s ease, transform 0.2s ease;
}

.fade-enter-from {
  opacity: 0;
  transform: translateY(5px);
}

.fade-leave-to {
  opacity: 0;
  transform: translateY(-5px);
}
</style>
