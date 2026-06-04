<template>
  <div class="dashboard-layout">
    <AppSidebar :isOpen="sidebarOpen" @close="sidebarOpen = false" />

    <main class="main-content">
      <!-- Top Header -->
      <header class="top-header">
        <button class="btn btn-icon btn-secondary mobile-menu" @click="sidebarOpen = true" id="mobile-menu-toggle">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <line x1="3" y1="12" x2="21" y2="12"></line>
            <line x1="3" y1="6" x2="21" y2="6"></line>
            <line x1="3" y1="18" x2="21" y2="18"></line>
          </svg>
        </button>

        <div class="header-title">
          <h2>{{ pageTitle }}</h2>
        </div>

        <div class="header-actions">
          <ThemeToggle />
        </div>
      </header>

      <!-- Page Content -->
      <div class="page-content">
        <router-view v-slot="{ Component }">
          <transition name="slide-up" mode="out-in">
            <component :is="Component" />
          </transition>
        </router-view>
      </div>
    </main>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { useRoute } from 'vue-router'
import AppSidebar from '@/components/AppSidebar.vue'
import ThemeToggle from '@/components/ThemeToggle.vue'

const route = useRoute()
const sidebarOpen = ref(false)

const pageTitles = {
  'Home': 'Panel de Control',
  'Simulacros': 'Simulacros',
  'Estudio': 'Modo Estudio',
  'Subtemas': 'Subtemas',
  'Analisis': 'Análisis IA',
  'Config': 'Configuración'
}

const pageTitle = computed(() => pageTitles[route.name] || 'TrenzaIA')
</script>

<style scoped>
.dashboard-layout {
  display: flex;
  height: 100vh;
  padding: 16px;
  gap: 16px;
  position: relative;
  z-index: 1;
}

.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 20px;
  overflow: hidden;
  min-width: 0;
}

.top-header {
  display: flex;
  align-items: center;
  gap: 16px;
  height: var(--header-height);
  flex-shrink: 0;
  padding: 0 4px;
}

.header-title h2 {
  font-family: var(--font-heading);
  font-size: 1.4rem;
  font-weight: 700;
}

.header-actions {
  margin-left: auto;
  display: flex;
  align-items: center;
  gap: 12px;
}

.mobile-menu {
  display: none;
}

.page-content {
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  padding-right: 4px;
  padding-bottom: 20px;
}

@media (max-width: 768px) {
  .dashboard-layout {
    padding: 10px;
    gap: 10px;
  }
  .mobile-menu {
    display: flex;
  }
  .header-title h2 {
    font-size: 1.15rem;
  }
}
</style>
