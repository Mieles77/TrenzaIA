using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TrenzaIA.Wpf.Helpers
{
    public class GeminiSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "google/gemini-2.5-flash";
        public string SystemPrompt { get; set; } = 
            "Eres un tutor experto de Matemáticas para el examen ICFES Saber 11 de Colombia.\n" +
            "Explica temas con claridad, resuelve ejercicios paso a paso y prepara al estudiante\n" +
            "con preguntas tipo ICFES.\n" +
            "Responde siempre en español.";
    }

    public static class GeminiSettingsStore
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TrenzaIA"
        );
        private static readonly string FilePath = Path.Combine(FolderPath, "settings.json");

        // Fallback hardcoded API key from original codebase
        public const string DefaultFallbackApiKey = "AIzaSyAZLBisG3523odoVq2u4K2L5EC1ohEuD0U";

        public static GeminiSettings Load()
        {
            // 1. Try to load from APPDATA
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    var settings = JsonSerializer.Deserialize<GeminiSettings>(json);
                    if (settings != null)
                    {
                        // If ApiKey is not set in settings, try other sources
                        if (string.IsNullOrWhiteSpace(settings.ApiKey))
                        {
                            settings.ApiKey = ResolveApiKeyFromEnvironment();
                        }
                        return settings;
                    }
                }
            }
            catch { }

            // 2. If file doesn't exist, create a default settings and load ApiKey from env or fallback
            var defaultSettings = new GeminiSettings();
            defaultSettings.ApiKey = ResolveApiKeyFromEnvironment();
            
            return defaultSettings;
        }

        public static void Save(GeminiSettings settings)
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
            // A. Check system env variables
            var envKey = Environment.GetEnvironmentVariable("API_KEY_OPENROUTER") 
                         ?? Environment.GetEnvironmentVariable("OPENROUTER_API_KEY")
                         ?? Environment.GetEnvironmentVariable("API_KEY_GEMINI") 
                         ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");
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
                                if ((key == "API_KEY_OPENROUTER" || key == "OPENROUTER_API_KEY" || key == "API_KEY_GEMINI" || key == "GEMINI_API_KEY") && !IsPlaceholder(val))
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

        private static bool IsPlaceholder(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return true;
            val = val.ToUpperInvariant();
            return val.Contains("[GCP_API_KEY]") || val.Contains("[API_KEY_GEMINI]") || 
                   val.Contains("[API_KEY_OPENROUTER]") || val.Contains("[OPENROUTER_API_KEY]") ||
                   val.Contains("YOUR_API_KEY") || val.Contains("INSERT_KEY");
        }
    }
}
