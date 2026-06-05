<template>
  <div class="historial-view">
    <div class="section-header">
      <div>
        <h2 class="section-title">Historial de Simulacros</h2>
        <p class="section-desc">Revisa tus simulacros pasados y tu puntaje obtenido.</p>
      </div>
    </div>

    <LoadingSpinner v-if="loading" text="Cargando historial..." />

    <div v-else-if="simulacros.length === 0" class="empty-state glass-panel stagger-enter">
      <div class="empty-icon">📝</div>
      <h3>Aún no tienes historial</h3>
      <p>Cuando completes simulacros, aparecerán aquí para que veas tu progreso.</p>
    </div>

    <div v-else class="historial-grid stagger-enter">
      <div v-for="sim in simulacros" :key="sim.id" class="historial-card glass-panel">
        <div class="card-top">
          <h4>{{ sim.nombre }}</h4>
          <span class="date">{{ formatDate(sim.createdAt) }}</span>
        </div>
        
        <div class="card-stats">
          <div class="stat-circle" :class="getScoreClass(sim.puntaje)">
            <span class="score">{{ Math.round(sim.puntaje) }}%</span>
            <span class="score-label">Puntaje</span>
          </div>
          
          <div class="stat-info">
            <p v-if="sim.materia"><strong>Materia:</strong> {{ sim.materia.nombre }}</p>
            <p><strong>Nivel:</strong> <span class="badge" :class="getLevelClass(sim.puntaje)">{{ getLevelText(sim.puntaje) }}</span></p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useApi } from '@/composables/useApi'
import { useAuthStore } from '@/stores/authStore'
import LoadingSpinner from '@/components/LoadingSpinner.vue'

const api = useApi()
const auth = useAuthStore()

const loading = ref(false)
const simulacros = ref([])

onMounted(async () => {
  if (auth.isAuthenticated) {
    loading.value = true
    try {
      const id = auth.user?.id || 1
      const data = await api.getSimulacrosByUsuario(id)
      if (data && Array.isArray(data)) {
        // Sort descending by date
        simulacros.value = data.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt))
      }
    } catch (e) {
      console.error(e)
    } finally {
      loading.value = false
    }
  }
})

function formatDate(dateStr) {
  if (!dateStr) return 'Fecha desconocida'
  return new Intl.DateTimeFormat('es-CO', { 
    year: 'numeric', month: 'short', day: 'numeric',
    hour: '2-digit', minute: '2-digit'
  }).format(new Date(dateStr))
}

function getScoreClass(score) {
  if (score >= 80) return 'score-high'
  if (score >= 60) return 'score-medium'
  return 'score-low'
}

function getLevelClass(score) {
  if (score >= 80) return 'badge-green'
  if (score >= 60) return 'badge-amber'
  return 'badge-red'
}

function getLevelText(score) {
  if (score >= 80) return 'Excelente'
  if (score >= 60) return 'Aceptable'
  return 'Por Mejorar'
}
</script>

<style scoped>
.historial-view {
  display: flex;
  flex-direction: column;
  gap: 24px;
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

.empty-state {
  padding: 40px;
  text-align: center;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16px;
}
.empty-icon {
  font-size: 3rem;
}

.historial-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 20px;
}

.historial-card {
  padding: 20px;
  display: flex;
  flex-direction: column;
  gap: 16px;
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}
.historial-card:hover {
  transform: translateY(-3px);
  box-shadow: var(--shadow-lg);
}

.card-top {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 12px;
  border-bottom: 1px solid var(--border-subtle);
  padding-bottom: 12px;
}
.card-top h4 {
  font-size: 1.05rem;
  font-weight: 600;
  color: var(--text-primary);
  margin: 0;
}
.date {
  font-size: 0.75rem;
  color: var(--text-muted);
  white-space: nowrap;
}

.card-stats {
  display: flex;
  align-items: center;
  gap: 20px;
}

.stat-circle {
  width: 70px;
  height: 70px;
  border-radius: 50%;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  border: 3px solid;
}
.score {
  font-family: var(--font-heading);
  font-weight: 700;
  font-size: 1.1rem;
}
.score-label {
  font-size: 0.6rem;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.score-high {
  border-color: rgba(16, 185, 129, 0.5);
  color: var(--accent-green);
  background: rgba(16, 185, 129, 0.1);
}
.score-medium {
  border-color: rgba(245, 158, 11, 0.5);
  color: var(--accent-amber);
  background: rgba(245, 158, 11, 0.1);
}
.score-low {
  border-color: rgba(239, 68, 68, 0.5);
  color: var(--accent-red);
  background: rgba(239, 68, 68, 0.1);
}

.stat-info {
  display: flex;
  flex-direction: column;
  gap: 8px;
  font-size: 0.875rem;
}
.stat-info p {
  margin: 0;
}
</style>
