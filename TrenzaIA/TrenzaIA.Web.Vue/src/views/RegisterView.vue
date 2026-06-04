<template>
  <div class="login-view">
    <div class="login-card glass-panel scale-pop">
      <!-- Logo -->
      <div class="login-logo">
        <div class="logo-icon-lg">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <path d="M16 21v-2a4 4 0 0 0-4-4H5c-1.1 0-2 .9-2 2v2"></path>
            <circle cx="8.5" cy="7" r="4"></circle>
            <line x1="20" y1="8" x2="20" y2="14"></line>
            <line x1="23" y1="11" x2="17" y2="11"></line>
          </svg>
        </div>
        <h1 class="logo-text">Regístrate en Trenza<span class="logo-highlight">IA</span></h1>
        <p class="login-subtitle">Crea tu cuenta para comenzar a estudiar</p>
      </div>

      <!-- Theme Toggle -->
      <div class="login-theme">
        <ThemeToggle />
      </div>

      <!-- Form -->
      <form @submit.prevent="handleRegister" class="login-form">
        <div class="input-group">
          <label for="register-name">Nombre Completo</label>
          <input
            type="text"
            id="register-name"
            v-model="nombre"
            required
            placeholder="Tu nombre"
            class="input-field"
            autocomplete="name"
          />
        </div>

        <div class="input-group">
          <label for="register-email">Correo Electrónico</label>
          <input
            type="email"
            id="register-email"
            v-model="email"
            required
            placeholder="correo@ejemplo.com"
            class="input-field"
            autocomplete="email"
          />
        </div>

        <div class="input-group">
          <label for="register-password">Contraseña</label>
          <div class="password-wrapper">
            <input
              :type="showPassword ? 'text' : 'password'"
              id="register-password"
              v-model="password"
              required
              placeholder="••••••••"
              class="input-field"
              autocomplete="new-password"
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

        <div class="input-group">
          <label for="register-carrera">Carrera</label>
          <select
            id="register-carrera"
            v-model="carreraId"
            required
            class="input-field select-field"
          >
            <option value="" disabled>Selecciona tu carrera</option>
            <option v-for="carrera in carreras" :key="carrera.id" :value="carrera.id">
              {{ carrera.nombre || carrera.descripcion || 'Carrera ' + carrera.id }}
            </option>
          </select>
        </div>

        <p v-if="error" class="error-msg" :class="{ shake: error }">{{ error }}</p>

        <button
          type="submit"
          class="btn btn-primary btn-lg login-btn"
          :disabled="loading"
        >
          <span v-if="loading" class="spinner-inline spin"></span>
          {{ loading ? 'Creando cuenta...' : 'Registrarse' }}
        </button>
      </form>

      <p class="login-footer">
        ¿Ya tienes una cuenta? <router-link to="/login">Inicia sesión</router-link>
      </p>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import { useApi } from '@/composables/useApi'
import ThemeToggle from '@/components/ThemeToggle.vue'

const router = useRouter()
const auth = useAuthStore()
const api = useApi()

const nombre = ref('')
const email = ref('')
const password = ref('')
const carreraId = ref('')
const carreras = ref([])
const showPassword = ref(false)
const loading = ref(false)
const error = ref('')

onMounted(async () => {
  try {
    const data = await api.getCarreras()
    if (data && data.length > 0) {
      carreras.value = data
    } else {
      carreras.value = [
        { id: 1, nombre: 'Ingeniería de Software' },
        { id: 2, nombre: 'Medicina' },
        { id: 3, nombre: 'Derecho' }
      ]
    }
  } catch (e) {
    carreras.value = [{ id: 1, nombre: 'Carrera General' }]
  }
})

async function handleRegister() {
  error.value = ''
  loading.value = true

  try {
    const data = await api.register(nombre.value, email.value, password.value, carreraId.value)
    
    if (data && data.token) {
      auth.setAuth(data.token, {
        email: email.value,
        nombre: nombre.value
      })
      router.push('/')
    } else {
      error.value = 'No se pudo crear la cuenta. Inténtalo más tarde.'
    }
  } catch (err) {
    error.value = 'Hubo un error al registrar el usuario. El correo podría estar en uso.'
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
  margin-bottom: 24px;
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
  box-shadow: var(--shadow-glow);
}
.logo-icon-lg svg {
  width: 30px;
  height: 30px;
}

.logo-text {
  font-family: var(--font-heading);
  font-size: 1.5rem;
  font-weight: 800;
  text-align: center;
}

.logo-highlight {
  color: var(--accent-primary);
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
.select-field {
  width: 100%;
  appearance: none;
  background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'%3E%3Cpolyline points='6 9 12 15 18 9'%3E%3C/polyline%3E%3C/svg%3E");
  background-repeat: no-repeat;
  background-position: right 12px center;
  background-size: 16px;
  cursor: pointer;
}
.select-field option {
  background: var(--bg-secondary);
  color: var(--text-primary);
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
  font-size: 0.875rem;
  color: var(--text-secondary);
}
.login-footer a {
  font-weight: 600;
}

@media (max-width: 480px) {
  .login-card {
    padding: 28px 24px;
  }
}
</style>
