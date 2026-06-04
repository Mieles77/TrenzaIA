// app.js
document.addEventListener('DOMContentLoaded', () => {

    // ── CONFIGURACIÓN DE API ──────────────────────────────────────────────────
    const API_BASE_URL = 'https://trenzaia.onrender.com/api';
    let authToken = localStorage.getItem('trenza_token');
    let usuarioId = parseInt(localStorage.getItem('trenza_usuario_id') || '0');

    // ── DOM ELEMENTS ──────────────────────────────────────────────────────────
    const viewLogin  = document.getElementById('view-login');
    const viewApp    = document.getElementById('view-app');
    const loginForm  = document.getElementById('login-form');
    const loginError = document.getElementById('login-error');
    const logoutBtn  = document.getElementById('logout-btn');

    const navItems       = document.querySelectorAll('.nav-item');
    const moduleContents = document.querySelectorAll('.module-content');

    // ── INICIALIZACIÓN SPA ────────────────────────────────────────────────────
    if (authToken && usuarioId > 0) {
        showApp();
    } else {
        viewLogin.style.display = 'flex';
        viewApp.style.display   = 'none';
    }

    // ── TOGGLE ENTRE LOGIN Y REGISTRO ─────────────────────────────────────────
    const registerForm  = document.getElementById('register-form');
    const showRegisterBtn = document.getElementById('show-register');
    const showLoginBtn    = document.getElementById('show-login');
    const cardTitle       = viewLogin.querySelector('h2');

    showRegisterBtn.addEventListener('click', (e) => {
        e.preventDefault();
        loginForm.style.display    = 'none';
        registerForm.style.display = 'block';
        cardTitle.textContent      = 'Crear Usuario';
        loadCarreras();
    });

    showLoginBtn.addEventListener('click', (e) => {
        e.preventDefault();
        registerForm.style.display = 'none';
        loginForm.style.display    = 'block';
        cardTitle.textContent      = 'Iniciar Sesión';
    });

    // ── HELPER: decodificar JWT para extraer el usuarioId (sub) ──────────────
    function parseJwtPayload(token) {
        try {
            const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
            return JSON.parse(atob(base64));
        } catch {
            return null;
        }
    }

    // ── LOGIN ─────────────────────────────────────────────────────────────────
    loginForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const email    = document.getElementById('login-email').value;
        const password = document.getElementById('login-password').value;
        const btn      = loginForm.querySelector('button');

        try {
            btn.textContent = 'Ingresando...';
            btn.disabled    = true;
            
            const response = await fetch(`${API_BASE_URL}/Auth/login`, {
                method:  'POST',
                headers: { 'Content-Type': 'application/json' },
                body:    JSON.stringify({
                    CorreoElectronico: email,
                    Contraseña:        password
                })
            });

            if (response.ok) {
                const data = await response.json();
                authToken = data.token;
                localStorage.setItem('trenza_token', authToken);

                // Extraer usuarioId del JWT
                const payload = parseJwtPayload(authToken);
                usuarioId = payload
                    ? (parseInt(payload.sub) || parseInt(payload.nameid) || parseInt(payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']) || 0)
                    : 0;
                localStorage.setItem('trenza_usuario_id', usuarioId);

                loginError.style.display = 'none';
                showApp();
            } else {
                const err = await response.text();
                throw new Error(err || 'Credenciales inválidas.');
            }
        } catch {
            loginError.textContent  = 'Correo o contraseña incorrectos. Verifica que el backend esté activo (puerto 5121).';
            loginError.style.display = 'block';
        } finally {
            btn.textContent = 'Ingresar';
            btn.disabled    = false;
        }
    });

    // ── CARGAR CARRERAS EN EL SELECT ──────────────────────────────────────────
    async function loadCarreras() {
        const select = document.getElementById('reg-carrera');
        if (!select) return;

        select.innerHTML = '<option value="">Cargando carreras...</option>';
        select.disabled  = true;

        try {
            const res = await fetch(`${API_BASE_URL}/Carrera`, {
                headers: { 'Content-Type': 'application/json' }
            });

            if (!res.ok) throw new Error(`HTTP ${res.status}`);
            const carreras = await res.json();

            select.innerHTML = '<option value="">-- Selecciona tu carrera --</option>';
            carreras.forEach(c => {
                const opt = document.createElement('option');
                // Ajustar según el campo que devuelva el backend (nombre, Nombre, carrera, etc.)
                opt.value       = c.id ?? c.Id;
                opt.textContent = c.nombre || c.Nombre || c.descripcion || `Carrera ${c.id}`;
                select.appendChild(opt);
            });
        } catch (err) {
            console.warn('No se pudo cargar carreras desde /api/Carrera:', err);
            // Fallback: permitir escritura si el endpoint no existe aún
            const parent = select.parentElement;
            const input  = document.createElement('input');
            input.type        = 'text';
            input.id          = 'reg-carrera';
            input.required    = true;
            input.placeholder = 'Ej. Ingeniería en Sistemas';
            input.className   = select.className;
            parent.replaceChild(input, select);
        } finally {
            const el = document.getElementById('reg-carrera');
            if (el) el.disabled = false;
        }
    }

    // ── REGISTRO ──────────────────────────────────────────────────────────────
    registerForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const btn        = registerForm.querySelector('button');
        const errorMsg   = document.getElementById('register-error');
        const successMsg = document.getElementById('register-success');

        // Campos que el backend AuthController espera
        const payload = {
            Nombre:            document.getElementById('reg-nombre').value,
            CorreoElectronico: document.getElementById('reg-email').value,
            Contraseña:        document.getElementById('reg-password').value,
            CarreraId:         parseInt(document.getElementById('reg-carrera').value, 10)
        };

        try {
            btn.textContent  = 'Registrando...';
            btn.disabled     = true;
            errorMsg.style.display   = 'none';
            successMsg.style.display = 'none';

            const response = await fetch(`${API_BASE_URL}/Auth/register`, {
                method:  'POST',
                headers: { 'Content-Type': 'application/json' },
                body:    JSON.stringify(payload)
            });

            if (response.ok) {
                successMsg.textContent   = '¡Usuario creado con éxito! Ya puedes iniciar sesión.';
                successMsg.style.display = 'block';
                registerForm.reset();
                setTimeout(() => showLoginBtn.click(), 2500);
            } else if (response.status === 409) {
                throw new Error('Este correo ya está registrado. Intenta iniciar sesión.');
            } else {
                const err = await response.text();
                throw new Error(err || 'Error al crear cuenta.');
            }
        } catch (error) {
            errorMsg.textContent   = error.message || 'Error conectando al backend.';
            errorMsg.style.display = 'block';
        } finally {
            btn.textContent = 'Crear Cuenta';
            btn.disabled    = false;
        }
    });

    // ── LOGOUT ────────────────────────────────────────────────────────────────
    logoutBtn.addEventListener('click', () => {
        localStorage.removeItem('trenza_token');
        localStorage.removeItem('trenza_usuario_id');
        authToken = null;
        usuarioId = 0;
        viewLogin.style.display = 'flex';
        viewApp.style.display   = 'none';
        // Ocultar el chatbot flotante al cerrar sesión
        const wrapper = document.getElementById('chatbot-wrapper');
        if (wrapper) wrapper.style.display = 'none';
    });

    function showApp() {
        viewLogin.style.display = 'none';
        viewApp.style.display   = 'flex';
        // Mostrar el chatbot flotante al ingresar
        const wrapper = document.getElementById('chatbot-wrapper');
        if (wrapper) wrapper.style.display = 'block';
        loadDashboardStats();
    }

    // ── NAVEGACIÓN SPA ────────────────────────────────────────────────────────
    navItems.forEach(item => {
        item.addEventListener('click', () => {
            navItems.forEach(n => n.classList.remove('active'));
            item.classList.add('active');
            moduleContents.forEach(m => m.style.display = 'none');

            const targetId = item.getAttribute('data-target');
            document.getElementById(targetId).style.display = 'block';

            if (targetId === 'simulacros-content') {
                window.location.href = 'Simulacro/Simulacro.html';
                return;
            }

            if (targetId === 'subtemas-content')   fetchSubtemas();
            if (targetId === 'opciones-content')   fetchOpciones();

            if (window.innerWidth <= 768) {
                document.querySelector('.sidebar').classList.remove('open');
            }
        });
    });

    // ── SIDEBAR MÓVIL ─────────────────────────────────────────────────────────
    const mobileMenuBtn = document.getElementById('mobile-menu-toggle');
    const sidebar       = document.querySelector('.sidebar');
    if (mobileMenuBtn) {
        mobileMenuBtn.addEventListener('click', () => sidebar.classList.toggle('open'));
    }

    // ── HELPER: fetch autenticado ─────────────────────────────────────────────
    async function apiFetch(endpoint, options = {}) {
        try {
            const res = await fetch(`${API_BASE_URL}/${endpoint}`, {
                ...options,
                headers: {
                    'Authorization': `Bearer ${authToken}`,
                    'Content-Type':  'application/json',
                    ...(options.headers || {})
                }
            });

            if (res.status === 401) {
                // Token expirado: volver a login
                logoutBtn.click();
                return null;
            }
            if (!res.ok) throw new Error(`HTTP ${res.status}`);
            const text = await res.text();
            return text ? JSON.parse(text) : [];
        } catch (err) {
            console.error(`Error en ${endpoint}:`, err);
            return null;
        }
    }

    // ── DASHBOARD ─────────────────────────────────────────────────────────────
    async function loadDashboardStats() {
        if (!usuarioId) return;

        // Simulacros del usuario autenticado
        const simulacros = await apiFetch(`Simulacro/usuario/${usuarioId}`);
        // Subtemas generales
        const subtemas   = await apiFetch('Subtema');

        document.getElementById('stat-simulacros').textContent =
            simulacros ? simulacros.length : '0';
        document.getElementById('stat-subtemas').textContent =
            subtemas   ? subtemas.length   : '0';
    }

    // ── SIMULACROS ────────────────────────────────────────────────────────────
    async function fetchSimulacros() {
        const container = document.getElementById('simulacros-list');
        container.innerHTML = '<p>Cargando simulacros...</p>';

        if (!usuarioId) {
            container.innerHTML = '<p class="error-msg">No se encontró sesión activa.</p>';
            return;
        }

        const data = await apiFetch(`Simulacro/usuario/${usuarioId}`);
        container.innerHTML = '';

        if (!data) {
            container.innerHTML = '<p class="error-msg">Error conectando con el servidor. Verifica que el backend esté activo.</p>';
            return;
        }

        if (data.length === 0) {
            container.innerHTML = '<p style="color: var(--text-secondary);">Aún no tienes simulacros completados.</p>';
            return;
        }

        data.forEach(item => {
            const fecha = item.createdAt
                ? new Date(item.createdAt).toLocaleDateString('es-ES', { day: '2-digit', month: 'short' })
                : '';
            container.appendChild(createCard(
                item.nombre || 'Simulacro',
                `${fecha ? fecha + ' · ' : ''}${item.puntaje ?? ''} pts`,
                'simulacro/simulacro.html'
            ));
        });
    }

    // ── SUBTEMAS ──────────────────────────────────────────────────────────────
    async function fetchSubtemas() {
        const container = document.getElementById('subtemas-list');
        container.innerHTML = '<p>Cargando subtemas...</p>';

        const data = await apiFetch('Subtema');
        container.innerHTML = '';

        if (!data) {
            container.innerHTML = '<p class="error-msg">Error conectando con SubtemaController.</p>';
            return;
        }

        if (data.length === 0) {
            container.innerHTML = '<p style="color: var(--text-secondary);">No hay subtemas disponibles.</p>';
            return;
        }

        data.forEach(item => {
            container.appendChild(createCard(item.nombre || 'Subtema', item.descripcion || ''));
        });
    }

    // ── OPCIONES ──────────────────────────────────────────────────────────────
    async function fetchOpciones() {
        const container = document.getElementById('opciones-list');
        container.innerHTML = '<p>Cargando opciones...</p>';

        const data = await apiFetch('Opcion');
        container.innerHTML = '';

        if (!data) {
            container.innerHTML = '<p class="error-msg">Error conectando con OpcionController.</p>';
            return;
        }

        if (data.length === 0) {
            container.innerHTML = `
                <div style="display:flex; justify-content:space-between; align-items:center; padding:10px; border-bottom:1px solid rgba(255,255,255,0.1);">
                    <span>Notificaciones Push</span><input type="checkbox" checked>
                </div>
                <div style="display:flex; justify-content:space-between; align-items:center; padding:10px;">
                    <span>Sincronizar con Escritorio</span><input type="checkbox" checked>
                </div>`;
            return;
        }

        data.forEach(opc => {
            container.innerHTML += `<div style="padding:10px; border-bottom:1px solid rgba(255,255,255,0.1);">${opc.nombre || opc.texto || 'Opción'}</div>`;
        });
    }

    // ── UI HELPER ─────────────────────────────────────────────────────────────
    function createCard(title, subtitle, href = null) {
    const div = document.createElement('div');
    div.className = 'data-card glass-panel card-hover';
    div.innerHTML = `
        <h3>${title}</h3>
        <p>${subtitle}</p>
        <button class="btn-primary" style="margin-top:auto;">Abrir</button>
    `;
    if (href) {
        div.querySelector('button').addEventListener('click', () => window.location.href = href);
    }
    return div;
}
});

// ── CONTROL DE APERTURA Y CIERRE DEL CHATBOT FLOTANTE ──
document.addEventListener('DOMContentLoaded', () => {
    const launcher = document.getElementById('chatbot-launcher');
    const container = document.getElementById('chatbot-container');
    const wrapper = document.getElementById('chatbot-wrapper');

    if (launcher && container) {
        // Al hacer clic en el círculo flotante (Cerebro)
        launcher.addEventListener('click', (e) => {
            e.stopPropagation(); // Evita que el clic se propague al resto de la página
            container.classList.toggle('open'); // Abre o cierra la mini-ventana
            
            // Oculta el punto verde de notificación la primera vez que se abre
            const notification = launcher.querySelector('.launcher-notification');
            if (notification) notification.style.display = 'none';
        });

        // Si la ventana está abierta y haces clic en cualquier otra parte del dashboard, se cierra
        document.addEventListener('click', (e) => {
            if (!container.contains(e.target) && e.target !== launcher) {
                container.classList.remove('open');
            }
        });
    }

    // Validación por si el estudiante recarga la página y ya tiene token en el navegador
    if (localStorage.getItem('trenza_token') && wrapper) {
        wrapper.style.display = 'block';
    }
});