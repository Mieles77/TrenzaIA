<template>
  <div class="chatbot-view">
    <div class="chat-container glass-panel">
      <!-- Chat Header -->
      <div class="chat-header">
        <div class="bot-avatar">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"></path>
          </svg>
        </div>
        <div class="bot-info">
          <h2>Asistente de TrenzaIA</h2>
          <p>Tu tutor personal impulsado por IA</p>
        </div>
      </div>

      <!-- Chat Messages -->
      <div class="chat-messages" ref="messagesContainer">
        <div v-if="messages.length === 0" class="empty-chat">
          <div class="empty-icon">👋</div>
          <h3>¡Hola! Soy tu tutor de TrenzaIA</h3>
          <p>Pregúntame sobre cualquier tema, pídeme recursos para estudiar, o dime que te genere un simulacro personalizado.</p>
          <div class="suggestion-chips">
            <button class="chip" @click="sendMessage('Genera un simulacro de Matemáticas nivel pregrado')">
              Generar Simulacro de Matemáticas
            </button>
            <button class="chip" @click="sendMessage('¿Puedes recomendarme recursos para aprender Programación Orientada a Objetos?')">
              Recursos de Programación
            </button>
          </div>
        </div>

        <div v-for="msg in messages" :key="msg.id" class="message-wrapper" :class="msg.role">
          <div class="message-content" :class="msg.role">
            <template v-for="(block, idx) in msg.blocks" :key="idx">
              
              <!-- Text Block -->
              <div v-if="block.type === 'text'" class="text-block" v-html="formatText(block.content)"></div>

              <!-- Simulacro Block -->
              <div v-else-if="block.type === 'simulacro'" class="simulacro-card glass-panel-sm">
                <div class="simulacro-icon">📝</div>
                <div class="simulacro-info">
                  <h4>{{ block.data.titulo }}</h4>
                  <span class="badge badge-purple">{{ block.data.materia }}</span>
                  <p>{{ block.data.preguntas?.length || 0 }} preguntas generadas por IA</p>
                </div>
                <button class="btn btn-primary start-sim-btn" @click="startSimulacro(block.data)">
                  Iniciar Simulacro
                </button>
              </div>

              <!-- Recursos Block -->
              <div v-else-if="block.type === 'recursos'" class="recursos-list">
                <a v-for="(rec, rIdx) in block.data" :key="rIdx" :href="rec.url" target="_blank" class="recurso-card glass-panel-sm card-hover">
                  <span class="recurso-emoji">{{ rec.emoji || '📚' }}</span>
                  <div class="recurso-info">
                    <h4>{{ rec.titulo }}</h4>
                    <p>{{ rec.descripcion }}</p>
                  </div>
                </a>
              </div>

            </template>
          </div>

          <!-- Chips Block (Rendered below the bubble if it's the bot) -->
          <div v-if="msg.role === 'bot' && getChips(msg).length" class="bot-chips">
            <button v-for="(chip, cIdx) in getChips(msg)" :key="cIdx" class="chip" @click="sendMessage(chip)">
              {{ chip }}
            </button>
          </div>
        </div>

        <!-- Typing Indicator -->
        <div v-if="isLoading" class="message-wrapper bot">
          <div class="message-content bot typing-indicator">
            <span class="dot"></span><span class="dot"></span><span class="dot"></span>
          </div>
        </div>
      </div>

      <!-- Chat Input -->
      <div class="chat-input-area">
        <textarea 
          v-model="inputText" 
          placeholder="Escribe tu mensaje aquí..." 
          @keydown.enter.prevent="sendMessage(inputText)"
          rows="1"
          ref="textareaRef"
          @input="adjustTextareaHeight"
        ></textarea>
        <button class="btn btn-primary send-btn" @click="sendMessage(inputText)" :disabled="!inputText.trim() || isLoading">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <line x1="22" y1="2" x2="11" y2="13"></line>
            <polygon points="22 2 15 22 11 13 2 9 22 2"></polygon>
          </svg>
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, nextTick } from 'vue'
import { useRouter } from 'vue-router'
import { useApi } from '@/composables/useApi'
import { useStudyStore } from '@/stores/studyStore'

const api = useApi()
const study = useStudyStore()
const router = useRouter()

const inputText = ref('')
const messages = ref([])
const isLoading = ref(false)
const messagesContainer = ref(null)
const textareaRef = ref(null)

let messageIdCounter = 0

