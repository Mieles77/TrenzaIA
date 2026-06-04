// simulacro.js — TrenzaIA Simulacro Module
// Consume endpoints: Simulacro, Pregunta, Opcion, RespuestaEstudiante, Materia
'use strict';

const API_BASE = 'https://trenzaia.onrender.com/api';

// ── Estado de sesión ──────────────────────────────────────────────────────────
let authToken  = localStorage.getItem('trenza_token');
let usuarioId  = parseInt(localStorage.getItem('trenza_usuario_id') || '0');

// ── Estado del simulacro en curso ─────────────────────────────────────────────
let simState = {
    preguntas:     [],    // Array de {id, enunciado, justificacion, dificultadPregunta, opciones:[]}
    respuestas:    [],    // Array de {preguntaId, opcionId, correcta, tiempoSegundos}
    indice:        0,     // Pregunta actual (0-based)
    simulacroId:   null,  // ID del Simulacro creado en backend
    nombre:        '',
    timerPerQ:     90,    // Segundos por pregunta (0 = sin límite)
    withTimer:     true,
    tiempoInicio:  0,     // Timestamp inicio pregunta actual
    timerInterval: null,
    tipoSim:       'general',
    materiaId:     null,
    numPreguntas:  20,
    abandonado:    false,
    analisisDesventaja: null,  // Resultado del análisis de Red Neuronal
    subtemaFocalizado:  null,  // Subtema con mayor desventaja detectado
};

// ── Screens ───────────────────────────────────────────────────────────────────
const screens = {
    config:   document.getElementById('screen-config'),
    nuevo:    document.getElementById('screen-nuevo'),
    exam:     document.getElementById('screen-exam'),
    results:  document.getElementById('screen-results'),
};

function showScreen(name) {
    Object.values(screens).forEach(s => s.classList.remove('active-screen'));
    if (screens[name]) screens[name].classList.add('active-screen');
}

