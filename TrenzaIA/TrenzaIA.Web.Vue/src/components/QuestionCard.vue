<template>
  <div class="question-card glass-panel" :class="{ 'answered': hasAnswered }">
    <!-- Question Header -->
    <div class="question-header">
      <span class="badge badge-purple">Pregunta {{ questionNumber }}</span>
      <span v-if="subtema" class="badge badge-cyan">{{ subtema }}</span>
    </div>

    <!-- Question Body -->
    <div class="question-body">
      <h3 class="question-text">{{ pregunta.enunciado }}</h3>
    </div>

    <!-- Options -->
    <div class="options-list">
      <button
        v-for="(opcion, index) in opciones"
        :key="opcion.id"
        class="option-btn"
        :class="getOptionClass(opcion)"
        :disabled="hasAnswered"
        @click="selectOption(opcion)"
      >
        <span class="option-letter">{{ letters[index] }}</span>
        <span class="option-text">{{ opcion.texto }}</span>
        <span v-if="hasAnswered && opcion.esCorrecta" class="option-feedback correct-icon">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3">
            <polyline points="20 6 9 17 4 12"></polyline>
          </svg>
        </span>
        <span v-if="hasAnswered && selectedId === opcion.id && !opcion.esCorrecta" class="option-feedback incorrect-icon">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3">
            <line x1="18" y1="6" x2="6" y2="18"></line>
            <line x1="6" y1="6" x2="18" y2="18"></line>
          </svg>
        </span>
      </button>
    </div>

    <!-- Feedback -->
    <div v-if="hasAnswered" class="feedback-box stagger-enter" :class="isCorrect ? 'feedback-correct' : 'feedback-incorrect'">
      <h4>{{ isCorrect ? '¡Respuesta Correcta! 🎉' : 'Respuesta Incorrecta 😕' }}</h4>
      <p>
        La opción correcta era la <strong>{{ correctOptionLetter }}</strong>. 
        <br/><span class="justification-text">{{ pregunta.justificacion || 'Asegúrate de repasar bien los conceptos clave de este tema para dominarlo por completo.' }}</span>
      </p>
    </div>

    <!-- Continue Button -->
    <div v-if="hasAnswered" class="question-footer">
      <button class="btn btn-primary" @click="$emit('next')">
        {{ isLast ? 'Ver Resultados' : 'Siguiente' }}
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <line x1="5" y1="12" x2="19" y2="12"></line>
          <polyline points="12 5 19 12 12 19"></polyline>
        </svg>
      </button>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'

const props = defineProps({
  pregunta: { type: Object, required: true },
  opciones: { type: Array, required: true },
  questionNumber: { type: Number, default: 1 },
  subtema: { type: String, default: '' },
  isLast: { type: Boolean, default: false }
})

const emit = defineEmits(['answer', 'next'])

const letters = ['A', 'B', 'C', 'D', 'E', 'F']
const selectedId = ref(null)
const hasAnswered = ref(false)

const isCorrect = computed(() => {
  if (!hasAnswered.value || !selectedId.value) return false
  const selectedOpt = props.opciones.find(o => o.id === selectedId.value)
  return selectedOpt ? selectedOpt.esCorrecta : false
})

const correctOptionLetter = computed(() => {
  const correctIndex = props.opciones.findIndex(o => o.esCorrecta)
  return correctIndex >= 0 ? letters[correctIndex] : 'A'
})

function selectOption(opcion) {
  if (hasAnswered.value) return
  selectedId.value = opcion.id
  hasAnswered.value = true
  emit('answer', {
    preguntaId: props.pregunta.id,
    opcionId: opcion.id,
    esCorrecta: opcion.esCorrecta
  })
}

function getOptionClass(opcion) {
  if (!hasAnswered.value) return ''
  if (opcion.esCorrecta) return 'option-correct'
  if (selectedId.value === opcion.id && !opcion.esCorrecta) return 'option-incorrect'
  return 'option-dimmed'
}

// Reset when question changes
function reset() {
  selectedId.value = null
  hasAnswered.value = false
}

defineExpose({ reset })
</script>

