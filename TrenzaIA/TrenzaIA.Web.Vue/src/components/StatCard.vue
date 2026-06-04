<template>
  <div class="stat-card glass-panel card-hover" :class="[`stagger-enter`]">
    <div class="icon-box" :class="iconClass">
      <slot name="icon">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <rect x="3" y="3" width="18" height="18" rx="2" ry="2"></rect>
        </svg>
      </slot>
    </div>
    <div class="stat-info">
      <p class="stat-label">{{ label }}</p>
      <p class="stat-value count-up">{{ displayValue }}</p>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, onMounted } from 'vue'

const props = defineProps({
  label: { type: String, required: true },
  value: { type: [Number, String], default: 0 },
  iconClass: { type: String, default: 'icon-box-purple' }
})

const displayValue = ref(typeof props.value === 'number' ? 0 : props.value)

function animateCounter(target) {
  if (typeof target !== 'number') {
    displayValue.value = target
    return
  }
  const duration = 800
  const start = 0
  const startTime = performance.now()

  function update(currentTime) {
    const elapsed = currentTime - startTime
    const progress = Math.min(elapsed / duration, 1)
    const eased = 1 - Math.pow(1 - progress, 3)
    displayValue.value = Math.round(start + (target - start) * eased)

    if (progress < 1) {
      requestAnimationFrame(update)
    }
  }
  requestAnimationFrame(update)
}

onMounted(() => {
  animateCounter(props.value)
})

watch(() => props.value, (newVal) => {
  animateCounter(newVal)
})
</script>

<style scoped>
.stat-card {
  display: flex;
  align-items: center;
  gap: 18px;
  padding: 22px 24px;
}

.stat-info {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.stat-label {
  font-size: 0.813rem;
  color: var(--text-secondary);
  font-weight: 500;
}

.stat-value {
  font-family: var(--font-heading);
  font-size: 1.75rem;
  font-weight: 700;
  color: var(--text-primary);
  line-height: 1.1;
}
</style>