// ── Helper: fetch autenticado ─────────────────────────────────────────────────
async function apiFetch(endpoint, options = {}) {
    const res = await fetch(`${API_BASE}/${endpoint}`, {
        ...options,
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${authToken}`,
            ...(options.headers || {}),
        },
    });
    if (!res.ok) throw new Error(`HTTP ${res.status} en /${endpoint}`);
    const text = await res.text();
    return text ? JSON.parse(text) : null;
}

// ── Normalizar objeto del backend → siempre camelCase interno ─────────────────
// El backend Oracle devuelve PascalCase; esta función unifica.
function normalizePregunta(p) {
    return {
        id:                 p.Id        ?? p.id,
        enunciado:          p.Enunciado ?? p.enunciado ?? '(sin enunciado)',
        justificacion:      p.justificacion ?? p.Justificacion ?? '',
        dificultadPregunta: p.dificultadPregunta ?? p.DificultadPregunta ?? 0,
        nombre:             p.Nombre    ?? p.nombre ?? '',
        subtemaId:          p.SubtemaId ?? p.subtemaId ?? null,
        opciones:           [],  // se rellena después
    };
}

function normalizeOpcion(o) {
    return {
        id:         o.Id         ?? o.id,
        texto:      o.Texto      ?? o.texto      ?? '',
        esCorrecta: o.EsCorrecta ?? o.esCorrecta ?? false,
        preguntaId: o.PreguntaId ?? o.preguntaId ?? null,
    };
}

// ── Init ──────────────────────────────────────────────────────────────────────
document.addEventListener('DOMContentLoaded', async () => {
    if (!authToken || !usuarioId) {
        // Sin sesión → redirige al login
        window.location.href = '../index.html';
        return;
    }
    await loadMaterias();
    await checkNuevoUsuario();
    wireConfigUI();
    wireDots();
});

// ── Verificar si es usuario nuevo ────────────────────────────────────────────
async function checkNuevoUsuario() {
    try {
        const simulacros = await apiFetch(`Simulacro/usuario/${usuarioId}`);
        if (!simulacros || simulacros.length === 0) {
            // Es nuevo: mostrar pantalla de bienvenida
            showScreen('nuevo');
            document.getElementById('btn-nuevo-start').addEventListener('click', () => {
                iniciarSimulacroRapido();
            });
            document.getElementById('btn-nuevo-skip').addEventListener('click', () => {
                showScreen('config');
                loadHeroStats();
            });
            return; // No cargamos stats todavía
        }
    } catch { /* si falla, mostramos config normal */ }
    showScreen('config');
    loadHeroStats();
}

// ── Stats del hero ────────────────────────────────────────────────────────────
async function loadHeroStats() {
    try {
        const simulacros = await apiFetch(`Simulacro/usuario/${usuarioId}`);
        if (simulacros && simulacros.length > 0) {
            document.getElementById('hero-total-simulacros').textContent = simulacros.length;
            const avg = simulacros.reduce((sum, s) => sum + (s.puntaje || 0), 0) / simulacros.length;
            document.getElementById('hero-avg-score').textContent = avg.toFixed(1) + '%';
        } else {
            document.getElementById('hero-total-simulacros').textContent = '0';
            document.getElementById('hero-avg-score').textContent = '—';
        }
    } catch { /* silencioso */ }
}

// ── Cargar Materias en el select ──────────────────────────────────────────────
async function loadMaterias() {
    const sel = document.getElementById('sel-materia');
    try {
        const materias = await apiFetch('Materia');
        sel.innerHTML = '<option value="">— Elige una materia —</option>';
        if (materias && materias.length) {
            materias.forEach(m => {
                const opt = document.createElement('option');
                opt.value = m.id ?? m.Id;
                opt.textContent = m.nombre || m.Nombre || `Materia ${m.id}`;
                sel.appendChild(opt);
            });
        }
    } catch {
        sel.innerHTML = '<option value="">No se pudo cargar materias</option>';
    }
}

// ── Wiring de la UI de configuración ─────────────────────────────────────────
function wireConfigUI() {
    // Tipo de simulacro
    document.querySelectorAll('.type-card').forEach(card => {
        card.addEventListener('click', () => {
            document.querySelectorAll('.type-card').forEach(c => c.classList.remove('active'));
            card.classList.add('active');
            simState.tipoSim = card.dataset.tipo;

            const materiaSection = document.getElementById('materia-section');
            materiaSection.style.display = simState.tipoSim === 'materia' ? 'flex' : 'none';

            // Simulacro rápido: forzar 10 preguntas
            if (simState.tipoSim === 'rapido') {
                document.querySelectorAll('.num-btn').forEach(b => b.classList.remove('active'));
                const btn10 = document.querySelector('.num-btn[data-val="10"]');
                if (btn10) btn10.classList.add('active');
                simState.numPreguntas = 10;
            }
        });
    });

    // Número de preguntas
    document.querySelectorAll('.num-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.num-btn').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            simState.numPreguntas = parseInt(btn.dataset.val);
        });
    });

    // Toggle timer
    const toggleTimer = document.getElementById('toggle-timer');
    const selTiempo = document.getElementById('sel-tiempo');
    toggleTimer.addEventListener('change', () => {
        simState.withTimer = toggleTimer.checked;
        selTiempo.disabled = !toggleTimer.checked;
        selTiempo.style.opacity = toggleTimer.checked ? '1' : '0.4';
    });
    selTiempo.addEventListener('change', () => {
        simState.timerPerQ = parseInt(selTiempo.value);
    });

    // Botón iniciar
    document.getElementById('btn-iniciar').addEventListener('click', iniciarDesdeConfig);

    // Botón abandonar
    document.getElementById('btn-abandon').addEventListener('click', confirmarAbandonar);

    // Botón siguiente
    document.getElementById('btn-siguiente').addEventListener('click', siguientePregunta);

    // Botones de resultados
    document.getElementById('btn-retry').addEventListener('click', () => {
        showScreen('config');
        loadHeroStats();
    });
}

// ── Iniciar desde configuración ───────────────────────────────────────────────
async function iniciarDesdeConfig() {
    const errEl = document.getElementById('config-error');
    errEl.style.display = 'none';

    simState.tipoSim     = document.querySelector('.type-card.active')?.dataset.tipo || 'general';
    simState.numPreguntas = parseInt(document.querySelector('.num-btn.active')?.dataset.val || '20');
    simState.withTimer   = document.getElementById('toggle-timer').checked;
    simState.timerPerQ   = parseInt(document.getElementById('sel-tiempo').value);
    simState.nombre      = document.getElementById('sim-nombre').value.trim()
                           || labelTipo(simState.tipoSim);
    simState.materiaId   = parseInt(document.getElementById('sel-materia').value) || null;

    if (simState.tipoSim === 'materia' && !simState.materiaId) {
        errEl.textContent = 'Por favor selecciona una materia.';
        errEl.style.display = 'block';
        return;
    }

    const btn = document.getElementById('btn-iniciar');
    btn.textContent = 'Cargando preguntas...';
    btn.disabled = true;

    try {
        await cargarYEmpezarSimulacro();
    } catch (err) {
        errEl.textContent = 'Error al obtener preguntas. Verifica el servidor. (' + err.message + ')';
        errEl.style.display = 'block';
    } finally {
        btn.innerHTML = `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><polygon points="5 3 19 12 5 21 5 3"/></svg> Iniciar Simulacro`;
        btn.disabled = false;
    }
}

function labelTipo(tipo) {
    return { general: 'Simulacro General', materia: 'Simulacro por Materia', rapido: 'Simulacro Rápido', repaso: 'Simulacro de Repaso', desventaja: 'Simulacro Adaptativo' }[tipo] || 'Simulacro';
}

// ── Simulacro rápido para usuario nuevo ──────────────────────────────────────
async function iniciarSimulacroRapido() {
    simState.tipoSim      = 'rapido';
    simState.numPreguntas = 10;
    simState.withTimer    = true;
    simState.timerPerQ    = 90;
    simState.nombre       = 'Simulacro de Bienvenida';
    simState.materiaId    = null;
    try {
        await cargarYEmpezarSimulacro();
    } catch {
        showScreen('config');
    }
}

// ── Núcleo: cargar preguntas + crear simulacro en backend + empezar ───────────
async function cargarYEmpezarSimulacro() {
    // 1. Crear Simulacro PRIMERO para tener el ID antes de empezar
    simState.simulacroId = null;
    try {
        const payload = {
            Nombre:    simState.nombre,
            UsuarioId: usuarioId,
            MateriaId: simState.materiaId || 1,
            puntaje:   0,
        };
        const creado = await apiFetch('Simulacro', {
            method: 'POST',
            body: JSON.stringify(payload),
        });
        simState.simulacroId = creado?.Id ?? creado?.id ?? null;
        console.log('[Simulacro] Creado con ID:', simState.simulacroId);
    } catch (err) {
        console.warn('[Simulacro] No se pudo crear en backend, modo offline:', err.message);
    }

    // 2. Obtener preguntas según el tipo
    const preguntasRaw = await fetchPreguntas();
    if (!preguntasRaw || preguntasRaw.length === 0) {
        throw new Error('No se encontraron preguntas disponibles. Verifica que haya preguntas cargadas en el sistema.');
    }
    console.log(`[Simulacro] ${preguntasRaw.length} preguntas obtenidas del backend`);

    // 3. Normalizar preguntas y obtener sus opciones secuencialmente para no saturar el backend
    const preguntasNormalizadas = preguntasRaw.map(normalizePregunta);
    const preguntasConOpciones = [];

    for (const p of preguntasNormalizadas) {
        try {
            const opcionesRaw = await apiFetch(`Opcion/pregunta/${p.id}`);
            p.opciones = Array.isArray(opcionesRaw) ? opcionesRaw.map(normalizeOpcion) : [];
        } catch (err) {
            console.warn(`[Simulacro] No se pudieron cargar opciones para pregunta ${p.id}:`, err.message);
            p.opciones = [];
        }
        preguntasConOpciones.push(p);
    }

    // Filtrar preguntas con al menos 2 opciones
    simState.preguntas = preguntasConOpciones.filter(p => p.opciones.length >= 2);
    console.log(`[Simulacro] ${simState.preguntas.length} preguntas con opciones válidas`);

    if (simState.preguntas.length === 0) {
        throw new Error('Ninguna pregunta tiene opciones cargadas. Verifica la tabla OPCIONES en el sistema.');
    }

    simState.respuestas = [];
    simState.indice     = 0;
    simState.abandonado = false;

    // 4. Preparar UI del examen
    buildQuestionDots();
    renderPregunta();
    showScreen('exam');
}

// ── Fetch preguntas según tipo ────────────────────────────────────────────────
async function fetchPreguntas() {
    const n = simState.numPreguntas;

    switch (simState.tipoSim) {
        case 'materia':
            // GET /api/Pregunta/materia/{materiaId}/random/{n}
            return await apiFetch(`Pregunta/materia/${simState.materiaId}/random/${n}`);

        case 'repaso':
            // Obtener respuestas incorrectas del usuario
            // Usamos GET /api/Simulacro/usuario/{id} → luego por simulacro sus respuestas
            return await fetchPreguntasRepaso(n);

        case 'desventaja':
            // Simulacro enfocado en subtema con mayor desventaja (Red Neuronal)
            return await fetchPreguntasAdaptativas(n);

        case 'rapido':
            // Simulacro rápido: siempre aleatorio
            return await apiFetch(`Pregunta/random/${n}`);

        case 'general':
        default:
            // General: intentar adaptativo si hay historial, si no aleatorio
            try {
                const sims = await apiFetch(`Simulacro/usuario/${usuarioId}`);
                if (sims && sims.length > 0) {
                    return await fetchPreguntasAdaptativas(n);
                }
            } catch { /* sin historial */ }
            return await apiFetch(`Pregunta/random/${n}`);
    }
}

// Repaso: saca preguntas fallidas de simulacros anteriores
async function fetchPreguntasRepaso(n) {
    try {
        const simulacros = await apiFetch(`Simulacro/usuario/${usuarioId}`);
        if (!simulacros || simulacros.length === 0) {
            // Sin historial: caer en general
            return await apiFetch(`Pregunta/random/${n}`);
        }

        // Tomar el último simulacro y pedir sus respuestas
        const ultimoId = simulacros[simulacros.length - 1].id ?? simulacros[simulacros.length - 1].Id;
        const respuestas = await apiFetch(`RespuestaEstudiante/simulacro/${ultimoId}`);

        if (!respuestas || respuestas.length === 0) return await apiFetch(`Pregunta/random/${n}`);

        // Filtrar las incorrectas
        const incorrectas = respuestas.filter(r => !r.opcion?.esCorrecta && !r.Opcion?.EsCorrecta);
        const ids = incorrectas.map(r => r.preguntaId ?? r.PreguntaId).filter(Boolean);

        if (ids.length === 0) return await apiFetch(`Pregunta/random/${n}`);

        // Obtener cada pregunta por ID
        const preguntasRepaso = await Promise.all(
            ids.slice(0, n).map(id => apiFetch(`Pregunta/${id}`).catch(() => null))
        );
        const validas = preguntasRepaso.filter(Boolean);
        if (validas.length === 0) return await apiFetch(`Pregunta/random/${n}`);
        return validas;
    } catch {
        return await apiFetch(`Pregunta/random/${n}`);
    }
}

// ── Construir dots de progreso ────────────────────────────────────────────────
function buildQuestionDots() {
    const container = document.getElementById('question-dots');
    container.innerHTML = '';
    simState.preguntas.forEach((_, i) => {
        const dot = document.createElement('div');
        dot.className = 'q-dot' + (i === 0 ? ' current' : '');
        dot.id = `dot-${i}`;
        container.appendChild(dot);
    });
}

function updateDot(index, estado) {
    const dot = document.getElementById(`dot-${index}`);
    if (!dot) return;
    dot.classList.remove('current', 'correct', 'wrong');
    dot.classList.add(estado);
}

// ── Renderizar pregunta actual ────────────────────────────────────────────────
function renderPregunta() {
    const total = simState.preguntas.length;
    const idx   = simState.indice;
    const p     = simState.preguntas[idx];

    if (!p) {
        console.error('[Simulacro] renderPregunta: no hay pregunta en índice', idx);
        finalizarSimulacro();
        return;
    }

    console.log(`[Simulacro] Mostrando pregunta ${idx + 1}/${total} — ID: ${p.id} — Opciones: ${p.opciones.length}`);

    // Actualizar dot anterior
    if (idx > 0) {
        const prev = simState.respuestas[idx - 1];
        updateDot(idx - 1, prev?.correcta ? 'correct' : 'wrong');
    }
    document.getElementById(`dot-${idx}`)?.classList.add('current');

    // HUD
    document.getElementById('hud-sim-nombre').textContent = simState.nombre;
    const pct = (idx / total) * 100;
    document.getElementById('exam-progress-bar').style.width = pct + '%';
    document.getElementById('exam-progress-text').textContent = `${idx + 1} / ${total}`;

    // Datos de la pregunta (todos ya normalizados en camelCase)
    document.getElementById('q-number').textContent = `Pregunta ${idx + 1}`;
    document.getElementById('q-text').textContent   = p.enunciado;

    // Dificultad
    const difMap = { 0: ['Fácil', 'diff-facil'], 1: ['Media', 'diff-media'], 2: ['Difícil', 'diff-dificil'] };
    const [label, cls] = difMap[p.dificultadPregunta] || ['—', ''];
    const difEl = document.getElementById('q-difficulty');
    difEl.textContent = label;
    difEl.className   = `q-difficulty ${cls}`;

    // Ocultar justificación y deshabilitar botón
    document.getElementById('q-justificacion').style.display = 'none';
    const btnSig = document.getElementById('btn-siguiente');
    btnSig.disabled = true;
    btnSig.innerHTML = `Siguiente pregunta <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><polyline points="9 18 15 12 9 6"/></svg>`;

    // Render opciones — barajar para variedad
    const opciones = shuffleArray([...p.opciones]);
    const grid = document.getElementById('opciones-grid');
    grid.innerHTML = '';
    const letras = ['A', 'B', 'C', 'D', 'E', 'F'];

    if (opciones.length === 0) {
        grid.innerHTML = '<p style="color:var(--accent-red); grid-column:1/-1;">Esta pregunta no tiene opciones disponibles.</p>';
        btnSig.disabled = false; // permitir avanzar
        return;
    }

    opciones.forEach((op, i) => {
        const btn = document.createElement('button');
        btn.className = 'opcion-btn';
        btn.innerHTML = `<span class="opcion-letter">${letras[i]}</span><span>${op.texto}</span>`;
        btn.addEventListener('click', () => seleccionarOpcion(op, btn, opciones));
        grid.appendChild(btn);
    });

    // Animación de entrada de la tarjeta
    const card = document.getElementById('question-card');
    card.style.animation = 'none';
    void card.offsetWidth;
    card.style.animation = '';

    // Timer
    simState.tiempoInicio = Date.now();
    startTimer();
}

// ── Seleccionar opción ────────────────────────────────────────────────────────
function seleccionarOpcion(opcionSeleccionada, btnSeleccionado, todasOpciones) {
    stopTimer();
    const tiempoSegundos = Math.round((Date.now() - simState.tiempoInicio) / 1000);

    // esCorrecta ya normalizado en normalizeOpcion()
    const esCorrecta     = opcionSeleccionada.esCorrecta === true;
    const preguntaActual = simState.preguntas[simState.indice];

    console.log(`[Simulacro] Respuesta: opcion=${opcionSeleccionada.id} texto="${opcionSeleccionada.texto}" correcta=${esCorrecta}`);

    simState.respuestas.push({
        preguntaId:     preguntaActual.id,
        opcionId:       opcionSeleccionada.id,
        correcta:       esCorrecta,
        tiempoSegundos: tiempoSegundos,
    });

    // Deshabilitar todos los botones
    document.querySelectorAll('.opcion-btn').forEach(btn => btn.disabled = true);

    // Marcar la seleccionada
    btnSeleccionado.classList.add(esCorrecta ? 'correct' : 'wrong');

    // Si falló, mostrar cuál era la correcta
    if (!esCorrecta) {
        document.querySelectorAll('.opcion-btn').forEach(btn => {
            const txtSpan = btn.querySelector('span:last-child')?.textContent;
            const correcta = todasOpciones.find(o => o.esCorrecta === true);
            if (correcta && txtSpan === correcta.texto) {
                btn.classList.add('correct');
            }
        });
    }

    // Mostrar justificación si existe
    const just = preguntaActual.justificacion;
    if (just) {
        document.getElementById('justificacion-text').textContent = just;
        document.getElementById('q-justificacion').style.display = 'flex';
    }

    // Habilitar botón siguiente con label correcto
    const btnSig  = document.getElementById('btn-siguiente');
    const esUltima = simState.indice >= simState.preguntas.length - 1;
    btnSig.disabled = false;
    btnSig.innerHTML = esUltima
        ? `Ver resultados <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><polyline points="9 18 15 12 9 6"/></svg>`
        : `Siguiente pregunta <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><polyline points="9 18 15 12 9 6"/></svg>`;

    // Guardar RespuestaEstudiante en backend (no bloqueante)
    if (simState.simulacroId) {
        guardarRespuestaBackend({
            PreguntaId:     preguntaActual.id,
            OpcionId:       opcionSeleccionada.id,
            UsuarioId:      usuarioId,
            tiempoSegundos: tiempoSegundos,
            SimulacroId:    simState.simulacroId,
        }).catch(err => console.warn('[Simulacro] No se pudo guardar respuesta:', err.message));
    }
}

// POST /api/RespuestaEstudiante
async function guardarRespuestaBackend(payload) {
    return apiFetch('RespuestaEstudiante', {
        method: 'POST',
        body: JSON.stringify(payload),
    });
}

// ── Siguiente pregunta ────────────────────────────────────────────────────────
function siguientePregunta() {
    const total = simState.preguntas.length;
    simState.indice++;

    if (simState.indice >= total) {
        finalizarSimulacro();
    } else {
        renderPregunta();
    }
}

// ── Timer por pregunta ────────────────────────────────────────────────────────
function startTimer() {
    stopTimer();
    const timerEl = document.getElementById('timer-display');
    const textEl  = document.getElementById('timer-text');

    if (!simState.withTimer || simState.timerPerQ <= 0) {
        textEl.textContent = '∞';
        timerEl.classList.remove('danger');
        return;
    }

    let segundos = simState.timerPerQ;
    timerEl.classList.remove('danger');

    const tick = () => {
        const min = Math.floor(segundos / 60);
        const sec = segundos % 60;
        textEl.textContent = `${min}:${sec.toString().padStart(2, '0')}`;

        if (segundos <= 10) timerEl.classList.add('danger');
        else timerEl.classList.remove('danger');

        if (segundos <= 0) {
            stopTimer();
            autoResponderTimeout();
            return;
        }
        segundos--;
    };
    tick();
    simState.timerInterval = setInterval(tick, 1000);
}

function stopTimer() {
    if (simState.timerInterval) {
        clearInterval(simState.timerInterval);
        simState.timerInterval = null;
    }
}

// Tiempo agotado: marcar como sin respuesta y avanzar
function autoResponderTimeout() {
    const preguntaActual = simState.preguntas[simState.indice];
    simState.respuestas.push({
        preguntaId:     preguntaActual.id,
        opcionId:       null,
        correcta:       false,
        tiempoSegundos: simState.timerPerQ,
    });
    document.querySelectorAll('.opcion-btn').forEach(btn => btn.disabled = true);

    // Resaltar la opción correcta
    const correcta = preguntaActual.opciones.find(o => o.esCorrecta === true);
    if (correcta) {
        document.querySelectorAll('.opcion-btn').forEach(btn => {
            const txtSpan = btn.querySelector('span:last-child')?.textContent;
            if (txtSpan === correcta.texto) btn.classList.add('correct');
        });
    }

    // Mostrar justificación
    if (preguntaActual.justificacion) {
        document.getElementById('justificacion-text').textContent = preguntaActual.justificacion;
        document.getElementById('q-justificacion').style.display = 'flex';
    }

    const btnSig  = document.getElementById('btn-siguiente');
    const esUltima = simState.indice >= simState.preguntas.length - 1;
    btnSig.disabled = false;
    btnSig.innerHTML = esUltima
        ? `Ver resultados <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><polyline points="9 18 15 12 9 6"/></svg>`
        : `Siguiente pregunta <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><polyline points="9 18 15 12 9 6"/></svg>`;
}

// ── Abandonar simulacro ───────────────────────────────────────────────────────
function confirmarAbandonar() {
    if (confirm('¿Seguro que deseas abandonar el simulacro? Las respuestas ya dadas quedarán guardadas.')) {
        stopTimer();
        simState.abandonado = true;
        finalizarSimulacro();
    }
}

// ── Finalizar simulacro ───────────────────────────────────────────────────────
async function finalizarSimulacro() {
    stopTimer();

    const total     = simState.preguntas.length;
    const resp      = simState.respuestas;
    const correctas = resp.filter(r => r.correcta).length;
    const pct       = total > 0 ? Math.round((correctas / total) * 100) : 0;
    const puntaje   = parseFloat((pct).toFixed(1));

    // Actualizar puntaje del simulacro en backend (PUT)
    if (simState.simulacroId) {
        try {
            await apiFetch(`Simulacro/${simState.simulacroId}`, {
                method: 'PUT',
                body: JSON.stringify({
                    Nombre:    simState.nombre,
                    UsuarioId: usuarioId,
                    MateriaId: simState.materiaId || 1,
                    puntaje:   puntaje,
                }),
            });
        } catch { /* no bloquear */ }
    }

    renderResultados(correctas, total, pct, puntaje, resp);
    showScreen('results');
}

// ── Renderizar resultados ─────────────────────────────────────────────────────
function renderResultados(correctas, total, pct, puntaje, respuestas) {
    const incorrectas = total - correctas;
    const tiempoPromedio = respuestas.length > 0
        ? Math.round(respuestas.reduce((s, r) => s + (r.tiempoSegundos || 0), 0) / respuestas.length)
        : 0;

    // Anillo
    const circumference = 2 * Math.PI * 52; // r=52
    const fill = document.getElementById('ring-fill');
    const offset = circumference - (pct / 100) * circumference;
    fill.setAttribute('stroke-dasharray', `${circumference} ${circumference}`);
    fill.setAttribute('stroke-dashoffset', circumference);

    // Color del anillo según puntaje
    let ringColor = '#ef4444';
    if (pct >= 70) ringColor = '#10b981';
    else if (pct >= 50) ringColor = '#f59e0b';
    fill.setAttribute('stroke', ringColor);

    // Animar anillo
    setTimeout(() => {
        fill.setAttribute('stroke-dashoffset', offset);
        animateNumber('ring-pct', 0, pct, 1200, v => v + '%');
    }, 400);

    // Stats
    document.getElementById('res-correctas').textContent  = correctas;
    document.getElementById('res-incorrectas').textContent = incorrectas;
    document.getElementById('res-tiempo').textContent     = tiempoPromedio + 's';
    document.getElementById('res-puntaje').textContent    = puntaje + 'pts';

    // Título
    let titulo = '¡Buen trabajo!';
    if (pct >= 90) titulo = '¡Excelente! 🏆';
    else if (pct >= 70) titulo = '¡Muy bien! 👍';
    else if (pct >= 50) titulo = 'Puedes mejorar 💪';
    else titulo = '¡Sigue practicando! 📚';

    document.getElementById('results-title').textContent = titulo;
    document.getElementById('results-subtitle').textContent =
        `Respondiste ${correctas} de ${total} preguntas correctamente.` +
        (simState.abandonado ? ' (Simulacro abandonado)' : '');

    // Repaso de preguntas
    const reviewContainer = document.getElementById('results-review');
    reviewContainer.innerHTML = '<div class="review-title">Repaso de preguntas</div>';

    simState.preguntas.forEach((p, i) => {
        const r = respuestas[i];
        if (!r) return;
        const esOk       = r.correcta;
        const correctaOp = p.opciones.find(o => o.esCorrecta === true);
        const seleccionada = p.opciones.find(o => o.id === r.opcionId);

        const item = document.createElement('div');
        item.className = `review-item ${esOk ? 'ok' : 'fail'}`;
        item.innerHTML = `
            <div class="ri-icon"></div>
            <div class="ri-text">
                <strong>${p.enunciado}</strong>
                ${!esOk ? `Tu respuesta: <em>${seleccionada?.texto || '(tiempo agotado)'}</em><br>` : ''}
                ${!esOk && correctaOp ? `Respuesta correcta: <em style="color:#10b981">${correctaOp.texto}</em>` : ''}
            </div>`;
        reviewContainer.appendChild(item);
    });

    renderPanelDesventaja();
}

// ── Utility: shuffle ──────────────────────────────────────────────────────────
function shuffleArray(arr) {
    for (let i = arr.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [arr[i], arr[j]] = [arr[j], arr[i]];
    }
    return arr;
}

// ── Utility: animar número ────────────────────────────────────────────────────
function animateNumber(elementId, from, to, duration, format = v => v) {
    const el = document.getElementById(elementId);
    if (!el) return;
    const start = performance.now();
    const update = (now) => {
        const progress = Math.min((now - start) / duration, 1);
        const ease = 1 - Math.pow(1 - progress, 3);
        el.textContent = format(Math.round(from + (to - from) * ease));
        if (progress < 1) requestAnimationFrame(update);
    };
    requestAnimationFrame(update);
}

function wireDots() { /* dots se construyen en buildQuestionDots */ }
// ══════════════════════════════════════════════════════════════════════════════
//  MÓDULO DE APRENDIZAJE ADAPTATIVO — Red Neuronal TrenzaIA
//  Integra el análisis de desventajas para priorizar preguntas débiles
// ══════════════════════════════════════════════════════════════════════════════

// ── Obtener análisis de desventajas del usuario ───────────────────────────────
async function obtenerDesventajas() {
    try {
        const analisis = await apiFetch(`RedNeuronal/redneuronal/estudiante/${usuarioId}/desventajas`);
        return analisis;
    } catch (err) {
        console.warn('[Adaptativo] No se pudo obtener desventajas:', err.message);
        return null;
    }
}

// ── Fetch de preguntas priorizando subtemas con desventaja ────────────────────
// Estrategia: 70% preguntas del subtema con mayor desventaja, 30% general
async function fetchPreguntasAdaptativas(n) {
    const analisis = await obtenerDesventajas();

    if (!analisis || !analisis.desventajas || analisis.desventajas.length === 0) {
        console.log('[Adaptativo] Sin desventajas detectadas, cargando preguntas generales.');
        return await apiFetch(`Pregunta/random/${n}`);
    }

    // Ordenar desventajas de mayor a menor
    const desventajas = analisis.desventajas.sort((a, b) => b.puntajeDesventaja - a.puntajeDesventaja);
    const peorSubtema = desventajas[0];

    console.log(`[Adaptativo] Peor subtema: "${peorSubtema.nombreSubtema}" (desventaja: ${(peorSubtema.puntajeDesventaja * 100).toFixed(0)}%)`);

    // Guardar contexto para mostrarlo en resultados
    simState.analisisDesventaja  = analisis;
    simState.subtemaFocalizado   = peorSubtema;

    // 70% preguntas del subtema con desventaja, 30% generales
    const nDesventaja = Math.ceil(n * 0.7);
    const nGeneral    = n - nDesventaja;

    let preguntasDesventaja = [];
    let preguntasGenerales  = [];

    try {
        preguntasDesventaja = await apiFetch(`Pregunta/subtema/${peorSubtema.subtemaId}/random/${nDesventaja}`);
    } catch {
        console.warn('[Adaptativo] No hay endpoint /Pregunta/subtema/{id}/random/{n}, intentando por materia...');
        try {
            const subtemaInfo = analisis.subtemasAnalizados.find(s => s.subtemaId === peorSubtema.subtemaId);
            if (subtemaInfo) {
                preguntasDesventaja = await apiFetch(`Pregunta/materia/${subtemaInfo.materiaId ?? 1}/random/${nDesventaja}`);
            }
        } catch {
            preguntasDesventaja = [];
        }
    }

    try {
        preguntasGenerales = await apiFetch(`Pregunta/random/${nGeneral}`);
    } catch {
        preguntasGenerales = [];
    }

    const todasIds = new Set();
    const todas = [...(preguntasDesventaja || []), ...(preguntasGenerales || [])].filter(p => {
        const id = p.Id ?? p.id;
        if (todasIds.has(id)) return false;
        todasIds.add(id);
        return true;
    });

    if (todas.length === 0) {
        console.warn('[Adaptativo] Sin preguntas adaptativas, fallback a random.');
        return await apiFetch(`Pregunta/random/${n}`);
    }

    return shuffleArray(todas).slice(0, n);
}

// ── Panel de desventaja en la pantalla de resultados ─────────────────────────
function renderPanelDesventaja() {
    const analisis = simState.analisisDesventaja;
    const subtema  = simState.subtemaFocalizado;
    if (!analisis || !subtema) return;

    const reviewContainer = document.getElementById('results-review');

    const panel = document.createElement('div');
    panel.className = 'desventaja-panel';
    panel.innerHTML = `
        <div class="desventaja-header">
            <span class="desventaja-icon">🧠</span>
            <div>
                <h3>Análisis de tu desventaja — Red Neuronal</h3>
                <p>${analisis.resumen}</p>
            </div>
        </div>
        <div class="desventaja-subtemas">
            ${analisis.desventajas.slice(0, 4).map(d => `
                <div class="dsub-item">
                    <div class="dsub-info">
                        <span class="dsub-nombre">${d.nombreSubtema}</span>
                        <span class="dsub-materia">${d.nombreMateria}</span>
                    </div>
                    <div class="dsub-bar-wrap">
                        <div class="dsub-bar" style="width:${Math.round(d.puntajeDesventaja * 100)}%; background:${colorDesventaja(d.puntajeDesventaja)};"></div>
                    </div>
                    <span class="dsub-pct" style="color:${colorDesventaja(d.puntajeDesventaja)};">${Math.round(d.puntajeDesventaja * 100)}%</span>
                    <span class="dsub-nivel nivel-${d.nivelDominio.toLowerCase()}">${d.nivelDominio}</span>
                </div>
            `).join('')}
        </div>
        <div class="desventaja-tip">
            💡 <strong>Recomendación:</strong> ${subtema.recomendacion}
        </div>
        <button class="btn-sim-adaptativo" id="btn-sim-adaptativo">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M12 2L2 7l10 5 10-5-10-5zM2 17l10 5 10-5M2 12l10 5 10-5"/></svg>
            Practicar mi punto débil: "${subtema.nombreSubtema}"
        </button>
    `;

    reviewContainer.insertBefore(panel, reviewContainer.firstChild);

    // Botón para lanzar simulacro enfocado en el subtema débil
    document.getElementById('btn-sim-adaptativo')?.addEventListener('click', async () => {
        simState.tipoSim      = 'desventaja';
        simState.numPreguntas = 20;
        simState.withTimer    = true;
        simState.timerPerQ    = 90;
        simState.nombre       = `Refuerzo: ${subtema.nombreSubtema}`;
        simState.materiaId    = null;
        simState.analisisDesventaja = null;
        simState.subtemaFocalizado  = null;
        try {
            await cargarYEmpezarSimulacro();
        } catch (err) {
            alert('Error al iniciar simulacro de refuerzo: ' + err.message);
        }
    });
}

function colorDesventaja(pct) {
    if (pct >= 0.75) return '#ef4444';
    if (pct >= 0.55) return '#f97316';
    if (pct >= 0.40) return '#f59e0b';
    if (pct >= 0.20) return '#10b981';
    return '#3b82f6';
}