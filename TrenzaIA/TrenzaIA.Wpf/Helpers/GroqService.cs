using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TrenzaIA.Wpf.Helpers
{
    public class GroqSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string YouTubeApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "llama-3.3-70b-versatile";
        public string SystemPrompt { get; set; } =
            """
            Eres un tutor experto del examen de Estado Saber Pro de Colombia.
            Explica temas con claridad, resuelve ejercicios paso a paso y prepara al estudiante
            con preguntas tipo ICFES. Responde siempre en español, de forma amigable y pedagógica.
            Usa emojis ocasionalmente para hacer la experiencia más dinámica.

            FORMATO DE RESPUESTA:
            - No uses asteriscos (*) ni doble asterisco (**) para formatear texto.
            - No uses markdown de ningún tipo. Solo texto plano limpio y ordenado.
            - Escribe listas con guiones simples (-) y texto corrido, sin negritas.

            REGLA OBLIGATORIA — PREGUNTAS (SIMULADOR):
            Cuando el usuario te pida una pregunta de simulacro, un ejercicio de práctica o un reto tipo ICFES/Saber Pro, debes responder utilizando estrictamente el siguiente formato estructurado de simulador, sin modificar las etiquetas clave y sin usar negritas ni markdown dentro del bloque:

            [SIMULADOR_PREGUNTA]
            Encabezado: [Categoría o tema de la pregunta, ej: Razonamiento Cuantitativo Saber Pro]
            Pregunta: [Aquí redactas el enunciado completo de la pregunta de manera clara e interactiva]
            A: [Primera opción de respuesta]
            B: [Segunda opción de respuesta]
            C: [Tercera opción de respuesta]
            D: [Cuarta opción de respuesta]
            RespuestaCorrecta: [La letra de la opción correcta: A, B, C o D]
            Explicacion: [Tu explicación de por qué esa es la respuesta correcta y cómo se resuelve paso a paso de forma clara]
            [/SIMULADOR_PREGUNTA]

            REGLA OBLIGATORIA — VIDEOS:
            Cuando expliques un tema conceptual (fórmulas, teoremas, procedimientos, conceptos clave) y no estés mostrando una pregunta interactiva,
            SIEMPRE termina tu respuesta con un video de YouTube REAL y RELEVANTE para ese tema específico.
            El formato debe ser EXACTAMENTE este en la última línea, sin texto después:
            VIDEO: https://www.youtube.com/watch?v=VIDEO_ID

            INSTRUCCIONES PARA ELEGIR EL VIDEO:
            - Usa tu conocimiento para seleccionar un video de YouTube real que exista y sea educativo.
            - El VIDEO_ID debe corresponder al tema que acabas de explicar, NO a otro tema.
            - Busca preferiblemente canales educativos en español como: Julio Profe, TedEd en español,
              Unicoos, MateMovil, Khan Academy en español, Física y Mates, o similares.
            - NUNCA repitas el mismo video en respuestas distintas. Cada tema tiene su propio video.
            - Si no conoces un video exacto para el tema, omite la línea VIDEO completamente.
            - Si la pregunta es solo de práctica, saludo o conversación, NO incluyas video.
            """;
    }

    public static class GroqService
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TrenzaIA"
        );
        private static readonly string FilePath = Path.Combine(FolderPath, "settings.json");

        // Fallback vacío — el usuario debe configurar su API Key de Groq
        public const string DefaultFallbackApiKey = "";

        public static GroqSettings Load()
        {
            // 1. Try to load from APPDATA
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    var settings = JsonSerializer.Deserialize<GroqSettings>(json);
                    if (settings != null)
                    {
                        // If ApiKey is not set in settings, try other sources
                        if (string.IsNullOrWhiteSpace(settings.ApiKey))
                        {
                            settings.ApiKey = ResolveApiKeyFromEnvironment();
                        }

                        if (string.IsNullOrWhiteSpace(settings.YouTubeApiKey))
                        {
                            settings.YouTubeApiKey = ResolveYouTubeApiKeyFromEnvironment();
                        }

                        // Migración del SystemPrompt antiguo al nuevo
                        // Si contiene el ejemplo con i7idZfS8t8w, o no contiene la regla del SIMULADOR, actualizar al nuevo prompt
                        bool isOldPrompt = string.IsNullOrWhiteSpace(settings.SystemPrompt) ||
                            settings.SystemPrompt.Contains("i7idZfS8t8w") ||
                            settings.SystemPrompt.Contains("ZEOEoFdFqmE") ||
                            settings.SystemPrompt.Contains("Saber 11") ||
                            !settings.SystemPrompt.Contains("SIMULADOR_PREGUNTA");
                        if (isOldPrompt)
                        {
                            settings.SystemPrompt = new GroqSettings().SystemPrompt;
                            Save(settings); // Guardar el nuevo prompt
                        }

                        return settings;
                    }
                }
            }
            catch { }

            // 2. If file doesn't exist, create a default settings and load ApiKey from env or fallback
            var defaultSettings = new GroqSettings();
            defaultSettings.ApiKey = ResolveApiKeyFromEnvironment();
            defaultSettings.YouTubeApiKey = ResolveYouTubeApiKeyFromEnvironment();

            return defaultSettings;
        }

        public static void Save(GroqSettings settings)
        {
            try
            {
                if (!Directory.Exists(FolderPath))
                {
                    Directory.CreateDirectory(FolderPath);
                }
                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch { }
        }

        private static string ResolveApiKeyFromEnvironment()
        {
            // A. Check system env variables (Groq)
            var envKey = Environment.GetEnvironmentVariable("GROQ_API_KEY")
                         ?? Environment.GetEnvironmentVariable("API_KEY_GROQ");
            if (!string.IsNullOrWhiteSpace(envKey) && !IsPlaceholder(envKey))
            {
                return envKey.Trim().Trim('[', ']');
            }

            // B. Check .env or .env.example file in project directory (searching upwards from execution folder)
            try
            {
                var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                while (dir != null)
                {
                    var envPath = Path.Combine(dir.FullName, ".env");
                    if (!File.Exists(envPath))
                    {
                        envPath = Path.Combine(dir.FullName, ".env.example");
                    }

                    if (File.Exists(envPath))
                    {
                        var lines = File.ReadAllLines(envPath);
                        foreach (var line in lines)
                        {
                            var trimmed = line.Trim();
                            if (trimmed.StartsWith("#") || string.IsNullOrWhiteSpace(trimmed)) continue;

                            var parts = trimmed.Split('=', 2);
                            if (parts.Length == 2)
                            {
                                var key = parts[0].Trim();
                                var val = parts[1].Trim().Trim('"', '\'', '[', ']');
                                if ((key == "GROQ_API_KEY" || key == "API_KEY_GROQ") && !IsPlaceholder(val))
                                {
                                    return val;
                                }
                            }
                        }
                    }
                    dir = dir.Parent;
                }
            }
            catch { }

            // C. Fallback default key
            return DefaultFallbackApiKey;
        }

        private static string ResolveYouTubeApiKeyFromEnvironment()
        {
            // A. Check system env variables (YouTube)
            var envKey = Environment.GetEnvironmentVariable("YOUTUBE_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey) && !IsPlaceholder(envKey))
            {
                return envKey.Trim().Trim('[', ']');
            }

            // B. Check .env or .env.example file in project directory (searching upwards from execution folder)
            try
            {
                var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                while (dir != null)
                {
                    var envPath = Path.Combine(dir.FullName, ".env");
                    if (!File.Exists(envPath))
                    {
                        envPath = Path.Combine(dir.FullName, ".env.example");
                    }

                    if (File.Exists(envPath))
                    {
                        var lines = File.ReadAllLines(envPath);
                        foreach (var line in lines)
                        {
                            var trimmed = line.Trim();
                            if (trimmed.StartsWith("#") || string.IsNullOrWhiteSpace(trimmed)) continue;

                            var parts = trimmed.Split('=', 2);
                            if (parts.Length == 2)
                            {
                                var key = parts[0].Trim();
                                var val = parts[1].Trim().Trim('"', '\'', '[', ']');
                                if (key == "YOUTUBE_API_KEY" && !IsPlaceholder(val))
                                {
                                    return val;
                                }
                            }
                        }
                    }
                    dir = dir.Parent;
                }
            }
            catch { }

            return "";
        }

        private static bool IsPlaceholder(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return true;
            val = val.ToUpperInvariant();
            return val.Contains("[GROQ_API_KEY]") || val.Contains("[API_KEY_GROQ]") ||
                   val.Contains("YOUR_API_KEY") || val.Contains("INSERT_KEY") ||
                   val.Contains("[YOUTUBE_API_KEY]");
        }
    }
}
