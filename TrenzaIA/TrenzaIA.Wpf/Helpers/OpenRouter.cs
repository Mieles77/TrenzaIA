using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace TrenzaIA.Wpf.Helpers
{
    public class OpenRouterService
    {
        private readonly HttpClient _http = new();

        public string ApiKey { get; private set; } = string.Empty;
        public string Model { get; private set; } = "llama-3.3-70b-versatile";
        public string SystemPrompt { get; private set; } = string.Empty;

        public void Configure(string apiKey, string model, string systemPrompt)
        {
            ApiKey = apiKey;
            Model = model;
            SystemPrompt = systemPrompt;
        }

        public async Task<string> SendMessageAsync(List<ApiMessage> history)
        {
            if (string.IsNullOrWhiteSpace(ApiKey))
                throw new Exception("La API Key de Groq no está configurada. Por favor, configúrala en el archivo .env.");

            // Convertir historial al formato "messages" estándar de OpenAI
            var messages = new List<object>
            {
                new { role = "system", content = SystemPrompt }
            };

            foreach (var m in history)
            {
                messages.Add(new
                {
                    role = m.role == "assistant" ? "assistant" : "user",
                    content = m.content
                });
            }

            var body = new
            {
                model = Model,
                messages = messages
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
            request.Headers.Add("Authorization", $"Bearer {ApiKey}");
            request.Content = JsonContent.Create(body);

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    using var errDoc = JsonDocument.Parse(json);
                    if (errDoc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        if (errorProp.TryGetProperty("message", out var messageProp))
                        {
                            throw new Exception(messageProp.GetString());
                        }
                        if (errorProp.TryGetProperty("metadata", out var metadataProp) &&
                            metadataProp.TryGetProperty("raw", out var rawProp))
                        {
                            throw new Exception(rawProp.GetString());
                        }
                    }
                }
                catch (Exception ex) when (!(ex is Exception && ex.Message == json)) { }
                throw new Exception(json);
            }

            using var doc = JsonDocument.Parse(json);
            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "Sin respuesta.";
        }

        public async Task<(bool Success, string ErrorMessage)> TestConnectionAsync(string apiKey, string model)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return (false, "La API Key no puede estar vacía.");
            }

            var messages = new[]
            {
                new { role = "user", content = "Hola" }
            };

            var body = new
            {
                model = model,
                messages = messages
            };

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
                request.Headers.Add("Authorization", $"Bearer {apiKey}");
                request.Content = JsonContent.Create(body);

                var response = await _http.SendAsync(request);
                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(json);
                    var text = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();
                    return (!string.IsNullOrEmpty(text), string.IsNullOrEmpty(text) ? "Sin respuesta del modelo." : string.Empty);
                }
                else
                {
                    string errorMessage = string.Empty;
                    try
                    {
                        using var errDoc = JsonDocument.Parse(json);
                        if (errDoc.RootElement.TryGetProperty("error", out var errorProp) &&
                            errorProp.TryGetProperty("message", out var messageProp))
                        {
                            errorMessage = messageProp.GetString() ?? "Error de Groq.";
                        }
                        else
                        {
                            errorMessage = json;
                        }
                    }
                    catch
                    {
                        errorMessage = json;
                    }
                    return (false, errorMessage);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<string?> ExtractTopicAsync(string userQuestion, string assistantReply)
        {
            if (string.IsNullOrWhiteSpace(ApiKey))
                return null;

            var messages = new List<object>
            {
                new 
                { 
                    role = "system", 
                    content = "Dada la siguiente pregunta del estudiante y la explicación del tutor sobre las pruebas Saber Pro de Colombia, determina el tema principal de estudio. Responde ÚNICAMENTE con los términos de búsqueda óptimos en español para encontrar un videotutorial educativo en YouTube orientado a la preparación de las pruebas Saber Pro o ICFES (de 3 a 5 palabras), sin comillas, sin introducción y sin punto final. Ejemplos: \"lectura critica saber pro\", \"razonamiento cuantitativo saber pro\", \"regla de tres icfes\", \"competencias ciudadanas saber pro\"." 
                },
                new 
                { 
                    role = "user", 
                    content = $"Pregunta del estudiante: {userQuestion}\nExplicación del tutor: {assistantReply}" 
                }
            };

            var body = new
            {
                model = Model,
                messages = messages,
                temperature = 0.1
            };

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
                request.Headers.Add("Authorization", $"Bearer {ApiKey}");
                request.Content = JsonContent.Create(body);

                var response = await _http.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    var content = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();
                    
                    if (!string.IsNullOrWhiteSpace(content))
                    {
                        var clean = content.Trim('"', '\'', '.', ' ', '\n', '\r');
                        if (clean.StartsWith("Tema:", StringComparison.OrdinalIgnoreCase))
                        {
                            clean = clean.Substring(5).Trim();
                        }
                        return clean;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[OpenRouterService] Error al extraer tema: {ex.Message}");
            }

            return null;
        }
    }


    public class ApiMessage
    {
        public string role { get; set; } = string.Empty;
        public string content { get; set; } = string.Empty;
    }
}