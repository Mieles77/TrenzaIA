<template>
  <div class="simulacros-view">
    <div class="section-header">
      <div>
        <h2 class="section-title">Modos de Simulacro</h2>
        <p class="section-desc">Selecciona el tipo de prueba que deseas realizar para tu sesión de estudio.</p>
      </div>
    </div>

    <div class="simulacros-grid">
      <!-- General -->
      <div class="simulacro-card glass-panel card-hover stagger-enter" @click="startMode('general')">
        <div class="card-header">
          <div class="icon-box icon-box-purple">
            <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
              <path d="M12 2L2 7l10 5 10-5-10-5z"></path>
              <path d="M2 17l10 5 10-5"></path>
              <path d="M2 12l10 5 10-5"></path>
            </svg>
          </div>
          <span class="badge badge-purple">IA Activa</span>
        </div>
        <div class="card-body">
          <h3 class="card-title">Simulacro General 🧠</h3>
          <p class="card-desc">Impulsado por <strong>Red Neuronal</strong>. Adapta dinámicamente las preguntas para enfocarse en tus áreas de mayor debilidad.</p>
        </div>
        <div class="card-footer">
          <button class="btn btn-primary start-btn">
            Iniciar
          </button>
        </div>
      </div>

      <!-- Rápido -->
      <div class="simulacro-card glass-panel card-hover stagger-enter" style="animation-delay: 0.1s" @click="startMode('rapido')">
        <div class="card-header">
          <div class="icon-box icon-box-amber">
            <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
              <circle cx="12" cy="12" r="10"></circle>
              <polyline points="12 6 12 12 16 14"></polyline>
            </svg>
          </div>
          <span class="badge badge-amber">10 min</span>
        </div>
        <div class="card-body">
          <h3 class="card-title">Simulacro Rápido ⚡</h3>
          <p class="card-desc">Evaluación corta de preguntas aleatorias de todas las materias. Ideal para comprobar conocimientos rápidos.</p>
        </div>
        <div class="card-footer">
          <button class="btn btn-outline start-btn">
            Iniciar
          </button>
        </div>
      </div>

      <!-- Repaso -->
      <div class="simulacro-card glass-panel card-hover stagger-enter" style="animation-delay: 0.2s" @click="startMode('repaso')">
        <div class="card-header">
          <div class="icon-box icon-box-cyan">
            <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
              <path d="M2 12h4l2-9 5 18 2-9h4"></path>
            </svg>
          </div>
        </div>
        <div class="card-body">
          <h3 class="card-title">Modo Repaso 📖</h3>
          <p class="card-desc">Preguntas enfocadas exclusivamente en reforzar los conceptos de los últimos simulacros realizados.</p>
        </div>
        <div class="card-footer">
          <button class="btn btn-outline start-btn">
            Iniciar
          </button>
        </div>
      </div>

      <!-- Por Materia -->
      <div class="simulacro-card glass-panel card-hover stagger-enter" style="animation-delay: 0.3s" @click="startMode('materia')">
        <div class="card-header">
          <div class="icon-box icon-box-green">
            <svg viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2">
              <rect x="3" y="3" width="18" height="18" rx="2" ry="2"></rect>
              <line x1="3" y1="9" x2="21" y2="9"></line>
              <line x1="9" y1="21" x2="9" y2="9"></line>
            </svg>
          </div>
        </div>
        <div class="card-body">
          <h3 class="card-title">Por Materia 📚</h3>
          <p class="card-desc">Elige una materia específica y ponte a prueba únicamente en sus temas asociados.</p>
        </div>
        <div class="card-footer">
          <button class="btn btn-outline start-btn">
            Iniciar
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router'

const router = useRouter()

function startMode(mode) {
  router.push(`/estudio/${mode}`)
}
</script>

<style scoped>
.simulacros-view {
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

.simulacros-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 20px;
}

.simulacro-card {
  display: flex;
  flex-direction: column;
  padding: 24px;
  cursor: pointer;
  height: 100%;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 20px;
}

.card-body {
  flex-grow: 1;
}

.card-title {
  font-size: 1.1rem;
  font-weight: 600;
  margin-bottom: 8px;
}

.card-desc {
  font-size: 0.875rem;
  color: var(--text-muted);
  line-height: 1.5;
}

.card-footer {
  margin-top: 24px;
  display: flex;
  justify-content: flex-end;
}

.start-btn {
  padding: 8px 24px;
  font-size: 0.875rem;
}

@media (max-width: 640px) {
  .simulacros-grid {
    grid-template-columns: 1fr;
  }
}
</style>
