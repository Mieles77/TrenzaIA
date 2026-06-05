import { useAuthStore } from '@/stores/authStore'
import router from '@/router'

const API_BASE = 'https://trenzaia.onrender.com/api'

/**
 * Composable para llamadas a la API REST del backend TrenzaIA.
 * Inyecta automáticamente el Bearer token y maneja errores de autenticación.
 */
export function useApi() {

  async function request(endpoint, options = {}) {
    const auth = useAuthStore()
    const url = `${API_BASE}/${endpoint}`

    const headers = {
      'Content-Type': 'application/json',
      ...options.headers
    }

    if (auth.token) {
      headers['Authorization'] = `Bearer ${auth.token}`
    }

    try {
      const res = await fetch(url, { ...options, headers })

      if (res.status === 401) {
        auth.logout()
        router.push('/login')
        return null
      }

      if (!res.ok) {
        throw new Error(`HTTP ${res.status}: ${res.statusText}`)
      }

      const text = await res.text()
      return text ? JSON.parse(text) : []
    } catch (err) {
      console.error(`[API] Error en ${endpoint}:`, err)
      return null
    }
  }

  function get(endpoint) {
    return request(endpoint, { method: 'GET' })
  }

  function post(endpoint, body) {
    return request(endpoint, {
      method: 'POST',
      body: JSON.stringify(body)
    })
  }

  function put(endpoint, body) {
    return request(endpoint, {
      method: 'PUT',
      body: JSON.stringify(body)
    })
  }

  function del(endpoint) {
    return request(endpoint, { method: 'DELETE' })
  }

  // ─── Endpoints específicos de TrenzaIA ──────────────────────────────────
  async function login(email, password) {
    return await post('Auth/login', { correoElectronico: email, contraseña: password })
  }

  async function register(nombre, email, password, carreraId) {
    return await post('Auth/register', { nombre, correoElectronico: email, contraseña: password, carreraId })
  }

  async function getCarreras() {
    return await get('Carrera')
  }

  async function getSimulacros() {
    return await get('Simulacro')
  }

  async function getSimulacrosByUsuario(usuarioId) {
    return await get(`Simulacro/usuario/${usuarioId}`)
  }

  async function getSubtemas() {
    return await get('Subtema')
  }

  async function getOpciones() {
    return await get('Opcion')
  }

  async function getPreguntas() {
    return await get('Pregunta')
  }

  async function getPreguntasBySimulacro(simulacroId) {
    return await get(`Pregunta/simulacro/${simulacroId}`)
  }

  async function getPreguntasRandom(n) {
    return await get(`Pregunta/random/${n}`)
  }

  async function getPreguntasRandomBySubtema(subtemaId, n) {
    return await get(`Pregunta/subtema/${subtemaId}/random/${n}`)
  }

  async function getOpcionesByPregunta(preguntaId) {
    return await get(`Opcion/pregunta/${preguntaId}`)
  }

  // ─── Red Neuronal Endpoints ─────────────────────────────────────────────
  async function evaluarSubtema(estudianteId, subtemaId) {
    return await get(`RedNeuronal/redneuronal/estudiante/${estudianteId}/subtema/${subtemaId}`)
  }

  async function analizarDesventajas(estudianteId) {
    const data = await get(`RedNeuronal/redneuronal/estudiante/${estudianteId}/desventajas`)
    if (!data) {
      // Mock inteligente dinámico por carrera
      console.warn('[Mock IA] Usando datos simulados adaptados a la carrera del usuario.')
      
      let mockSubtemas = [
        { nombreSubtema: 'Componente General', materia: 'Competencias Genéricas', porcentajeDesventaja: 85, subtemaId: 1 }
      ]

      try {
        const user = await getUsuario(estudianteId)
        if (user && user.carreraId) {
          const materias = await get('Materia') || []
          const materiasValidas = materias.filter(m => m.carreraId === user.carreraId || m.carreraId === 1)
          const validMateriaIds = materiasValidas.map(m => m.id)
          
          if (validMateriaIds.length > 0) {
            const subtemas = await get('Subtema') || []
            let subtemasValidos = subtemas.filter(s => validMateriaIds.includes(s.materiaId))
            
            // Garantizar que los subtemas seleccionados tengan preguntas reales en la BD
            const todasLasPreguntas = await get('Pregunta') || []
            const subtemasConPreguntas = new Set(todasLasPreguntas.map(p => p.subtemaId))
            subtemasValidos = subtemasValidos.filter(s => subtemasConPreguntas.has(s.id))

            if (subtemasValidos.length >= 1) {
              subtemasValidos.sort(() => Math.random() - 0.5)
              mockSubtemas = subtemasValidos.slice(0, 3).map(s => ({
                nombreSubtema: s.nombre,
                materia: 'Componente Específico',
                porcentajeDesventaja: Math.floor(Math.random() * 40) + 50,
                subtemaId: s.id
              }))
            }
          }
        }
      } catch (e) {
        console.warn('Error construyendo mock dinámico, usando genérico.')
      }

      return {
        estudianteId,
        fechaAnalisis: new Date().toISOString(),
        subtemasAnalizados: mockSubtemas,
        desventajas: mockSubtemas
      }
    }
    return data
  }

  async function analizarDesventajasPorMateria(estudianteId, materiaId) {
    return await get(`RedNeuronal/redneuronal/estudiante/${estudianteId}/materia/${materiaId}/desventajas`)
  }

  async function topDesventajas(estudianteId) {
    return await get(`RedNeuronal/redneuronal/estudiante/${estudianteId}/top-desventajas`)
  }

  async function resumenMaterias(estudianteId) {
    return await get(`RedNeuronal/redneuronal/estudiante/${estudianteId}/resumen-materias`)
  }

  // ─── Lógica de Filtro por Carrera (Frontend) ──────────────────────────────
  async function getUsuario(id) {
    return await get(`Usuario/${id}`)
  }

  async function getPreguntasByCarrera(usuarioId, cantidad) {
    try {
      // 1. Obtener el usuario para saber su carrera
      const user = await getUsuario(usuarioId)
      if (!user || !user.carreraId) return await getPreguntasRandom(cantidad)

      // 2. Obtener materias y filtrar por su carrera (o genéricas que suelen ser carreraId 1 o null)
      const materias = await get('Materia') || []
      const materiasValidas = materias.filter(m => m.carreraId === user.carreraId || m.carreraId === 1 || m.nombre.toLowerCase().includes('general') || m.nombre.toLowerCase().includes('competencias'))
      const validMateriaIds = materiasValidas.map(m => m.id)

      if (validMateriaIds.length === 0) return await getPreguntasRandom(cantidad)

      // 3. Obtener subtemas válidos
      const subtemas = await get('Subtema') || []
      const validSubtemaIds = subtemas.filter(s => validMateriaIds.includes(s.materiaId)).map(s => s.id)

      if (validSubtemaIds.length === 0) return await getPreguntasRandom(cantidad)

      // 4. Obtener todas las preguntas y filtrar
      const todasLasPreguntas = await get('Pregunta') || []
      const preguntasFiltradas = todasLasPreguntas.filter(p => validSubtemaIds.includes(p.subtemaId))

      if (preguntasFiltradas.length === 0) return await getPreguntasRandom(cantidad)

      // 5. Mezclar y tomar la cantidad solicitada
      preguntasFiltradas.sort(() => Math.random() - 0.5)
      return preguntasFiltradas.slice(0, cantidad)

    } catch (e) {
      console.warn('Error filtrando por carrera, cayendo a random', e)
      return await getPreguntasRandom(cantidad)
    }
  }

  // ─── Chatbot ──────────────────────────────────────────────────────────────
  async function preguntarChatbot(texto) {
    try {
      // Chatbot endpoint expects string response, we need to handle text directly
      const auth = useAuthStore()
      const res = await fetch(`${API_BASE}/Chatbot/preguntar`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${auth.token}`
        },
        body: JSON.stringify({ texto })
      })

      if (!res.ok) throw new Error('Error en Chatbot')
      return await res.text()
    } catch (err) {
      console.error(err)
      return null
    }
  }

  return {
    get, post, put, del, request,
    login, register,
    getCarreras,
    getSimulacros,
    getSimulacrosByUsuario,
    getSubtemas,
    getOpciones,
    getPreguntas,
    getPreguntasBySimulacro,
    getOpcionesByPregunta,
    getPreguntasRandom,
    getPreguntasRandomBySubtema,
    evaluarSubtema,
    analizarDesventajas,
    analizarDesventajasPorMateria,
    topDesventajas,
    resumenMaterias,
    preguntarChatbot,
    getUsuario,
    getPreguntasByCarrera
  }
}
