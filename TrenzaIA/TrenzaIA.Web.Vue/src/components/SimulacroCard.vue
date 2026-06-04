<template>
  <div class="simulacro-card glass-panel card-hover stagger-enter" @click="$emit('start', simulacro)">
    <div class="card-header">
      <div class="icon-box" :class="iconColor">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path>
          <polyline points="14 2 14 8 20 8"></polyline>
          <line x1="16" y1="13" x2="8" y2="13"></line>
          <line x1="16" y1="17" x2="8" y2="17"></line>
        </svg>
      </div>
      <span v-if="simulacro.materia" class="badge" :class="badgeColor">{{ simulacro.materia?.nombre || 'General' }}</span>
    </div>
    <div class="card-body">
      <h3>{{ simulacro.nombre || 'Simulacro' }}</h3>
      <p>{{ simulacro.descripcion || 'Pon a prueba tus conocimientos' }}</p>
    </div>
    <div class="card-footer">
      <button class="btn btn-primary btn-sm" @click.stop="$emit('start', simulacro)">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <polygon points="5 3 19 12 5 21 5 3"></polygon>
        </svg>
        Iniciar
      </button>
    </div>
  </div>
</template>

<script setup>
defineProps({
  simulacro: { type: Object, required: true },
  iconColor: { type: String, default: 'icon-box-purple' },
  badgeColor: { type: String, default: 'badge-purple' }
})

defineEmits(['start'])
</script>

<style scoped>
.simulacro-card {
  display: flex;
  flex-direction: column;
  gap: 16px;
  padding: 24px;
  position: relative;
  overflow: hidden;
}

.simulacro-card::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 3px;
  background: var(--gradient-primary);
  opacity: 0;
  transition: opacity var(--transition-normal);
}

.simulacro-card:hover::before {
  opacity: 1;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.card-body h3 {
  font-size: 1.1rem;
  margin-bottom: 6px;
}

.card-body p {
  font-size: 0.875rem;
  color: var(--text-secondary);
  line-height: 1.5;
}

.card-footer {
  margin-top: auto;
  display: flex;
  justify-content: flex-end;
}
</style>
