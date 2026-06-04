<template>
  <div class="home-view">
    <!-- Welcome -->
    <div class="welcome-section">
      <h1 class="greeting">¡Hola, {{ userName }}! 👋</h1>
      <p class="subtitle">Aquí tienes un resumen de tu actividad de estudio.</p>
    </div>

    <!-- Stats Grid -->
    <div class="stats-grid">
      <StatCard label="Simulacros" :value="stats.simulacros" iconClass="icon-box-purple">
        <template #icon>
          <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
            <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path>
            <polyline points="14 2 14 8 20 8"></polyline>
          </svg>
        </template>
      </StatCard>

      <StatCard label="Subtemas" :value="stats.subtemas" iconClass="icon-box-blue">
        <template #icon>
          <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
            <rect x="3" y="3" width="18" height="18" rx="2" ry="2"></rect>
            <line x1="3" y1="9" x2="21" y2="9"></line>
            <line x1="9" y1="21" x2="9" y2="9"></line>
          </svg>
        </template>
      </StatCard>

      <StatCard label="Preguntas" :value="stats.preguntas" iconClass="icon-box-cyan">
        <template #icon>
          <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
            <circle cx="12" cy="12" r="10"></circle>
            <path d="M9.09 9a3 3 0 0 1 5.83 1c0 2-3 3-3 3"></path>
            <line x1="12" y1="17" x2="12.01" y2="17"></line>
          </svg>
        </template>
      </StatCard>

      <StatCard label="Opciones" :value="stats.opciones" iconClass="icon-box-green">
        <template #icon>
          <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
            <polyline points="9 11 12 14 22 4"></polyline>
            <path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11"></path>
          </svg>
        </template>
      </StatCard>
    </div>

    <!-- Quick Actions -->
    <div class="section-header">
      <h3>Acciones Rápidas</h3>
    </div>
    <div class="quick-actions">
      <router-link to="/simulacros" class="action-card glass-panel card-hover stagger-enter">
        <div class="icon-box icon-box-purple">
          <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
            <polygon points="5 3 19 12 5 21 5 3"></polygon>
          </svg>
        </div>
        <div>
          <h4>Iniciar Simulacro</h4>
          <p>Pon a prueba tus conocimientos</p>
        </div>
      </router-link>

      <router-link to="/subtemas" class="action-card glass-panel card-hover stagger-enter">
        <div class="icon-box icon-box-cyan">
          <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
            <path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z"></path>
            <path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 1 3-3h7z"></path>
          </svg>
        </div>
        <div>
          <h4>Explorar Subtemas</h4>
          <p>Revisa los temas disponibles</p>
        </div>
      </router-link>

      <router-link to="/analisis" class="action-card glass-panel card-hover stagger-enter">
        <div class="icon-box icon-box-amber">
          <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
            <path d="M21 12a9 9 0 0 1-9 9m9-9a9 9 0 0 0-9-9m9 9H3m9 9a9 9 0 0 1-9-9m9 9c1.66 0 3-4.03 3-9s-1.34-9-3-9m0 18c-1.66 0-3-4.03-3-9s1.34-9 3-9m-9 9a9 9 0 0 1 9-9"></path>
          </svg>
        </div>
        <div>
          <h4>Análisis IA</h4>
          <p>Descubre tus áreas de mejora</p>
        </div>
      </router-link>
    </div>

    <LoadingSpinner v-if="loading" text="Cargando datos..." />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useAuthStore } from '@/stores/authStore'
import { useApi } from '@/composables/useApi'
import StatCard from '@/components/StatCard.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'

const auth = useAuthStore()
const api = useApi()

const userName = auth.userName
const loading = ref(true)

const stats = ref({
  simulacros: 0,
  subtemas: 0,
  preguntas: 0,
  opciones: 0
})

onMounted(async () => {
  loading.value = true
  const [simulacros, subtemas, preguntas, opciones] = await Promise.all([
    api.getSimulacros(),
    api.getSubtemas(),
    api.getPreguntas(),
    api.getOpciones()
  ])

  stats.value = {
    simulacros: simulacros?.length || 0,
    subtemas: subtemas?.length || 0,
    preguntas: preguntas?.length || 0,
    opciones: opciones?.length || 0
  }
  loading.value = false
})
</script>

<style scoped>
.home-view {
  display: flex;
  flex-direction: column;
  gap: 28px;
}

.welcome-section {
  margin-bottom: 4px;
}

.greeting {
  font-size: 1.85rem;
  font-weight: 800;
  margin-bottom: 6px;
  background: var(--gradient-primary);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.subtitle {
  font-size: 1rem;
  color: var(--text-secondary);
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
  gap: 16px;
}

.section-header h3 {
  font-size: 1.1rem;
  font-weight: 600;
  color: var(--text-primary);
}

.quick-actions {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
  gap: 16px;
}

.action-card {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 22px 24px;
  text-decoration: none;
  color: inherit;
}
.action-card h4 {
  font-size: 1rem;
  font-weight: 600;
  color: var(--text-primary);
  margin-bottom: 2px;
}
.action-card p {
  font-size: 0.813rem;
  color: var(--text-secondary);
}

@media (max-width: 640px) {
  .greeting {
    font-size: 1.4rem;
  }
  .stats-grid {
    grid-template-columns: 1fr 1fr;
  }
}
</style>