<style scoped>
.question-card {
  padding: 32px;
  max-width: 720px;
  width: 100%;
  margin: 0 auto;
  animation: staggerIn 0.5s cubic-bezier(0.16, 1, 0.3, 1) backwards;
}

.question-header {
  display: flex;
  gap: 8px;
  margin-bottom: 20px;
  flex-wrap: wrap;
}

.question-text {
  font-size: 1.2rem;
  font-weight: 600;
  line-height: 1.6;
  margin-bottom: 28px;
  color: var(--text-primary);
}

.options-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.option-btn {
  display: flex;
  align-items: center;
  gap: 14px;
  padding: 16px 20px;
  background: var(--bg-input);
  border: 1.5px solid var(--border-glass);
  border-radius: var(--radius-lg);
  cursor: pointer;
  transition: all var(--transition-normal);
  font-family: var(--font-body);
  font-size: 0.938rem;
  color: var(--text-primary);
  text-align: left;
  width: 100%;
}
.option-btn:hover:not(:disabled) {
  border-color: var(--accent-primary);
  background: var(--accent-primary-soft);
  transform: translateX(4px);
}

.option-letter {
  width: 32px;
  height: 32px;
  border-radius: var(--radius-sm);
  background: var(--bg-glass);
  border: 1px solid var(--border-glass);
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 700;
  font-size: 0.813rem;
  flex-shrink: 0;
  transition: all var(--transition-normal);
}

.option-btn:hover:not(:disabled) .option-letter {
  background: var(--accent-primary);
  color: white;
  border-color: var(--accent-primary);
}

.option-text {
  flex: 1;
  line-height: 1.4;
}

.option-feedback {
  width: 24px;
  height: 24px;
  flex-shrink: 0;
}
.option-feedback svg {
  width: 100%;
  height: 100%;
}
.correct-icon { color: var(--accent-green); }
.incorrect-icon { color: var(--accent-red); }

/* ─── States ───────────────────────────────────────────────────────────────── */
.option-correct {
  border-color: var(--accent-green) !important;
  background: rgba(16, 185, 129, 0.1) !important;
}
.option-correct .option-letter {
  background: var(--accent-green);
  color: white;
  border-color: var(--accent-green);
}

.option-incorrect {
  border-color: var(--accent-red) !important;
  background: rgba(239, 68, 68, 0.1) !important;
  animation: shake 0.5s cubic-bezier(0.36, 0.07, 0.19, 0.97);
}
.option-incorrect .option-letter {
  background: var(--accent-red);
  color: white;
  border-color: var(--accent-red);
}

.option-dimmed {
  opacity: 0.4;
}

/* Feedback Box */
.feedback-box {
  margin-top: 24px;
  padding: 20px;
  border-radius: var(--radius-md);
  border-left: 4px solid transparent;
}

.feedback-box h4 {
  font-size: 1.1rem;
  font-weight: 700;
  margin-bottom: 8px;
}

.feedback-box p {
  font-size: 0.95rem;
  line-height: 1.5;
  color: var(--text-secondary);
}

.justification-text {
  display: inline-block;
  margin-top: 6px;
  font-style: italic;
  opacity: 0.9;
}

.feedback-correct {
  background: rgba(16, 185, 129, 0.1);
  border-left-color: var(--accent-green);
}
.feedback-correct h4 {
  color: var(--accent-green);
}

.feedback-incorrect {
  background: rgba(239, 68, 68, 0.1);
  border-left-color: var(--accent-red);
}
.feedback-incorrect h4 {
  color: var(--accent-red);
}

.question-footer {
  display: flex;
  justify-content: flex-end;
  margin-top: 24px;
  animation: staggerIn 0.3s ease backwards;
}

@keyframes staggerIn {
  from { opacity: 0; transform: translateY(16px); }
  to   { opacity: 1; transform: translateY(0); }
}

@keyframes shake {
  10%, 90% { transform: translateX(-1px); }
  20%, 80% { transform: translateX(2px); }
  30%, 50%, 70% { transform: translateX(-3px); }
  40%, 60% { transform: translateX(3px); }
}

@media (max-width: 640px) {
  .question-card {
    padding: 20px;
  }
  .option-btn {
    padding: 14px 16px;
  }
}
</style>
