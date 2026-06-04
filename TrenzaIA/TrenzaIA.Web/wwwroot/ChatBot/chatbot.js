// chatbot.js – TrenzaIA Asistente Inteligente
// Llama a la API de Anthropic para respuestas de IA real.

(function () {

    // ── CONFIGURACIÓN ─────────────────────────────────────────────────────────
    const API_BASE = 'https://trenzaia.onrender.com/api';
    const ANTHROPIC_API = 'https://api.anthropic.com/v1/messages';
    const authToken = localStorage.getItem('trenza_token');
    const usuarioId = parseInt(localStorage.getItem('trenza_usuario_id') || '0');

    // ── SISTEMA PROMPT PARA LA IA ─────────────────────────────────────────────
    const SYSTEM_PROMPT = `Eres el asistente educativo de TrenzaIA, una plataforma académica inteligente.
Tu personalidad: amigable, motivador, didáctico y preciso. Usas emojis con moderación.

Puedes hacer varias cosas especiales:

1. SIMULACROS INTERACTIVOS: Cuando el usuario quiera un simulacro o quiz, responde SOLO con un JSON dentro de <SIMULACRO> tags así:
<SIMULACRO>
{
  "titulo": "Título del simulacro",
  "materia": "Materia o subtema",
  "preguntas": [
    {
      "pregunta": "¿Texto de la pregunta?",
      "opciones": ["Opción A", "Opción B", "Opción C", "Opción D"],
      "correcta": 0,
      "explicacion": "Explicación breve de por qué es correcta."
    }
  ]
}
</SIMULACRO>
Genera entre 3 y 6 preguntas bien formuladas. El índice de 'correcta' es 0-based.

2. RECURSOS EDUCATIVOS: Cuando recomiendas recursos, incluye secciones con <RECURSOS> tags así:
<RECURSOS>
[
  {"titulo": "Nombre del recurso", "url": "https://...", "tipo": "video|libro|curso|practica|web", "descripcion": "Breve descripción", "emoji": "📹"},
  ...
]
</RECURSOS>
Recomienda 3-5 recursos relevantes, reales y actuales (Khan Academy, YouTube, Coursera, etc).

3. SUGERENCIAS DE CHIPS: Al final de tus respuestas, puedes agregar chips de seguimiento con <CHIPS> tags:
<CHIPS>["Pregunta 1", "Pregunta 2", "Hazme un quiz sobre esto"]</CHIPS>

4. En todo lo demás responde con markdown normal (usa **negrita**, listas, etc.).

Reglas:
- Siempre en español
- Sé conciso pero completo
- Si no sabes algo específico del estudiante, pregúntale
- Motiva al estudiante constantemente
- Para simulacros, crea preguntas de nivel universitario apropiadas`;

    // ── ESTADO ────────────────────────────────────────────────────────────────
    let conversationHistory = [];
    let msgCount = 0;
    let simulacrosDone = 0;
    let isLoading = false;
    let userName = 'Estudiante';

    // Intentar obtener nombre del token JWT
    try {
        const token = authToken;
        if (token) {
            const payload = JSON.parse(atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')));
            userName = payload.unique_name || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || payload.name || 'Estudiante';
            userName = userName.split(' ')[0]; // Solo primer nombre
        }
    } catch (e) {}

    // ── DOM ───────────────────────────────────────────────────────────────────
    const messagesEl = document.getElementById('chat-messages');
    const inputEl    = document.getElementById('chat-input');
    const sendBtn    = document.getElementById('send-btn');
    const statMsgs   = document.getElementById('stat-msgs');
    const statSims   = document.getElementById('stat-simulacros-done');

    // ── INICIALIZACIÓN ────────────────────────────────────────────────────────
    window.addEventListener('DOMContentLoaded', init);

    function init() {
        // Mobile sidebar toggle
        document.querySelector('.mobile-sidebar-toggle')?.addEventListener('click', () => {
            document.querySelector('.chat-sidebar').classList.toggle('open');
        });

        // Clear chat
        document.getElementById('clear-chat-btn')?.addEventListener('click', () => {
            conversationHistory = [];
            messagesEl.innerHTML = '';
            msgCount = 0;
            updateStats();
            showWelcome();
        });

        // Quick action buttons
        document.querySelectorAll('.quick-btn').forEach(btn => {
            btn.addEventListener('click', () => {
                const prompt = btn.dataset.prompt;
                if (prompt) sendMessage(prompt);
                document.querySelector('.chat-sidebar')?.classList.remove('open');
            });
        });

        // Send on button click
        sendBtn.addEventListener('click', () => {
            const text = inputEl.value.trim();
            if (text) sendMessage(text);
        });

        // Send on Enter (Shift+Enter = newline)
        inputEl.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                const text = inputEl.value.trim();
                if (text && !isLoading) sendMessage(text);
            }
        });

        // Auto-resize textarea
        inputEl.addEventListener('input', () => {
            inputEl.style.height = 'auto';
            inputEl.style.height = Math.min(inputEl.scrollHeight, 120) + 'px';
        });

        showWelcome();
    }

    // ── MENSAJE DE BIENVENIDA ─────────────────────────────────────────────────
    function showWelcome() {
        const welcome = `¡Hola, **${userName}**! 👋 Soy tu asistente educativo de TrenzaIA.

Puedo ayudarte con:
- 📝 **Simulacros interactivos** con retroalimentación inmediata
- 📚 **Recomendaciones de recursos** (videos, libros, cursos)
- 🧠 **Explicar temas** de forma clara y sencilla
- 📊 **Analizar tu rendimiento** y áreas de mejora

¿Por dónde quieres empezar?`;

        appendMessage('ai', welcome, [
            'Hacer un simulacro',
            'Recomendar recursos',
            '¿Qué puedes hacer?',
            'Explicar un tema difícil'
        ]);
    }

    // ── ENVIAR MENSAJE ────────────────────────────────────────────────────────
    async function sendMessage(text) {
        if (!text.trim() || isLoading) return;

        inputEl.value = '';
        inputEl.style.height = 'auto';

        appendMessage('user', text);
        conversationHistory.push({ role: 'user', content: text });
        msgCount++;
        updateStats();

        setLoading(true);
        const typingId = showTyping();

        try {
            const reply = await callAI(conversationHistory);
            removeTyping(typingId);
            processAIResponse(reply);
            conversationHistory.push({ role: 'assistant', content: reply });
        } catch (err) {
            removeTyping(typingId);
            appendMessage('ai', `❌ **Error al conectar con la IA.** Verifica que el servidor esté activo.\n\n_Detalle: ${err.message}_`);
        } finally {
            setLoading(false);
        }
    }

    // ── LLAMADA A GROQ API ───────────────────────────────────────────────
    async function callAI(messages) {
    // Tomamos el último mensaje de texto que escribió el usuario
    const ultimoMensaje = messages[messages.length - 1].content;

    const response = await fetch('http://localhost:5121/api/Chatbot/preguntar', {
        method: 'POST',
        headers: { 
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${authToken}` // Enviamos el JWT para pasar el candado [Authorize]
        },
        body: JSON.stringify({ Texto: ultimoMensaje })
    });

    if (!response.ok) {
        throw new Error(`Error en el servidor: ${response.status}`);
    }

    // Como el controlador devuelve el string crudo (Ok(textoRespuesta)), leemos directamente .text()
    const reply = await response.text();
    return reply;
}

    // ── PROCESAR RESPUESTA IA ─────────────────────────────────────────────────
    function processAIResponse(raw) {
        let text = raw;
        let chips = [];
        let simulacroData = null;
        let recursosData = null;

        // Extraer SIMULACRO
        const simMatch = text.match(/<SIMULACRO>([\s\S]*?)<\/SIMULACRO>/);
        if (simMatch) {
            try {
                simulacroData = JSON.parse(simMatch[1].trim());
            } catch (e) { console.warn('Error parsing simulacro JSON', e); }
            text = text.replace(simMatch[0], '').trim();
        }

        // Extraer RECURSOS
        const resMatch = text.match(/<RECURSOS>([\s\S]*?)<\/RECURSOS>/);
        if (resMatch) {
            try {
                recursosData = JSON.parse(resMatch[1].trim());
            } catch (e) { console.warn('Error parsing recursos JSON', e); }
            text = text.replace(resMatch[0], '').trim();
        }

        // Extraer CHIPS
        const chipsMatch = text.match(/<CHIPS>([\s\S]*?)<\/CHIPS>/);
        if (chipsMatch) {
            try {
                chips = JSON.parse(chipsMatch[1].trim());
            } catch (e) {}
            text = text.replace(chipsMatch[0], '').trim();
        }

        // Renderizar texto restante
        if (text.trim()) {
            appendMessage('ai', text, chips, recursosData);
        }

        // Renderizar simulacro como widget
        if (simulacroData) {
            renderSimulacro(simulacroData);
        }

        // Si solo había recursos sin texto
        if (!text.trim() && recursosData && !simulacroData) {
            appendMessage('ai', '📚 Aquí tienes algunos recursos que te pueden ayudar:', chips, recursosData);
        }
    }

    // ── RENDERIZAR MENSAJE ────────────────────────────────────────────────────
    function appendMessage(role, text, chips = [], recursos = null) {
        const isAI = role === 'ai';
        const row = document.createElement('div');
        row.className = `msg-row ${role}`;

        const avatarEl = document.createElement('div');
        avatarEl.className = `msg-avatar ${isAI ? 'ai-av' : 'user-av'}`;
        avatarEl.innerHTML = isAI
            ? `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" width="18" height="18"><path d="M12 2a2 2 0 0 1 2 2c0 .74-.4 1.39-1 1.73V7h1a7 7 0 0 1 7 7h1a1 1 0 0 1 1 1v3a1 1 0 0 1-1 1h-1v1a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-1H2a1 1 0 0 1-1-1v-3a1 1 0 0 1 1-1h1a7 7 0 0 1 7-7h1V5.73c-.6-.34-1-.99-1-1.73a2 2 0 0 1 2-2z"/></svg>`
            : userName.charAt(0).toUpperCase();

        const body = document.createElement('div');
        body.className = 'msg-body';

        const nameEl = document.createElement('span');
        nameEl.className = 'msg-name';
        nameEl.textContent = isAI ? 'TrenzaIA' : userName;

        const bubble = document.createElement('div');
        bubble.className = `msg-bubble ${role}`;
        bubble.innerHTML = markdownToHtml(text);

        // Recursos embebidos
        if (recursos && recursos.length > 0) {
            const resWrap = document.createElement('div');
            resWrap.style.cssText = 'display:flex;flex-direction:column;gap:8px;margin-top:12px;';
            recursos.forEach(r => {
                resWrap.appendChild(createResourceCard(r));
            });
            bubble.appendChild(resWrap);
        }

        // Chips de sugerencia
        if (chips && chips.length > 0) {
            const chipRow = document.createElement('div');
            chipRow.className = 'chip-row';
            chips.forEach(c => {
                const chip = document.createElement('button');
                chip.className = 'chip';
                chip.textContent = c;
                chip.addEventListener('click', () => sendMessage(c));
                chipRow.appendChild(chip);
            });
            bubble.appendChild(chipRow);
        }

        body.appendChild(nameEl);
        body.appendChild(bubble);

        if (isAI) {
            row.appendChild(avatarEl);
            row.appendChild(body);
        } else {
            row.appendChild(body);
            row.appendChild(avatarEl);
        }

        messagesEl.appendChild(row);
        scrollToBottom();
        return row;
    }

    // ── RESOURCE CARD ─────────────────────────────────────────────────────────
    function createResourceCard(r) {
        const tipoMap = {
            video:    { tag: 'tag-video',    label: 'VIDEO' },
            libro:    { tag: 'tag-libro',    label: 'LIBRO' },
            curso:    { tag: 'tag-curso',    label: 'CURSO' },
            practica: { tag: 'tag-practica', label: 'PRÁCTICA' },
            web:      { tag: 'tag-web',      label: 'WEB' }
        };
        const tipo = tipoMap[r.tipo] || tipoMap.web;

        const card = document.createElement('a');
        card.className = 'resource-card';
        card.href = r.url || '#';
        card.target = '_blank';
        card.rel = 'noopener';

        card.innerHTML = `
            <div class="resource-icon" style="background:rgba(255,255,255,0.06);">${r.emoji || '📖'}</div>
            <div class="resource-info">
                <span class="resource-title">${escHtml(r.titulo)}</span>
                <span class="resource-desc">${escHtml(r.descripcion || '')}</span>
                <span class="resource-tag ${tipo.tag}">${tipo.label}</span>
            </div>
        `;
        return card;
    }

    // ── SIMULACRO WIDGET ──────────────────────────────────────────────────────
    function renderSimulacro(data) {
        const preguntas = data.preguntas || [];
        if (preguntas.length === 0) return;

        let current = 0;
        let correct = 0;

        const row = document.createElement('div');
        row.className = 'msg-row ai';

        const avatarEl = document.createElement('div');
        avatarEl.className = 'msg-avatar ai-av';
        avatarEl.innerHTML = `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" width="18" height="18"><path d="M12 2a2 2 0 0 1 2 2c0 .74-.4 1.39-1 1.73V7h1a7 7 0 0 1 7 7h1a1 1 0 0 1 1 1v3a1 1 0 0 1-1 1h-1v1a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-1H2a1 1 0 0 1-1-1v-3a1 1 0 0 1 1-1h1a7 7 0 0 1 7-7h1V5.73c-.6-.34-1-.99-1-1.73a2 2 0 0 1 2-2z"/></svg>`;

        const body = document.createElement('div');
        body.className = 'msg-body';
        body.style.maxWidth = '100%';

        const widget = document.createElement('div');
        widget.className = 'simulacro-widget';

        function renderQuestion() {
            const q = preguntas[current];
            const pct = Math.round(((current) / preguntas.length) * 100);
            const letters = ['A', 'B', 'C', 'D', 'E'];

            widget.innerHTML = `
                <div class="sim-header">
                    <span class="sim-title">📝 ${escHtml(data.titulo || 'Simulacro')}</span>
                    <span class="sim-progress-text">${current + 1} / ${preguntas.length}</span>
                </div>
                <div class="sim-progress-bar-wrap">
                    <div class="sim-progress-bar" style="width:${pct}%"></div>
                </div>
                <div class="sim-body">
                    <p class="sim-question">${escHtml(q.pregunta)}</p>
                    <div class="sim-options">
                        ${q.opciones.map((opt, i) => `
                            <button class="sim-option" data-idx="${i}">
                                <span class="option-letter">${letters[i]}</span>
                                <span>${escHtml(opt)}</span>
                            </button>
                        `).join('')}
                    </div>
                    <div class="sim-feedback" id="sim-feedback-${current}"></div>
                    <button class="sim-next-btn" id="sim-next-${current}">
                        ${current < preguntas.length - 1 ? 'Siguiente pregunta →' : 'Ver resultados'}
                    </button>
                </div>
            `;

            // Bind option clicks
            widget.querySelectorAll('.sim-option').forEach(btn => {
                btn.addEventListener('click', () => {
                    const chosen = parseInt(btn.dataset.idx);
                    const isCorrect = chosen === q.correcta;
                    if (isCorrect) correct++;

                    // Visual feedback
                    widget.querySelectorAll('.sim-option').forEach((b, i) => {
                        b.disabled = true;
                        if (i === q.correcta) b.classList.add('correct');
                        else if (i === chosen && !isCorrect) b.classList.add('wrong');
                    });

                    // Feedback text
                    const fb = widget.querySelector(`#sim-feedback-${current}`);
                    fb.className = `sim-feedback ${isCorrect ? 'correct' : 'wrong'}`;
                    fb.style.display = 'block';
                    fb.innerHTML = isCorrect
                        ? `✅ <strong>¡Correcto!</strong> ${escHtml(q.explicacion || '')}`
                        : `❌ <strong>Incorrecto.</strong> La respuesta correcta es <strong>${escHtml(q.opciones[q.correcta])}</strong>. ${escHtml(q.explicacion || '')}`;

                    const nextBtn = widget.querySelector(`#sim-next-${current}`);
                    nextBtn.style.display = 'block';
                });
            });

            // Bind next button
            const nextBtn = widget.querySelector(`#sim-next-${current}`);
            nextBtn?.addEventListener('click', () => {
                current++;
                if (current < preguntas.length) {
                    renderQuestion();
                } else {
                    renderScore();
                }
            });
        }

        function renderScore() {
            const pct = Math.round((correct / preguntas.length) * 100);
            const emoji = pct >= 80 ? '🏆' : pct >= 60 ? '💪' : pct >= 40 ? '📖' : '😅';
            const msg   = pct >= 80 ? '¡Excelente dominio del tema!'
                        : pct >= 60 ? '¡Buen trabajo, sigue practicando!'
                        : pct >= 40 ? 'Necesitas repasar un poco más.'
                        : 'Te recomiendo estudiar más este tema.';

            simulacrosDone++;
            updateStats();

            widget.innerHTML = `
                <div class="score-card">
                    <div class="score-emoji">${emoji}</div>
                    <p class="score-title">Simulacro completado</p>
                    <div class="score-value">${pct}%</div>
                    <p class="score-subtitle">${correct} de ${preguntas.length} correctas · ${msg}</p>
                    <div class="score-actions">
                        <button class="score-btn primary" id="retry-sim">🔄 Otro simulacro</button>
                        <button class="score-btn" id="recursos-sim">📚 Ver recursos</button>
                        <button class="score-btn" id="explain-sim">💬 Explicarme las fallidas</button>
                    </div>
                </div>
            `;

            widget.querySelector('#retry-sim').addEventListener('click', () => sendMessage(`Hazme otro simulacro sobre ${data.materia || 'el mismo tema'}`));
            widget.querySelector('#recursos-sim').addEventListener('click', () => sendMessage(`Recomiéndame recursos para estudiar mejor ${data.materia || 'este tema'}`));
            widget.querySelector('#explain-sim').addEventListener('click', () => sendMessage(`Explícame más detalladamente las preguntas que fallé en el simulacro de ${data.materia || 'este tema'}`));
        }

        renderQuestion();

        const nameEl = document.createElement('span');
        nameEl.className = 'msg-name';
        nameEl.textContent = 'TrenzaIA';

        body.appendChild(nameEl);
        body.appendChild(widget);
        row.appendChild(avatarEl);
        row.appendChild(body);
        messagesEl.appendChild(row);
        scrollToBottom();
    }

    // ── TYPING INDICATOR ──────────────────────────────────────────────────────
    function showTyping() {
        const id = 'typing-' + Date.now();
        const row = document.createElement('div');
        row.id = id;
        row.className = 'msg-row ai';
        row.innerHTML = `
            <div class="msg-avatar ai-av">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" width="18" height="18"><path d="M12 2a2 2 0 0 1 2 2c0 .74-.4 1.39-1 1.73V7h1a7 7 0 0 1 7 7h1a1 1 0 0 1 1 1v3a1 1 0 0 1-1 1h-1v1a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-1H2a1 1 0 0 1-1-1v-3a1 1 0 0 1 1-1h1a7 7 0 0 1 7-7h1V5.73c-.6-.34-1-.99-1-1.73a2 2 0 0 1 2-2z"/></svg>
            </div>
            <div class="msg-body">
                <span class="msg-name">TrenzaIA</span>
                <div class="msg-bubble ai">
                    <div class="typing-bubble">
                        <div class="typing-dot"></div>
                        <div class="typing-dot"></div>
                        <div class="typing-dot"></div>
                    </div>
                </div>
            </div>
        `;
        messagesEl.appendChild(row);
        scrollToBottom();
        return id;
    }

    function removeTyping(id) {
        document.getElementById(id)?.remove();
    }

    // ── UTILIDADES ────────────────────────────────────────────────────────────
    function setLoading(val) {
        isLoading = val;
        sendBtn.disabled = val;
    }

    function scrollToBottom() {
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    function updateStats() {
        if (statMsgs) statMsgs.textContent = msgCount;
        if (statSims) statSims.textContent = simulacrosDone;
    }

    function escHtml(str) {
        return String(str)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    function markdownToHtml(text) {
        return text
            // Headers
            .replace(/^### (.+)$/gm, '<h3>$1</h3>')
            .replace(/^## (.+)$/gm, '<h3>$1</h3>')
            .replace(/^# (.+)$/gm, '<h3>$1</h3>')
            // Bold + italic
            .replace(/\*\*\*(.+?)\*\*\*/g, '<strong><em>$1</em></strong>')
            .replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>')
            .replace(/\*(.+?)\*/g, '<em>$1</em>')
            // Code inline
            .replace(/`(.+?)`/g, '<code style="background:rgba(255,255,255,0.08);padding:2px 6px;border-radius:5px;font-size:13px;">$1</code>')
            // Horizontal rule
            .replace(/^---$/gm, '<hr>')
            // Unordered lists
            .replace(/^\s*[-*] (.+)$/gm, '<li>$1</li>')
            .replace(/(<li>.*<\/li>)/s, '<ul>$1</ul>')
            // Ordered lists (simple)
            .replace(/^\d+\. (.+)$/gm, '<li>$1</li>')
            // Links
            .replace(/\[(.+?)\]\((https?:\/\/[^\)]+)\)/g, '<a href="$2" target="_blank" rel="noopener">$1</a>')
            // Newlines to <br> (not inside block elements)
            .replace(/\n\n/g, '</p><p>')
            .replace(/\n/g, '<br>');
    }

    // Arrancar
    init();
})();