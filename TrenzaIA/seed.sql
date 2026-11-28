-- 1. CARRERAS
INSERT INTO "CARRERAS" ("Id", "Nombre", "CreatedAt", "UpdatedAt") VALUES (1, 'Ingeniería de Sistemas', SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "CARRERAS" ("Id", "Nombre", "CreatedAt", "UpdatedAt") VALUES (2, 'Derecho', SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "CARRERAS" ("Id", "Nombre", "CreatedAt", "UpdatedAt") VALUES (3, 'Administración de Empresas', SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "CARRERAS" ("Id", "Nombre", "CreatedAt", "UpdatedAt") VALUES (4, 'General / Saber 11', SYSTIMESTAMP, SYSTIMESTAMP);

-- 2. MATERIAS
INSERT INTO "MATERIAS" ("Id", "Nombre", "CarreraId", "CreatedAt", "UpdatedAt") VALUES (1, 'Razonamiento Cuantitativo', 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "MATERIAS" ("Id", "Nombre", "CarreraId", "CreatedAt", "UpdatedAt") VALUES (2, 'Lectura Crítica', 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "MATERIAS" ("Id", "Nombre", "CarreraId", "CreatedAt", "UpdatedAt") VALUES (3, 'Competencias Ciudadanas', 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "MATERIAS" ("Id", "Nombre", "CarreraId", "CreatedAt", "UpdatedAt") VALUES (4, 'Inglés', 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "MATERIAS" ("Id", "Nombre", "CarreraId", "CreatedAt", "UpdatedAt") VALUES (5, 'Formulación de Proyectos de Ingeniería', 1, SYSTIMESTAMP, SYSTIMESTAMP);

-- 3. SUBTEMAS
INSERT INTO "SUBTEMAS" ("Id", "Nombre", "MateriaId", "CreatedAt", "UpdatedAt") VALUES (1, 'Interpretación y Representación de Datos', 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "SUBTEMAS" ("Id", "Nombre", "MateriaId", "CreatedAt", "UpdatedAt") VALUES (2, 'Álgebra y Cálculo Básico', 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "SUBTEMAS" ("Id", "Nombre", "MateriaId", "CreatedAt", "UpdatedAt") VALUES (3, 'Geometría y Estadística', 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "SUBTEMAS" ("Id", "Nombre", "MateriaId", "CreatedAt", "UpdatedAt") VALUES (4, 'Comprensión Literal e Inferencial', 2, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "SUBTEMAS" ("Id", "Nombre", "MateriaId", "CreatedAt", "UpdatedAt") VALUES (5, 'Evaluación Crítica de Argumentos', 2, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "SUBTEMAS" ("Id", "Nombre", "MateriaId", "CreatedAt", "UpdatedAt") VALUES (6, 'Ciclo de Vida y Viabilidad Técnica', 5, SYSTIMESTAMP, SYSTIMESTAMP);

-- 4. PREGUNTAS
INSERT INTO "PREGUNTAS" ("Id", "Nombre", "Enunciado", "justificacion", "dificultadPregunta", "SubtemaId", "CreatedAt", "UpdatedAt")
VALUES (
    1,
    'Porcentajes y Descuentos',
    'Una tienda de tecnología ofrece un descuento del 20% sobre un portátil que cuesta $2.500.000. Si adicionalmente se aplica un 10% de descuento sobre el precio ya rebajado por pago en efectivo, ¿cuál es el valor final a pagar?',
    'El primer descuento reduce el precio a $2.000.000 (80% de $2.500.000). El segundo descuento del 10% sobre $2.000.000 equivale a $200.000, dejando un valor final de $1.800.000.',
    1, 1, SYSTIMESTAMP, SYSTIMESTAMP
);

INSERT INTO "PREGUNTAS" ("Id", "Nombre", "Enunciado", "justificacion", "dificultadPregunta", "SubtemaId", "CreatedAt", "UpdatedAt")
VALUES (
    2,
    'Probabilidad Condicional Simple',
    'En una urna hay 4 balotas rojas, 6 azules y 10 verdes. Si se extrae una balota al azar y se sabe que no es verde, ¿cuál es la probabilidad de que sea roja?',
    'Al descartar las 10 verdes, el espacio muestral se reduce a 10 balotas (4 rojas + 6 azules). La probabilidad de sacar roja es 4/10 = 0.4 (40%).',
    2, 3, SYSTIMESTAMP, SYSTIMESTAMP
);

INSERT INTO "PREGUNTAS" ("Id", "Nombre", "Enunciado", "justificacion", "dificultadPregunta", "SubtemaId", "CreatedAt", "UpdatedAt")
VALUES (
    3,
    'Identificación de Tesis',
    'En un ensayo argumentativo sobre el impacto de la inteligencia artificial en la educación, el autor afirma: "Aunque las herramientas generativas automatizan la redacción básica, el pensamiento crítico sigue siendo irremplazable en el aula". ¿Cuál es la intención principal de esta afirmación?',
    'El autor contrasta una capacidad técnica de la IA con una habilidad humana fundamental para sostener que el rol formativo del pensamiento crítico mantiene su vigencia.',
    1, 5, SYSTIMESTAMP, SYSTIMESTAMP
);

INSERT INTO "PREGUNTAS" ("Id", "Nombre", "Enunciado", "justificacion", "dificultadPregunta", "SubtemaId", "CreatedAt", "UpdatedAt")
VALUES (
    4,
    'Evaluación de Riesgos en Proyectos',
    'Durante la fase de planificación de un sistema de información, el equipo detecta que la API externa de pagos tiene alta latencia en horas pico. ¿Cuál es la acción más adecuada dentro de la gestión de riesgos?',
    'Registrar el riesgo en la matriz, evaluar su impacto y definir un plan de mitigación (como implementar colas asíncronas o timeouts con reintentos) antes del despliegue.',
    3, 6, SYSTIMESTAMP, SYSTIMESTAMP
);

-- 5. OPCIONES
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (1, '$1.750.000', 0, 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (2, '$1.800.000', 1, 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (3, '$1.850.000', 0, 1, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (4, '$2.000.000', 0, 1, SYSTIMESTAMP, SYSTIMESTAMP);

INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (5, '20%', 0, 2, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (6, '40%', 1, 2, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (7, '50%', 0, 2, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (8, '60%', 0, 2, SYSTIMESTAMP, SYSTIMESTAMP);

INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (9, 'Prohibir el uso de inteligencia artificial en las universidades.', 0, 3, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (10, 'Defender que el desarrollo del pensamiento crítico sigue siendo esencial pese a la automatización.', 1, 3, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (11, 'Demostrar que la IA redacta mejor que cualquier estudiante.', 0, 3, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (12, 'Criticar el costo de las licencias de software educativo.', 0, 3, SYSTIMESTAMP, SYSTIMESTAMP);

INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (13, 'Ignorar el problema hasta que los usuarios reporten fallos en producción.', 0, 4, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (14, 'Documentar el riesgo y diseñar un mecanismo de mitigación técnica como procesamiento asíncrono.', 1, 4, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (15, 'Cancelar todo el proyecto inmediatamente.', 0, 4, SYSTIMESTAMP, SYSTIMESTAMP);
INSERT INTO "OPCIONES" ("Id", "Texto", "EsCorrecta", "PreguntaId", "CreatedAt", "UpdatedAt") VALUES (16, 'Aumentar el presupuesto de marketing para compensar la lentitud.', 0, 4, SYSTIMESTAMP, SYSTIMESTAMP);

-- 6. USUARIOS
INSERT INTO "USUARIOS" ("Id", "Nombre", "CorreoElectronico", "Contraseña", "CarreraId", "CreatedAt", "UpdatedAt")
VALUES (1, 'Estudiante Prueba', 'prueba@trenzaia.com', '$2a$11$EjemploDeHashBCryptParaPruebasLocales1234567890', 1, SYSTIMESTAMP, SYSTIMESTAMP);

COMMIT;

-- 7. SINCRONIZAR SECUENCIAS IDENTITY
ALTER TABLE "CARRERAS" MODIFY "Id" GENERATED BY DEFAULT ON NULL AS IDENTITY (START WITH LIMIT VALUE);
ALTER TABLE "MATERIAS" MODIFY "Id" GENERATED BY DEFAULT ON NULL AS IDENTITY (START WITH LIMIT VALUE);
ALTER TABLE "SUBTEMAS" MODIFY "Id" GENERATED BY DEFAULT ON NULL AS IDENTITY (START WITH LIMIT VALUE);
ALTER TABLE "PREGUNTAS" MODIFY "Id" GENERATED BY DEFAULT ON NULL AS IDENTITY (START WITH LIMIT VALUE);
ALTER TABLE "OPCIONES" MODIFY "Id" GENERATED BY DEFAULT ON NULL AS IDENTITY (START WITH LIMIT VALUE);
ALTER TABLE "USUARIOS" MODIFY "Id" GENERATED BY DEFAULT ON NULL AS IDENTITY (START WITH LIMIT VALUE);
