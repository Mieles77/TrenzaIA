<template>
  <div class="analisis-view">
    <div class="section-header">
      <div>
        <h2 class="section-title">Análisis de Red Neuronal</h2>
        <p class="section-desc">Identifica tus áreas de mejora con el análisis inteligente de TrenzaIA.</p>
      </div>
    </div>



    <LoadingSpinner v-if="loading" text="Analizando con la Red Neuronal..." />

    <!-- Results -->
    <template v-if="analisis && !loading">
      <!-- Summary Cards -->
      <div class="analisis-summary">
        <div class="summary-card glass-panel stagger-enter">
          <div class="summary-icon">🎓</div>
          <div>
            <p class="summary-label">Estudiante</p>
            <h3>{{ analisis.nombreEstudiante }}</h3>
          </div>
        </div>
        <div class="summary-card glass-panel stagger-enter">
          <div class="summary-icon">📊</div>
          <div>
            <p class="summary-label">Subtemas Analizados</p>
            <h3>{{ analisis.subtemasAnalizados?.length || 0 }}</h3>
          </div>
        </div>
        <div class="summary-card glass-panel stagger-enter">
          <div class="summary-icon">⚠️</div>
          <div>
            <p class="summary-label">Desventajas Detectadas</p>
            <h3>{{ analisis.desventajas?.length || 0 }}</h3>
          </div>
        </div>
      </div>

      <!-- Resumen -->
      <div v-if="analisis.resumen" class="resumen-panel glass-panel stagger-enter">
        <h3>Resumen del Análisis</h3>
        <p>{{ analisis.resumen }}</p>
      </div>

      <!-- Chart -->
      <div v-if="analisis.subtemasAnalizados?.length" class="chart-panel glass-panel stagger-enter">
        <h3>Puntaje de Desventaja por Subtema</h3>
        <p class="chart-desc">El área cubierta por la telaraña representa tus principales debilidades (Top {{ topDesventajasChart.length }}).</p>
        <RadarChart :items="topDesventajasChart" />
      </div>

      <!-- Desventajas Detail -->
      <div v-if="analisis.desventajas?.length" class="detail-panel glass-panel stagger-enter">
        <h3>🔴 Subtemas con Desventaja</h3>
        <div class="detail-grid">
          <div
            v-for="d in analisis.desventajas"
            :key="d.subtemaId"
            class="detail-card glass-panel-sm"
          >
            <div class="detail-header">
              <h4>{{ d.nombreSubtema }}</h4>
              <span class="badge" :class="getLevelBadge(d.nivelDominio)">{{ d.nivelDominio }}</span>
            </div>
            <div class="detail-stats">
              <div class="mini-stat">
                <span class="mini-label">Aciertos</span>
                <span class="mini-value">{{ Math.round(d.porcentajeAcierto * 100) }}%</span>
              </div>
              <div class="mini-stat">
                <span class="mini-label">Correctas</span>
                <span class="mini-value correct-text">{{ d.respuestasCorrectas }}</span>
              </div>
              <div class="mini-stat">
                <span class="mini-label">Incorrectas</span>
                <span class="mini-value incorrect-text">{{ d.respuestasIncorrectas }}</span>
              </div>
            </div>
            <p v-if="d.recomendacion" class="detail-recommendation">💡 {{ d.recomendacion }}</p>
          </div>
        </div>
      </div>
    </template>

    <!-- Error State -->
    <div v-if="error" class="error-panel glass-panel">
      <p class="error-msg">{{ error }}</p>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useApi } from '@/composables/useApi'
import { useStudyStore } from '@/stores/studyStore'
import { useAuthStore } from '@/stores/authStore'
import RadarChart from '@/components/RadarChart.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'

const api = useApi()
const study = useStudyStore()
const auth = useAuthStore()

const loading = ref(false)
const analisis = ref(null)
const error = ref('')

const topDesventajasChart = computed(() => {
  if (!analisis.value?.subtemasAnalizados) return []
  // Mostrar máximo 7 subtemas en la araña para evitar amontonamiento
  return analisis.value.subtemasAnalizados.slice(0, 7)
})

onMounted(() => {
  if (auth.isAuthenticated) {
    loadAnalisis()
  }
})

async function loadAnalisis() {
  const estId = auth.user?.id || 1 // Fallback to 1 if no ID in token
  loading.value = true
  error.value = ''
  analisis.value = null

  try {
    const data = await api.analizarDesventajas(estId)

    if (data) {
      analisis.value = data
      study.analisisIA = data
    } else {
      error.value = 'No se pudieron obtener datos del análisis. Verifica que el backend esté ejecutándose y que el estudiante tenga datos de rendimiento.'
    }
  } catch (err) {
    error.value = 'Error al conectar con la API de Red Neuronal.'
  } finally {
    loading.value = false
  }
}

function getLevelBadge(nivel) {
  const map = {
    'Crítico': 'badge-red',
    'Bajo': 'badge-amber',
    'Intermedio': 'badge-purple',
    'Alto': 'badge-blue',
    'Dominado': 'badge-green',
    'Excelente': 'badge-green',
    'Bueno': 'badge-cyan'
  }
  return map[nivel] || 'badge-purple'
}
</script>

<style scoped>
.analisis-view {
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



/* Summary */
.analisis-summary {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 14px;
}

.summary-card {
  display: flex;
  align-items: center;
  gap: 14px;
  padding: 20px;
}

.summary-icon {
  font-size: 1.75rem;
}

.summary-label {
  font-size: 0.75rem;
  color: var(--text-muted);
  margin-bottom: 2px;
}
.summary-card h3 {
  font-size: 1.1rem;
  font-weight: 600;
}

/* Resumen */
.resumen-panel {
  padding: 24px;
}
.resumen-panel h3 {
  font-size: 1.05rem;
  margin-bottom: 10px;
}
.resumen-panel p {
  line-height: 1.7;
}

/* Chart */
.chart-panel {
  padding: 28px;
}
.chart-panel h3 {
  font-size: 1.05rem;
  margin-bottom: 4px;
}
.chart-desc {
  font-size: 0.813rem;
  color: var(--text-muted);
  margin-bottom: 20px;
}

/* Detail */
.detail-panel {
  padding: 28px;
}
.detail-panel h3 {
  font-size: 1.05rem;
  margin-bottom: 16px;
}

.detail-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 14px;
}

.detail-card {
  padding: 18px;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.detail-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}
.detail-header h4 {
  font-size: 0.938rem;
  font-weight: 600;
}

.detail-stats {
  display: flex;
  gap: 20px;
}

.mini-stat {
  display: flex;
  flex-direction: column;
  gap: 2px;
}
.mini-label {
  font-size: 0.688rem;
  color: var(--text-muted);
  text-transform: uppercase;
  letter-spacing: 0.04em;
}
.mini-value {
  font-family: var(--font-heading);
  font-weight: 700;
  font-size: 1rem;
  color: var(--text-primary);
}
.correct-text { color: var(--accent-green); }
.incorrect-text { color: var(--accent-red); }

.detail-recommendation {
  font-size: 0.813rem;
  color: var(--text-secondary);
  padding-top: 8px;
  border-top: 1px solid var(--border-subtle);
  line-height: 1.5;
}

.error-panel {
  padding: 24px;
  text-align: center;
}

@media (max-width: 640px) {
  .detail-grid {
    grid-template-columns: 1fr;
  }
  .control-row {
    flex-direction: column;
  }
}
</style>
