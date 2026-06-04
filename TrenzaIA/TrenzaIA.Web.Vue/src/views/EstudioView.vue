<template>
  <div class="estudio-view">
    <!-- Configuration Screen -->
    <div v-if="isConfiguring" class="config-container glass-panel scale-pop">
      <div class="config-header">
        <h2>Configurar Simulacro</h2>
        <p>Ajusta las opciones para tu sesión en modo <strong>{{ modeName }}</strong>.</p>
      </div>

      <div class="config-form">
        <div class="config-group">
          <label>Cantidad de Preguntas</label>
          <div class="options-row">
            <button v-for="n in [10, 20, 30, 40]" :key="n"
                    class="btn" :class="questionCount === n ? 'btn-primary' : 'btn-outline'"
                    @click="questionCount = n">
              {{ n }}
            </button>
          </div>
        </div>

        <div v-if="modeId === 'materia'" class="config-group">
          <label>Selecciona una Materia</label>
          <select v-model="selectedMateriaId" class="input-field select-field">
            <option value="" disabled>Elige la materia a estudiar</option>
            <option v-for="mat in availableMaterias" :key="mat.id" :value="mat.id">
              {{ mat.nombre }}
            </option>
          </select>
        </div>

        <div class="config-group">
          <label>Temporizador</label>
          <div class="options-row">
            <button class="btn" :class="timeLimit === null ? 'btn-primary' : 'btn-outline'"
                    @click="timeLimit = null">
              Sin Límite
            </button>
            <button class="btn" :class="timeLimit === 15 ? 'btn-primary' : 'btn-outline'"
                    @click="timeLimit = 15">
              15 Min
            </button>
            <button class="btn" :class="timeLimit === 30 ? 'btn-primary' : 'btn-outline'"
                    @click="timeLimit = 30">
              30 Min
            </button>
            <button class="btn" :class="timeLimit === 60 ? 'btn-primary' : 'btn-outline'"
                    @click="timeLimit = 60">
              60 Min
            </button>
          </div>
        </div>

        <button class="btn btn-primary start-btn-large" @click="startQuizConfigured" :disabled="loading">
          <span v-if="!loading">Comenzar Simulacro</span>
          <span v-else>Preparando IA...</span>
        </button>
      </div>
    </div>

    <!-- Loading -->
    <LoadingSpinner v-else-if="loading" text="Generando preguntas adaptativas..." />

    <!-- Quiz Active -->
    <template v-else-if="!study.currentQuiz.isFinished && currentQuestion">
      <!-- Progress Bar and Info -->
      <div class="quiz-header">
        <div class="quiz-info">
          <div class="quiz-badges">
            <span class="badge badge-purple">{{ study.currentQuiz.simulacroNombre }}</span>
            <span v-if="study.currentQuiz.timeLimit" class="badge timer-badge" :class="{'time-warning': study.currentQuiz.timeRemaining < 60}">
              ⏱ {{ formattedTime }}
            </span>
          </div>
          <span class="quiz-counter">{{ study.currentQuiz.currentIndex + 1 }} / {{ study.currentQuiz.preguntas.length }}</span>
        </div>
        <div class="progress-bar-track">
          <div class="progress-bar-fill progress-fill" :style="{ width: study.quizProgress + '%' }"></div>
        </div>
      </div>

      <!-- Question -->
      <QuestionCard
        ref="questionCardRef"
        :key="currentQuestion.id"
        :pregunta="currentQuestion"
        :opciones="currentOpciones"
        :questionNumber="study.currentQuiz.currentIndex + 1"
        :subtema="currentQuestion.subtema?.nombre || ''"
        :isLast="study.currentQuiz.currentIndex === study.currentQuiz.preguntas.length - 1"
        @answer="handleAnswer"
        @next="handleNext"
      />
    </template>

    <!-- Quiz Finished -->
    <div v-else-if="study.currentQuiz.isFinished" class="results-container">
      <div class="results-card glass-panel scale-pop">
        <div class="results-header">
          <h2>🎉 ¡Simulacro Completado!</h2>
          <p>{{ study.currentQuiz.simulacroNombre }}</p>
        </div>

        <div class="results-ring">
          <ProgressRing :percent="study.quizScore" :size="150" :strokeWidth="10" label="Aciertos" />
        </div>

        <div class="results-stats">
          <div class="result-stat correct">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
              <polyline points="20 6 9 17 4 12"></polyline>
            </svg>
            <span>{{ study.correctCount }} Correctas</span>
          </div>
          <div class="result-stat incorrect">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
              <line x1="18" y1="6" x2="6" y2="18"></line>
              <line x1="6" y1="6" x2="18" y2="18"></line>
            </svg>
            <span>{{ study.incorrectCount }} Incorrectas</span>
          </div>
          <div class="result-stat total">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
              <circle cx="12" cy="12" r="10"></circle>
              <path d="M9.09 9a3 3 0 0 1 5.83 1c0 2-3 3-3 3"></path>
              <line x1="12" y1="17" x2="12.01" y2="17"></line>
            </svg>
            <span>{{ study.currentQuiz.preguntas.length }} Total</span>
          </div>
        </div>

        <div class="results-message glass-panel-sm" :class="messageClass">
          <p>{{ resultMessage }}</p>
        </div>

        <div class="results-actions">
          <button class="btn btn-primary" @click="isConfiguring = true; study.resetQuiz()">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
              <polyline points="23 4 23 10 17 10"></polyline>
              <path d="M20.49 15a9 9 0 1 1-2.12-9.36L23 10"></path>
            </svg>
            Repetir
          </button>
          <router-link to="/simulacros" class="btn btn-secondary">
            Volver a Simulacros
          </router-link>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch, onUnmounted } from 'vue'
