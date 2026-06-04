<template>
  <div class="desventaja-chart">
    <div
      v-for="(item, index) in items"
      :key="item.subtemaId || index"
      class="chart-row stagger-enter"
    >
      <div class="chart-label">
        <span class="chart-name">{{ item.nombreSubtema }}</span>
        <span class="badge" :class="getBadgeClass(item.nivelDominio)">{{ item.nivelDominio }}</span>
      </div>
      <div class="chart-bar-track">
        <div
          class="chart-bar-fill progress-fill"
          :class="getBarClass(item.puntajeDesventaja)"
          :style="{ width: (item.puntajeDesventaja * 100) + '%' }"
        ></div>
      </div>
      <span class="chart-value">{{ Math.round(item.puntajeDesventaja * 100) }}%</span>
    </div>
  </div>
</template>

<script setup>
defineProps({
  items: { type: Array, default: () => [] }
})

function getBadgeClass(nivel) {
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

function getBarClass(score) {
  if (score >= 0.75) return 'bar-critical'
  if (score >= 0.55) return 'bar-low'
  if (score >= 0.40) return 'bar-medium'
  if (score >= 0.20) return 'bar-good'
  return 'bar-excellent'
}
</script>

<style scoped>
.desventaja-chart {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.chart-row {
  display: flex;
  align-items: center;
  gap: 14px;
}

.chart-label {
  display: flex;
  flex-direction: column;
  gap: 4px;
  width: 160px;
  flex-shrink: 0;
}

.chart-name {
  font-size: 0.875rem;
  font-weight: 500;
  color: var(--text-primary);
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.chart-bar-track {
  flex: 1;
  height: 10px;
  background: var(--bg-input);
  border-radius: var(--radius-full);
  overflow: hidden;
}

.chart-bar-fill {
  height: 100%;
  border-radius: var(--radius-full);
  min-width: 4px;
}

.bar-critical { background: var(--gradient-danger); }
.bar-low      { background: linear-gradient(90deg, #f59e0b, #ef4444); }
.bar-medium   { background: var(--gradient-warm); }
.bar-good     { background: var(--gradient-cyan); }
.bar-excellent { background: var(--gradient-success); }

.chart-value {
  font-family: var(--font-heading);
  font-size: 0.875rem;
  font-weight: 600;
  color: var(--text-secondary);
  width: 48px;
  text-align: right;
  flex-shrink: 0;
}

@media (max-width: 640px) {
  .chart-label {
    width: 100px;
  }
  .chart-row {
    gap: 8px;
  }
}
</style>
