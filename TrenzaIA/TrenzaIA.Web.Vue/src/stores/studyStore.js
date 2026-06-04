import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useStudyStore = defineStore('study', () => {
  // ─── Simulacros ─────────────────────────────────────────────────────────
  const simulacros = ref([])
  const simulacrosLoading = ref(false)

  // ─── Subtemas ───────────────────────────────────────────────────────────
  const subtemas = ref([])
  const subtemasLoading = ref(false)

  // ─── Estudio activo (quiz) ──────────────────────────────────────────────
  const currentQuiz = ref({
    simulacroId: null,
    simulacroNombre: '',
    preguntas: [],
    currentIndex: 0,
    respuestas: [],    // { preguntaId, opcionId, esCorrecta }
    startTime: null,
    endTime: null,
    isFinished: false,
    timeLimit: null,   // null for infinite, else seconds
    timeRemaining: 0,
    timerInterval: null
  })

  // ─── Análisis IA ────────────────────────────────────────────────────────
  const analisisIA = ref(null)
  const analisisLoading = ref(false)

  // ─── Computed ───────────────────────────────────────────────────────────
  const currentQuestion = computed(() => {
    const q = currentQuiz.value
    if (!q.preguntas.length) return null
    return q.preguntas[q.currentIndex] || null
  })

  const quizProgress = computed(() => {
    const q = currentQuiz.value
    if (!q.preguntas.length) return 0
    return Math.round((q.respuestas.length / q.preguntas.length) * 100)
  })

  const quizScore = computed(() => {
    const q = currentQuiz.value
    if (!q.respuestas.length) return 0
    const correctas = q.respuestas.filter(r => r.esCorrecta).length
    return Math.round((correctas / q.respuestas.length) * 100)
  })

  const correctCount = computed(() =>
    currentQuiz.value.respuestas.filter(r => r.esCorrecta).length
  )

  const incorrectCount = computed(() =>
    currentQuiz.value.respuestas.filter(r => !r.esCorrecta).length
  )

  // ─── Actions ────────────────────────────────────────────────────────────
  function startQuiz(simulacroId, simulacroNombre, preguntas, timeLimit = null) {
    if (currentQuiz.value.timerInterval) clearInterval(currentQuiz.value.timerInterval)
    
    currentQuiz.value = {
      simulacroId,
      simulacroNombre,
      preguntas,
      currentIndex: 0,
      respuestas: [],
      startTime: Date.now(),
      endTime: null,
      isFinished: false,
      timeLimit,
      timeRemaining: timeLimit ? timeLimit * 60 : 0, // timeLimit in minutes, converted to seconds
      timerInterval: null
    }

    if (timeLimit) {
      currentQuiz.value.timerInterval = setInterval(() => {
        if (currentQuiz.value.timeRemaining > 0) {
          currentQuiz.value.timeRemaining--
        } else {
          finishQuiz()
        }
      }, 1000)
    }
  }

  function answerQuestion(preguntaId, opcionId, esCorrecta) {
    currentQuiz.value.respuestas.push({ preguntaId, opcionId, esCorrecta })
  }

  function nextQuestion() {
    if (currentQuiz.value.currentIndex < currentQuiz.value.preguntas.length - 1) {
      currentQuiz.value.currentIndex++
    } else {
      finishQuiz()
    }
  }

  function finishQuiz() {
    if (currentQuiz.value.timerInterval) {
      clearInterval(currentQuiz.value.timerInterval)
      currentQuiz.value.timerInterval = null
    }
    currentQuiz.value.endTime = Date.now()
    currentQuiz.value.isFinished = true
  }

  function resetQuiz() {
    if (currentQuiz.value.timerInterval) {
      clearInterval(currentQuiz.value.timerInterval)
    }
    currentQuiz.value = {
      simulacroId: null,
      simulacroNombre: '',
      preguntas: [],
      currentIndex: 0,
      respuestas: [],
      startTime: null,
      endTime: null,
      isFinished: false,
      timeLimit: null,
      timeRemaining: 0,
      timerInterval: null
    }
  }

  return {
    simulacros, simulacrosLoading,
    subtemas, subtemasLoading,
    currentQuiz, currentQuestion, quizProgress, quizScore,
    correctCount, incorrectCount,
    analisisIA, analisisLoading,
    startQuiz, answerQuestion, nextQuestion, finishQuiz, resetQuiz
  }
})