function formatText(text) {
  // Very basic markdown to HTML for bold and line breaks
  return text
    .replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>')
    .replace(/\*(.*?)\*/g, '<em>$1</em>')
    .replace(/\n/g, '<br/>')
}

function parseBotResponse(text) {
  const blocks = []
  let remainingText = text

  const extractTag = (tag) => {
    const regex = new RegExp(`<${tag}>([\\s\\S]*?)<\\/${tag}>`)
    const match = remainingText.match(regex)
    if (match) {
      try {
        const data = JSON.parse(match[1].trim())
        blocks.push({ type: tag.toLowerCase(), data })
        remainingText = remainingText.replace(match[0], '')
      } catch (e) {
        console.error(`Error parsing JSON for ${tag}`, e)
      }
    }
  }

  extractTag('SIMULACRO')
  extractTag('RECURSOS')
  extractTag('CHIPS')

  if (remainingText.trim()) {
    blocks.unshift({ type: 'text', content: remainingText.trim() })
  }

  return blocks
}

function getChips(msg) {
  const chipBlock = msg.blocks.find(b => b.type === 'chips')
  return chipBlock ? chipBlock.data : []
}

async function sendMessage(text) {
  if (!text || !text.trim() || isLoading.value) return

  const userText = text.trim()
  inputText.value = ''
  adjustTextareaHeight()

  // Add User Message
  messages.value.push({
    id: ++messageIdCounter,
    role: 'user',
    blocks: [{ type: 'text', content: userText }]
  })
  
  scrollToBottom()
  isLoading.value = true

  // API Call
  const responseText = await api.preguntarChatbot(userText)
  
  if (responseText) {
    const parsedBlocks = parseBotResponse(responseText)
    messages.value.push({
      id: ++messageIdCounter,
      role: 'bot',
      blocks: parsedBlocks
    })
  } else {
    messages.value.push({
      id: ++messageIdCounter,
      role: 'bot',
      blocks: [{ type: 'text', content: 'Hubo un error al conectar con la IA. Por favor, intenta de nuevo.' }]
    })
  }

  isLoading.value = false
  scrollToBottom()
}

function adjustTextareaHeight() {
  const el = textareaRef.value
  if (!el) return
  el.style.height = 'auto'
  el.style.height = Math.min(el.scrollHeight, 120) + 'px'
}

function scrollToBottom() {
  nextTick(() => {
    if (messagesContainer.value) {
      messagesContainer.value.scrollTop = messagesContainer.value.scrollHeight
    }
  })
}

function startSimulacro(simData) {
  // Format questions for studyStore
  const formattedQuestions = simData.preguntas.map((p, idx) => {
    const opts = p.opciones.map((texto, oIdx) => ({
      id: idx * 10 + oIdx,
      texto: texto,
      esCorrecta: p.correcta === oIdx,
      preguntaId: idx + 1
    }))
    
    // Mezclar opciones para este simulacro generado también
    opts.sort(() => Math.random() - 0.5)

    return {
      id: idx + 1,
      enunciado: p.pregunta,
      subtema: { nombre: simData.materia },
      opciones: opts,
      justificacion: p.explicacion
    }
  })

  // Set the timer internally to something like 2 mins per question (120 secs)
  // or leave infinite if preferred. Let's just pass null for infinite.
  study.startQuiz('chatbot', simData.titulo, formattedQuestions, null)
  
  // Navigate to EstudioView using the chatbot mode string
  router.push('/estudio/chatbot')
}
</script>

<style scoped>
.chatbot-view {
  height: 100%;
  display: flex;
  justify-content: center;
  align-items: center;
}

.chat-container {
  width: 100%;
  max-width: 800px;
  height: calc(100vh - 100px);
  display: flex;
  flex-direction: column;
  overflow: hidden;
  padding: 0;
}

/* Header */
.chat-header {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 20px 24px;
  border-bottom: 1px solid var(--border-glass);
  background: rgba(15, 23, 42, 0.4);
}

.bot-avatar {
  width: 44px;
  height: 44px;
  border-radius: var(--radius-full);
  background: var(--gradient-primary);
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
}
.bot-avatar svg {
  width: 24px;
  height: 24px;
}

.bot-info h2 {
  font-size: 1.1rem;
  font-weight: 700;
  margin-bottom: 2px;
}
.bot-info p {
  font-size: 0.85rem;
  color: var(--text-secondary);
}

