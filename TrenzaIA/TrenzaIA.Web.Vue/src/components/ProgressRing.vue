<template>
  <div class="progress-ring-container">
    <svg :width="size" :height="size" class="progress-svg">
      <circle
        class="ring-bg"
        :cx="center"
        :cy="center"
        :r="radius"
        fill="none"
        :stroke-width="strokeWidth"
      />
      <circle
        class="ring-fill"
        :cx="center"
        :cy="center"
        :r="radius"
        fill="none"
        :stroke-width="strokeWidth"
        :stroke-dasharray="circumference"
        :stroke-dashoffset="offset"
        stroke-linecap="round"
        :style="{ stroke: color }"
      />
    </svg>
    <div class="ring-label">
      <span class="ring-value">{{ displayPercent }}%</span>
      <span v-if="label" class="ring-sublabel">{{ label }}</span>
    </div>
  </div>
</template>

<script setup>
import { computed, ref, watch, onMounted } from 'vue'

const props = defineProps({
  percent: { type: Number, default: 0 },
  size: { type: Number, default: 120 },
  strokeWidth: { type: Number, default: 8 },
  color: { type: String, default: '' },
  label: { type: String, default: '' }
})

const center = computed(() => props.size / 2)
const radius = computed(() => (props.size - props.strokeWidth) / 2)
const circumference = computed(() => 2 * Math.PI * radius.value)
const offset = computed(() => circumference.value - (animatedPercent.value / 100) * circumference.value)

const animatedPercent = ref(0)
const displayPercent = ref(0)

const color = computed(() => {
  if (props.color) return props.color
  const p = props.percent
  if (p >= 80) return 'var(--accent-green)'
  if (p >= 60) return 'var(--accent-cyan)'
  if (p >= 40) return 'var(--accent-amber)'
  return 'var(--accent-red)'
})

function animateTo(target) {
  const duration = 1000
  const start = animatedPercent.value
  const startTime = performance.now()

  function update(now) {
    const elapsed = now - startTime
    const progress = Math.min(elapsed / duration, 1)
    const eased = 1 - Math.pow(1 - progress, 3)
    const current = start + (target - start) * eased
    animatedPercent.value = current
    displayPercent.value = Math.round(current)
    if (progress < 1) requestAnimationFrame(update)
  }
  requestAnimationFrame(update)
}

onMounted(() => animateTo(props.percent))
watch(() => props.percent, (v) => animateTo(v))
</script>

<style scoped>
.progress-ring-container {
  position: relative;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.progress-svg {
  transform: rotate(-90deg);
}

.ring-bg {
  stroke: var(--border-glass);
}

.ring-fill {
  transition: stroke-dashoffset 0.6s cubic-bezier(0.16, 1, 0.3, 1);
}

.ring-label {
  position: absolute;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 2px;
}

.ring-value {
  font-family: var(--font-heading);
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--text-primary);
}

.ring-sublabel {
  font-size: 0.688rem;
  color: var(--text-muted);
  text-transform: uppercase;
  letter-spacing: 0.05em;
}
</style>