import { useRoute } from 'vue-router'
import { useApi } from '@/composables/useApi'
import { useStudyStore } from '@/stores/studyStore'
import { useAuthStore } from '@/stores/authStore'
import QuestionCard from '@/components/QuestionCard.vue'
import ProgressRing from '@/components/ProgressRing.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'

const route = useRoute()
const api = useApi()
const study = useStudyStore()
const auth = useAuthStore()

const loading = ref(false)
const questionCardRef = ref(null)
const currentOpciones = ref([])
const isConfiguring = ref(true)

const questionCount = ref(10)
const timeLimit = ref(null)
const selectedMateriaId = ref('')
const availableMaterias = ref([])

const modeId = computed(() => route.params.simulacroId)
const modeName = computed(() => {
  if (modeId.value === 'general') return 'Simulacro General (IA)'
  if (modeId.value === 'rapido') return 'Simulacro Rápido'
  if (modeId.value === 'repaso') return 'Modo Repaso'
  if (modeId.value === 'materia') return 'Por Materia'
  return 'Simulacro'
})

const currentQuestion = computed(() => study.currentQuestion)

const formattedTime = computed(() => {
  const t = study.currentQuiz.timeRemaining
  const m = Math.floor(t / 60).toString().padStart(2, '0')
  const s = (t % 60).toString().padStart(2, '0')
  return `${m}:${s}`
})

const resultMessage = computed(() => {
  const score = study.quizScore
  if (score >= 90) return '🏆 ¡Excelente! Dominas este tema a la perfección.'
  if (score >= 70) return '👏 ¡Muy bien! Tienes un buen nivel de dominio.'
  if (score >= 50) return '📚 Buen intento. Sigue practicando para mejorar.'
  return '💪 No te rindas. Revisa los temas y vuelve a intentarlo.'
})

const messageClass = computed(() => {
  const score = study.quizScore
  if (score >= 70) return 'message-success'
  if (score >= 50) return 'message-warning'
  return 'message-danger'
})

