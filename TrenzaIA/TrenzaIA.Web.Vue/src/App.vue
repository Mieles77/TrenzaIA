<template>
  <div class="app-root">
    <div class="bg-orbs">
      <div class="orb orb-1"></div>
      <div class="orb orb-2"></div>
      <div class="orb orb-3"></div>
    </div>
    <router-view v-slot="{ Component }">
      <transition name="fade" mode="out-in">
        <component :is="Component" />
      </transition>
    </router-view>
  </div>
</template>

<script setup>
import { useTheme } from '@/composables/useTheme'

// Initialize theme on app load
useTheme()
</script>

<style scoped>
.app-root {
  position: relative;
  min-height: 100vh;
}
</style>
