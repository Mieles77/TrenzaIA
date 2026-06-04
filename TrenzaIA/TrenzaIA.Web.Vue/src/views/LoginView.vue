<template>
  <div class="login-view">
    <div class="login-card glass-panel scale-pop">
      <!-- Logo -->
      <div class="login-logo">
        <div class="logo-icon-lg">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <path d="M12 2L2 7l10 5 10-5-10-5zM2 17l10 5 10-5M2 12l10 5 10-5"/>
          </svg>
        </div>
        <h1 class="logo-text">Trenza<span class="logo-highlight">IA</span></h1>
        <p class="login-subtitle">Plataforma de Estudio Inteligente</p>
      </div>

      <!-- Theme Toggle -->
      <div class="login-theme">
        <ThemeToggle />
      </div>

      <!-- Form -->
      <form @submit.prevent="handleLogin" class="login-form" id="login-form">
        <div class="input-group">
          <label for="login-email">Correo Electrónico</label>
          <input
            type="email"
            id="login-email"
            v-model="email"
            required
            placeholder="correo@ejemplo.com"
            class="input-field"
            autocomplete="email"
          />
        </div>

        <div class="input-group">
          <label for="login-password">Contraseña</label>
          <div class="password-wrapper">
            <input
              :type="showPassword ? 'text' : 'password'"
              id="login-password"
              v-model="password"
              required
              placeholder="••••••••"
              class="input-field"
              autocomplete="current-password"
            />
            <button
              type="button"
              class="password-toggle"
              @click="showPassword = !showPassword"
              tabindex="-1"
            >
              <svg v-if="!showPassword" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
                <circle cx="12" cy="12" r="3"></circle>
              </svg>
              <svg v-else viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"></path>
                <line x1="1" y1="1" x2="23" y2="23"></line>
              </svg>
            </button>
          </div>
        </div>

        <p v-if="error" class="error-msg" :class="{ shake: error }">{{ error }}</p>

        <button
          type="submit"
          class="btn btn-primary btn-lg login-btn"
          :disabled="loading"
          id="login-submit"
        >
          <span v-if="loading" class="spinner-inline spin"></span>
          {{ loading ? 'Ingresando...' : 'Iniciar Sesión' }}
        </button>
      </form>

      <p class="login-footer">
        ¿No tienes cuenta? <router-link to="/register">Regístrate</router-link>
      </p>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import { useApi } from '@/composables/useApi'
import ThemeToggle from '@/components/ThemeToggle.vue'

const router = useRouter()
const auth = useAuthStore()
const api = useApi()

const email = ref('')
const password = ref('')
const showPassword = ref(false)
const loading = ref(false)
const error = ref('')

async function handleLogin() {
  error.value = ''
  loading.value = true

  try {
    const data = await api.login(email.value, password.value)

    if (data) {
      const token = data.token || 'authenticated'
      auth.setAuth(token, {
        email: email.value,
        nombre: data.nombre || email.value.split('@')[0]
      })
      router.push('/')
    } else {
      error.value = 'No se pudo conectar con el servidor. Inténtalo más tarde.'
    }
  } catch (err) {
    error.value = 'Credenciales inválidas o error de conexión.'
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-view {
  width: 100vw;
  height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
  position: relative;
  z-index: 1;
}

.login-card {
  width: 100%;
  max-width: 420px;
  padding: 40px 36px;
  display: flex;
  flex-direction: column;
  position: relative;
}

.login-logo {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 12px;
  margin-bottom: 32px;
}

.logo-icon-lg {
  width: 56px;
  height: 56px;
  background: var(--gradient-primary);
  border-radius: var(--radius-lg);
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  box-shadow: 0 8px 30px rgba(124, 58, 237, 0.3);
}
.logo-icon-lg svg {
  width: 30px;
  height: 30px;
}

.logo-text {
  font-family: var(--font-heading);
  font-size: 1.75rem;
  font-weight: 800;
}

.logo-highlight {
  background: linear-gradient(to right, #a78bfa, #38bdf8);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.login-subtitle {
  font-size: 0.875rem;
  color: var(--text-muted);
  text-align: center;
}

.login-theme {
  position: absolute;
  top: 20px;
  right: 20px;
}

.login-form {
  display: flex;
  flex-direction: column;
}

.password-wrapper {
  position: relative;
}
.password-wrapper .input-field {
  width: 100%;
  padding-right: 48px;
}
.password-toggle {
  position: absolute;
  right: 12px;
  top: 50%;
  transform: translateY(-50%);
  background: none;
  border: none;
  cursor: pointer;
  color: var(--text-muted);
  padding: 4px;
  transition: color var(--transition-fast);
}
.password-toggle:hover {
  color: var(--text-primary);
}
.password-toggle svg {
  width: 18px;
  height: 18px;
}

.login-btn {
  width: 100%;
  margin-top: 8px;
}

.spinner-inline {
  width: 18px;
  height: 18px;
  border: 2px solid rgba(255,255,255,0.3);
  border-top-color: white;
  border-radius: 50%;
  display: inline-block;
}

.login-footer {
  margin-top: 24px;
  text-align: center;
  font-size: 0.75rem;
  color: var(--text-muted);
}

@media (max-width: 480px) {
  .login-card {
    padding: 28px 24px;
  }
}
</style>