async function startQuizConfigured() {
  loading.value = true
  isConfiguring.value = false

  try {
    let preguntas = []
    
    // Generar simulacro basado en el modo
    if (modeId.value === 'general') {
      // 1. Obtener debilidades de la Red Neuronal
      const estId = auth.user?.id || 1
      const analisis = await api.analizarDesventajas(estId)
      
      if (analisis && analisis.desventajas && analisis.desventajas.length > 0) {
        // Distribuir cantidad de preguntas entre los subtemas más débiles
        const subtemas = analisis.desventajas.slice(0, 3) // Tomar hasta 3 top
        const qsPerSubtema = Math.floor(questionCount.value / subtemas.length)
        
        for (const sub of subtemas) {
          const fetched = await api.getPreguntasRandomBySubtema(sub.subtemaId, qsPerSubtema)
          if (fetched) preguntas.push(...fetched)
        }
      }
    } 
    
    // Si es modo por materia
    else if (modeId.value === 'materia' && selectedMateriaId.value) {
      const allPreguntas = await api.get('Pregunta') || []
      const subtemas = await api.get('Subtema') || []
      const validSubtemas = subtemas.filter(s => s.materiaId === selectedMateriaId.value).map(s => s.id)
      
      const pFiltradas = allPreguntas.filter(p => validSubtemas.includes(p.subtemaId))
      pFiltradas.sort(() => Math.random() - 0.5)
      preguntas = pFiltradas.slice(0, questionCount.value)
    }
    
    // Fallback o si es modo rapido / repaso
    else if (modeId.value === 'rapido' || modeId.value === 'repaso') {
      const fetched = await api.getPreguntasByCarrera(auth.user.id, questionCount.value)
      if (fetched) preguntas = fetched
    }

    // Fallback inteligente si la IA o la materia fallaron
    if (!preguntas || preguntas.length === 0) {
      console.warn("Fallo el simulacro específico, recurriendo a preguntas aleatorias de la carrera.")
      const fetched = await api.getPreguntasByCarrera(auth.user.id, questionCount.value)
      
      if (fetched && fetched.length > 0) {
        preguntas = fetched
      } else {
        preguntas = Array.from({ length: questionCount.value }).map((_, i) => ({
          id: i + 1, 
          enunciado: `Pregunta de prueba generada #${i + 1}. Base de datos vacía.`, 
          subtema: { nombre: 'Aleatorio' }
        }))
      }
    }

    // Cargar opciones para las preguntas
    for (const p of preguntas) {
      if (!p.opciones) {
        const opts = await api.getOpcionesByPregunta(p.id)
        p.opciones = opts || [
          { id: p.id * 10 + 1, texto: 'Opción A correcta', esCorrecta: true, preguntaId: p.id },
          { id: p.id * 10 + 2, texto: 'Opción B', esCorrecta: false, preguntaId: p.id },
          { id: p.id * 10 + 3, texto: 'Opción C', esCorrecta: false, preguntaId: p.id },
          { id: p.id * 10 + 4, texto: 'Opción D', esCorrecta: false, preguntaId: p.id }
        ]
      }
      // Shuffle opciones
      p.opciones.sort(() => Math.random() - 0.5)
    }

    // Shuffle questions
    preguntas.sort(() => Math.random() - 0.5)

    study.startQuiz(modeId.value, modeName.value, preguntas, timeLimit.value)
    loadCurrentOpciones()
  } catch (err) {
    console.error('Error generando simulacro:', err)
  } finally {
    loading.value = false
  }
}

function loadCurrentOpciones() {
  const q = study.currentQuestion
  if (q && q.opciones) {
    currentOpciones.value = q.opciones
  }
}

function handleAnswer(answer) {
  study.answerQuestion(answer.preguntaId, answer.opcionId, answer.esCorrecta)
}

function handleNext() {
  study.nextQuestion()
  loadCurrentOpciones()
}

// Watch for question changes
watch(() => study.currentQuiz.currentIndex, () => {
  loadCurrentOpciones()
})

import { onMounted } from 'vue'

