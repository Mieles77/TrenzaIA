<template>
  <div class="config-view">
    <div class="section-header">
      <h2 class="section-title">Configuración</h2>
      <p class="section-desc">Personaliza tu experiencia de estudio.</p>
    </div>

    <!-- Theme Section -->
    <div class="config-section glass-panel stagger-enter">
      <div class="config-section-header">
        <div class="icon-box icon-box-purple">
          <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
            <circle cx="12" cy="12" r="5"></circle>
            <line x1="12" y1="1" x2="12" y2="3"></line>
            <line x1="12" y1="21" x2="12" y2="23"></line>
            <line x1="4.22" y1="4.22" x2="5.64" y2="5.64"></line>
            <line x1="18.36" y1="18.36" x2="19.78" y2="19.78"></line>
            <line x1="1" y1="12" x2="3" y2="12"></line>
            <line x1="21" y1="12" x2="23" y2="12"></line>
            <line x1="4.22" y1="19.78" x2="5.64" y2="18.36"></line>
            <line x1="18.36" y1="5.64" x2="19.78" y2="4.22"></line>
          </svg>
        </div>
        <div>
          <h3>Apariencia</h3>
          <p>Cambia entre modo oscuro y claro</p>
        </div>
      </div>
      <div class="config-options">
        <div class="theme-options">
          <button
            class="theme-option"
            :class="{ active: currentTheme === 'dark' }"
            @click="setTheme('dark')"
          >
            <div class="theme-preview dark-preview">
              <div class="preview-bar"></div>
              <div class="preview-content">
                <div class="preview-line"></div>
                <div class="preview-line short"></div>
              </div>
            </div>
            <span>Modo Oscuro</span>
          </button>
          <button
            class="theme-option"
            :class="{ active: currentTheme === 'light' }"
            @click="setTheme('light')"
          >
            <div class="theme-preview light-preview">
              <div class="preview-bar"></div>
              <div class="preview-content">
                <div class="preview-line"></div>
                <div class="preview-line short"></div>
              </div>
            </div>
            <span>Modo Claro</span>
          </button>
        </div>
      </div>
    </div>

    <!-- User Info -->
    <div class="config-section glass-panel stagger-enter">
      <div class="config-section-header">
        <div class="icon-box icon-box-blue">
          <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
            <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path>
            <circle cx="12" cy="7" r="4"></circle>
          </svg>
        </div>
        <div>
          <h3>Perfil</h3>
          <p>Información de tu cuenta</p>
        </div>
      </div>
      <div class="config-options">
        <div class="profile-info">
          <div class="profile-row">
            <span class="profile-label">Nombre</span>
            <span class="profile-value">{{ auth.userName }}</span>
          </div>
          <div class="profile-row">
            <span class="profile-label">Email</span>
            <span class="profile-value">{{ auth.user?.email || 'No disponible' }}</span>
          </div>
        </div>
      </div>
    </div>


  </div>
</template>

<script setup>
import { useTheme } from '@/composables/useTheme'
import { useAuthStore } from '@/stores/authStore'

const { currentTheme, setTheme } = useTheme()
const auth = useAuthStore()
</script>

<style scoped>
.config-view {
  display: flex;
  flex-direction: column;
  gap: 20px;
  max-width: 720px;
}

.section-title {
  font-size: 1.3rem;
  font-weight: 700;
  margin-bottom: 4px;
}
.section-desc {
  font-size: 0.938rem;
  color: var(--text-secondary);
}

.config-section {
  padding: 24px;
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.config-section-header {
  display: flex;
  align-items: center;
  gap: 14px;
}
.config-section-header h3 {
  font-size: 1.05rem;
  font-weight: 600;
  margin-bottom: 2px;
}
.config-section-header p {
  font-size: 0.813rem;
  color: var(--text-muted);
}

.config-options {
  padding-left: 66px;
}

/* Theme Options */
.theme-options {
  display: flex;
  gap: 16px;
}

.theme-option {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
  padding: 4px;
  background: none;
  border: 2px solid transparent;
  border-radius: var(--radius-lg);
  cursor: pointer;
  transition: all var(--transition-normal);
  color: var(--text-secondary);
  font-family: var(--font-body);
  font-size: 0.813rem;
  font-weight: 500;
}
.theme-option:hover {
  border-color: var(--border-glass);
}
.theme-option.active {
  border-color: var(--accent-primary);
  color: var(--accent-primary);
}

.theme-preview {
  width: 100px;
  height: 68px;
  border-radius: var(--radius-sm);
  overflow: hidden;
  position: relative;
}

.dark-preview {
  background: #0f0f18;
}
.light-preview {
  background: #f4f4f9;
}

.preview-bar {
  height: 12px;
  background: var(--gradient-primary);
  opacity: 0.6;
}

.preview-content {
  padding: 8px;
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.preview-line {
  height: 6px;
  border-radius: 3px;
  width: 80%;
}
.preview-line.short { width: 50%; }

.dark-preview .preview-line { background: rgba(255,255,255,0.1); }
.light-preview .preview-line { background: rgba(0,0,0,0.08); }

/* Profile */
.profile-info, .api-info {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.profile-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
}

.profile-label {
  font-size: 0.875rem;
  color: var(--text-secondary);
  font-weight: 500;
}
.profile-value {
  font-size: 0.875rem;
  color: var(--text-primary);
  font-weight: 500;
}

.api-url {
  font-size: 0.813rem;
  padding: 4px 10px;
  background: var(--bg-input);
  border-radius: var(--radius-sm);
  color: var(--accent-cyan);
}



@media (max-width: 640px) {
  .config-options {
    padding-left: 0;
  }
  .theme-options {
    flex-direction: column;
  }
  .theme-option {
    flex-direction: row;
  }
  .theme-preview {
    width: 60px;
    height: 40px;
  }
}
</style>