/* Messages Area */
.chat-messages {
  flex: 1;
  padding: 24px;
  overflow-y: auto;
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.empty-chat {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 100%;
  text-align: center;
  color: var(--text-secondary);
  gap: 16px;
}
.empty-icon {
  font-size: 4rem;
  animation: wave 2s infinite;
}
@keyframes wave {
  0%, 100% { transform: rotate(0deg); }
  50% { transform: rotate(15deg); }
}

/* Message Bubbles */
.message-wrapper {
  display: flex;
  flex-direction: column;
  max-width: 85%;
}
.message-wrapper.user {
  align-self: flex-end;
  align-items: flex-end;
}
.message-wrapper.bot {
  align-self: flex-start;
  align-items: flex-start;
}

.message-content {
  padding: 14px 18px;
  border-radius: 18px;
  font-size: 0.95rem;
  line-height: 1.5;
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.message-content.user {
  background: var(--gradient-primary);
  color: white;
  border-bottom-right-radius: 4px;
}

.message-content.bot {
  background: var(--bg-input);
  color: var(--text-primary);
  border-bottom-left-radius: 4px;
  border: 1px solid var(--border-glass);
}

.text-block {
  white-space: pre-wrap;
}

/* Simulacro Card inside chat */
.simulacro-card {
  display: flex;
  flex-direction: column;
  gap: 12px;
  padding: 16px;
  background: rgba(30, 41, 59, 0.5);
  border-left: 4px solid var(--accent-purple);
  width: 300px;
}
.simulacro-icon {
  font-size: 2rem;
}
.simulacro-info h4 {
  font-size: 1rem;
  font-weight: 700;
  margin-bottom: 6px;
}
.simulacro-info p {
  font-size: 0.85rem;
  color: var(--text-muted);
  margin-top: 8px;
}
.start-sim-btn {
  width: 100%;
  padding: 10px;
  font-size: 0.9rem;
}

/* Recursos List */
.recursos-list {
  display: flex;
  flex-direction: column;
  gap: 10px;
}
.recurso-card {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  text-decoration: none;
  color: inherit;
  background: rgba(30, 41, 59, 0.5);
}
.recurso-emoji {
  font-size: 1.5rem;
}
.recurso-info h4 {
  font-size: 0.95rem;
  font-weight: 600;
}
.recurso-info p {
  font-size: 0.8rem;
  color: var(--text-muted);
  margin-top: 2px;
}

/* Chips */
.bot-chips, .suggestion-chips {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 8px;
}
.suggestion-chips {
  justify-content: center;
  margin-top: 20px;
}
.chip {
  background: rgba(56, 189, 248, 0.1);
  color: var(--accent-cyan);
  border: 1px solid rgba(56, 189, 248, 0.2);
  padding: 8px 16px;
  border-radius: 20px;
  font-size: 0.85rem;
  cursor: pointer;
  transition: all 0.2s;
}
.chip:hover {
  background: rgba(56, 189, 248, 0.2);
  transform: translateY(-2px);
}

/* Typing Indicator */
.typing-indicator {
  display: flex;
  flex-direction: row;
  align-items: center;
  gap: 4px;
  padding: 12px 18px;
}
.dot {
  width: 8px;
  height: 8px;
  background: var(--text-secondary);
  border-radius: 50%;
  animation: typing 1.4s infinite ease-in-out;
}
.dot:nth-child(1) { animation-delay: -0.32s; }
.dot:nth-child(2) { animation-delay: -0.16s; }
@keyframes typing {
  0%, 80%, 100% { transform: scale(0); opacity: 0.5; }
  40% { transform: scale(1); opacity: 1; }
}

/* Input Area */
.chat-input-area {
  padding: 20px 24px;
  background: rgba(15, 23, 42, 0.4);
  border-top: 1px solid var(--border-glass);
  display: flex;
  gap: 12px;
  align-items: flex-end;
}

textarea {
  flex: 1;
  background: var(--bg-primary);
  border: 1px solid var(--border-input);
  border-radius: var(--radius-lg);
  padding: 14px 16px;
  color: var(--text-primary);
  font-family: inherit;
  font-size: 0.95rem;
  resize: none;
  min-height: 50px;
  max-height: 120px;
  line-height: 1.4;
  transition: border-color 0.3s;
}
textarea:focus {
  outline: none;
  border-color: var(--accent-primary);
}

.send-btn {
  width: 50px;
  height: 50px;
  border-radius: var(--radius-lg);
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  padding: 0;
}
.send-btn svg {
  width: 20px;
  height: 20px;
}
.send-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

@media (max-width: 640px) {
  .chat-container {
    height: calc(100vh - 80px);
  }
  .message-wrapper {
    max-width: 95%;
  }
}
</style>