onMounted(async () => {
  if (modeId.value === 'materia') {
    try {
      const user = await api.getUsuario(auth.user?.id)
      const materias = await api.get('Materia') || []
      if (user && user.carreraId) {
        availableMaterias.value = materias.filter(m => m.carreraId === user.carreraId || m.carreraId === 1)
      } else {
        availableMaterias.value = materias
      }
      if (availableMaterias.value.length > 0) {
        selectedMateriaId.value = availableMaterias.value[0].id
      }
    } catch (e) {
      console.error(e)
    }
  }
})

onUnmounted(() => {
  if (study.currentQuiz.timerInterval) {
    clearInterval(study.currentQuiz.timerInterval)
  }
})
</script>

<style scoped>
.estudio-view {
  display: flex;
  flex-direction: column;
  gap: 24px;
  align-items: center;
  width: 100%;
}

/* Config UI */
.config-container {
  max-width: 500px;
  width: 100%;
  padding: 40px;
  display: flex;
  flex-direction: column;
  gap: 30px;
}

.config-header h2 {
  font-size: 1.5rem;
  margin-bottom: 8px;
}
.config-header p {
  color: var(--text-secondary);
}

.config-form {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.config-group label {
  font-size: 0.938rem;
  font-weight: 600;
  margin-bottom: 12px;
  display: block;
}

.options-row {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}
.options-row .btn {
  flex: 1;
  min-width: 80px;
}

.start-btn-large {
  margin-top: 10px;
  padding: 14px;
  font-size: 1.05rem;
}

/* Quiz Header */
.quiz-header {
  width: 100%;
  max-width: 720px;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.quiz-info {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.quiz-badges {
  display: flex;
  align-items: center;
  gap: 10px;
}

.timer-badge {
  background: var(--bg-secondary);
  color: var(--text-primary);
  font-family: var(--font-heading);
  letter-spacing: 1px;
}
.time-warning {
  background: rgba(239, 68, 68, 0.1);
  color: var(--accent-red);
  animation: pulse 1s infinite;
}

@keyframes pulse {
  0% { opacity: 1; }
  50% { opacity: 0.6; }
  100% { opacity: 1; }
}

.quiz-counter {
  font-family: var(--font-heading);
  font-size: 0.875rem;
  font-weight: 600;
  color: var(--text-secondary);
}

.progress-bar-track {
  width: 100%;
  height: 6px;
  background: var(--bg-input);
  border-radius: var(--radius-full);
  overflow: hidden;
}

.progress-bar-fill {
  height: 100%;
  background: var(--gradient-primary);
  border-radius: var(--radius-full);
}

/* Results */
.results-container {
  width: 100%;
  display: flex;
  justify-content: center;
}

.results-card {
  max-width: 520px;
  width: 100%;
  padding: 40px;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 28px;
  text-align: center;
}

.results-header h2 {
  font-size: 1.5rem;
  margin-bottom: 4px;
}
.results-header p {
  color: var(--text-secondary);
}

.results-ring {
  padding: 16px 0;
}

.results-stats {
  display: flex;
  gap: 24px;
  flex-wrap: wrap;
  justify-content: center;
}

.result-stat {
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 600;
  font-size: 0.938rem;
}
.result-stat svg {
  width: 20px;
  height: 20px;
}
.result-stat.correct { color: var(--accent-green); }
.result-stat.incorrect { color: var(--accent-red); }
.result-stat.total { color: var(--text-secondary); }

.results-message {
  padding: 16px 24px;
  border-radius: var(--radius-md);
  width: 100%;
}
.results-message p {
  font-size: 0.938rem;
  text-align: center;
}
.message-success { border-color: rgba(16, 185, 129, 0.3); }
.message-success p { color: var(--accent-green); }
.message-warning { border-color: rgba(245, 158, 11, 0.3); }
.message-warning p { color: var(--accent-amber); }
.message-danger { border-color: rgba(239, 68, 68, 0.3); }
.message-danger p { color: var(--accent-red); }

.results-actions {
  display: flex;
  gap: 12px;
  flex-wrap: wrap;
  justify-content: center;
}

@media (max-width: 640px) {
  .results-card, .config-container {
    padding: 24px;
  }
  .results-stats {
    gap: 16px;
  }
}
</style>
