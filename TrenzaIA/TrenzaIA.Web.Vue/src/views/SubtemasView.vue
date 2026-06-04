<template>
  <div class="subtemas-view">
    <div class="section-header">
      <div>
        <h2 class="section-title">Subtemas de Estudio</h2>
        <p class="section-desc">Explora los subtemas disponibles organizados por materia.</p>
      </div>
    </div>

    <LoadingSpinner v-if="loading" text="Cargando subtemas..." />

    <template v-else-if="groupedSubtemas.length">
      <div
        v-for="(group, idx) in groupedSubtemas"
        :key="group.materia"
        class="materia-group stagger-enter"
      >
        <button class="materia-header glass-panel-sm" @click="toggleGroup(idx)">
          <div class="materia-left">
            <div class="icon-box" :class="iconColors[idx % iconColors.length]">
              <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
                <path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z"></path>
                <path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 1 3-3h7z"></path>
              </svg>
            </div>
            <div>
              <h3>{{ group.materia }}</h3>
              <p class="materia-count">{{ group.subtemas.length }} subtema{{ group.subtemas.length !== 1 ? 's' : '' }}</p>
            </div>
          </div>
          <svg class="chevron" :class="{ rotated: group.open }" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <polyline points="6 9 12 15 18 9"></polyline>
          </svg>
        </button>

        <transition name="slide-up">
          <div v-if="group.open" class="subtemas-list">
            <button
              v-for="sub in group.subtemas"
              :key="sub.id"
              class="subtema-tag"
              :class="`tag-${idx % 6}`"
              @click="openResource(sub)"
            >
              {{ sub.nombre }}
            </button>
          </div>
        </transition>
      </div>
    </template>

    <!-- Modal de Recursos Educativos -->
    <div v-if="selectedSubtema" class="modal-overlay" @click.self="closeResource">
      <div class="modal-content glass-panel stagger-enter">
        <div class="modal-header">
          <h3>Recursos Educativos</h3>
          <button class="close-btn" @click="closeResource">×</button>
        </div>
        <div class="modal-body">
          <p class="modal-topic">{{ selectedSubtema.nombre }}</p>
          <p class="modal-desc">Aquí tienes material recomendado para dominar este tema:</p>
          
          <div class="resource-links">
            <a href="#" class="resource-link glass-panel-sm card-hover">
              <span class="resource-icon">🎥</span>
              <div class="resource-info">
                <h4>Video Explicativo</h4>
                <p>Conceptos clave y ejemplos resueltos</p>
              </div>
            </a>
            <a href="#" class="resource-link glass-panel-sm card-hover">
              <span class="resource-icon">📝</span>
              <div class="resource-info">
                <h4>Guía de Estudio</h4>
                <p>Teoría completa en PDF</p>
              </div>
            </a>
            <a href="#" class="resource-link glass-panel-sm card-hover">
              <span class="resource-icon">🎯</span>
              <div class="resource-info">
                <h4>Ejercicios Prácticos</h4>
                <p>Cuestionario de repaso rápido</p>
              </div>
            </a>
          </div>
        </div>
      </div>
    </div>

    <div v-else class="empty-state glass-panel">
      <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
        <rect x="3" y="3" width="18" height="18" rx="2" ry="2"></rect>
        <line x1="3" y1="9" x2="21" y2="9"></line>
        <line x1="9" y1="21" x2="9" y2="9"></line>
      </svg>
      <h3>No hay subtemas disponibles</h3>
      <p>Los subtemas aparecerán aquí cuando se configuren desde el backend.</p>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useApi } from '@/composables/useApi'
import { useStudyStore } from '@/stores/studyStore'
import LoadingSpinner from '@/components/LoadingSpinner.vue'

const api = useApi()
const study = useStudyStore()

const loading = ref(true)
const groupedSubtemas = ref([])
const selectedSubtema = ref(null)

const iconColors = ['icon-box-purple', 'icon-box-blue', 'icon-box-cyan', 'icon-box-green', 'icon-box-amber', 'icon-box-red']
const badgeColors = ['badge-purple', 'badge-blue', 'badge-cyan', 'badge-green', 'badge-amber', 'badge-red']

onMounted(async () => {
  loading.value = true
  let data = await api.getSubtemas()

  if (!data || data.length === 0) {
    // Mock data
    data = [
      { id: 1, nombre: 'Álgebra Lineal', materiaId: 1, materia: { nombre: 'Matemáticas' } },
      { id: 2, nombre: 'Geometría Analítica', materiaId: 1, materia: { nombre: 'Matemáticas' } },
      { id: 3, nombre: 'Cálculo Diferencial', materiaId: 1, materia: { nombre: 'Matemáticas' } },
      { id: 4, nombre: 'Mecánica Clásica', materiaId: 2, materia: { nombre: 'Física' } },
      { id: 5, nombre: 'Termodinámica', materiaId: 2, materia: { nombre: 'Física' } },
      { id: 6, nombre: 'Historia Universal', materiaId: 3, materia: { nombre: 'Historia' } },
      { id: 7, nombre: 'Historia de América', materiaId: 3, materia: { nombre: 'Historia' } },
      { id: 8, nombre: 'Química Orgánica', materiaId: 4, materia: { nombre: 'Química' } }
    ]
  }

  study.subtemas = data

  // Group by materia
  const groups = {}
  data.forEach(sub => {
    const materia = sub.materia?.nombre || 'Sin Materia'
    if (!groups[materia]) {
      groups[materia] = { materia, subtemas: [], open: false }
    }
    groups[materia].subtemas.push(sub)
  })

  groupedSubtemas.value = Object.values(groups)
  // Open first group by default
  if (groupedSubtemas.value.length) groupedSubtemas.value[0].open = true

  loading.value = false
})

function toggleGroup(idx) {
  groupedSubtemas.value[idx].open = !groupedSubtemas.value[idx].open
}

function openResource(sub) {
  selectedSubtema.value = sub
}

function closeResource() {
  selectedSubtema.value = null
}
</script>

<style scoped>
.subtemas-view {
  display: flex;
  flex-direction: column;
  gap: 20px;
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

.materia-group {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.materia-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 18px 20px;
  cursor: pointer;
  width: 100%;
  text-align: left;
  background: var(--bg-glass);
  border: 1px solid var(--border-glass);
  color: inherit;
  font-family: inherit;
  transition: all var(--transition-normal);
}
.materia-header:hover {
  background: var(--bg-glass-hover);
}

.materia-left {
  display: flex;
  align-items: center;
  gap: 14px;
}

.materia-left h3 {
  font-size: 1.05rem;
  font-weight: 600;
}

.materia-count {
  font-size: 0.813rem;
  color: var(--text-muted);
}

.chevron {
  width: 20px;
  height: 20px;
  color: var(--text-muted);
  transition: transform var(--transition-normal);
}
.chevron.rotated {
  transform: rotate(180deg);
}

.subtemas-list {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  padding-left: 20px;
  padding-top: 4px;
}

.subtema-tag {
  padding: 8px 16px;
  border-radius: 20px;
  font-size: 0.875rem;
  font-weight: 500;
  cursor: pointer;
  border: 1px solid transparent;
  transition: all var(--transition-normal);
  background: var(--bg-glass);
  color: var(--text-primary);
}

.subtema-tag:hover {
  transform: translateY(-2px);
  filter: brightness(1.1);
}

.tag-0 { border-color: var(--accent-purple); color: var(--accent-purple); }
.tag-1 { border-color: var(--accent-blue); color: var(--accent-blue); }
.tag-2 { border-color: var(--accent-cyan); color: var(--accent-cyan); }
.tag-3 { border-color: var(--accent-green); color: var(--accent-green); }
.tag-4 { border-color: var(--accent-amber); color: var(--accent-amber); }
.tag-5 { border-color: var(--accent-red); color: var(--accent-red); }

.tag-0:hover { background: rgba(168, 85, 247, 0.1); }
.tag-1:hover { background: rgba(59, 130, 246, 0.1); }
.tag-2:hover { background: rgba(6, 182, 212, 0.1); }
.tag-3:hover { background: rgba(34, 197, 94, 0.1); }
.tag-4:hover { background: rgba(245, 158, 11, 0.1); }
.tag-5:hover { background: rgba(239, 68, 68, 0.1); }

/* Modal */
.modal-overlay {
  position: fixed;
  top: 0; left: 0; right: 0; bottom: 0;
  background: rgba(0,0,0,0.6);
  backdrop-filter: blur(4px);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 100;
  padding: 20px;
}

.modal-content {
  width: 100%;
  max-width: 500px;
  padding: 24px;
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.modal-header h3 {
  font-size: 1.2rem;
  font-weight: 700;
}
.close-btn {
  background: none;
  border: none;
  font-size: 1.5rem;
  color: var(--text-secondary);
  cursor: pointer;
}
.close-btn:hover {
  color: var(--accent-red);
}

.modal-topic {
  font-size: 1.1rem;
  color: var(--accent-primary);
  font-weight: 600;
  margin-bottom: 4px;
}
.modal-desc {
  font-size: 0.9rem;
  color: var(--text-secondary);
  margin-bottom: 20px;
}

.resource-links {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.resource-link {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 16px;
  text-decoration: none;
  color: inherit;
}

.resource-icon {
  font-size: 1.5rem;
}

.resource-info h4 {
  font-size: 0.95rem;
  font-weight: 600;
  margin-bottom: 4px;
}
.resource-info p {
  font-size: 0.8rem;
  color: var(--text-muted);
}

@media (max-width: 640px) {
  .subtemas-list {
    padding-left: 0;
  }
}
</style>
