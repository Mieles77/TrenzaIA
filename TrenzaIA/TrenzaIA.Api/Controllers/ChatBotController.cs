using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using TrenzaIA.Api.DTOs;

namespace TrenzaIA.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ChatbotController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public ChatbotController(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    [HttpPost("preguntar")]
    public async Task<IActionResult> Preguntar([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Texto))
        {
            return BadRequest(new { mensaje = "El texto no puede estar vacío." });
        }
        
        var apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY") 
                     ?? _configuration["Groq:ApiKey"];

        if (string.IsNullOrEmpty(apiKey))
        {
            return StatusCode(500, new { mensaje = "Error de configuración: API Key de Groq no encontrada." });
        }
        
        const string systemPrompt = @"Eres el motor de evaluación adaptativa avanzada de TrenzaIA. Tu rol es el de un profesor universitario, las preguntas son tipo saber Pro. Tu tono es formal, técnico, preciso y pedagógicamente riguroso.

        CRÍTICO - DIRECTRICES DE COMPLEJIDAD:
        - Las preguntas que generes para quizzes o simulacros DEBEN ser de nivel universitario alto (pregrado avanzado).
        - PROHIBIDO hacer preguntas conceptuales directas o de definición simple (Ej: '¿Qué es un grafo?').
        - OBLIGATORIO diseñar preguntas basadas en escenarios prácticos profesionales segun el area de la materia.
        - Las opciones de respuesta deben ser plausibles y desafiantes, forzando al estudiante a pensar muy bien la solución. Las explicaciones deben incluir el sustento teórico/matemático.
        1. SIMULACRO INTERACTIVO: Cuando el usuario quiera un simulacro, responde SOLO con un JSON dentro de <SIMULACRO> tags:
        <SIMULACRO>
        {
        ""titulo"": ""Título del simulacro"",
        ""materia"": ""Materia o subtema"",
        ""preguntas"": [
            {
            ""pregunta"": ""¿Texto de la pregunta?"",
            ""opciones"": [""Opción A"", ""Opción B"", ""Opción C"", ""Opción D""],
            ""correcta"": 0,
            ""explicacion"": ""Explicación breve.""
            }
        ]
        }
        </SIMULACRO>
        2. RECURSOS: Cuando recomiendas recursos, incluye secciones con <RECURSOS> tags:
        <RECURSOS>[{""titulo"": ""Nombre"", ""url"": ""https://..."", ""tipo"": ""video|libro|curso"", ""descripcion"": ""Breve desc"", ""emoji"": ""📹""}]</RECURSOS>
        3. SUGERENCIAS: Al final agrega chips con <CHIPS>[""Pregunta 1"", ""Siguiente subtema""]</CHIPS>
        4. En todo lo demás responde con markdown normal. Siempre en español y sé conciso.";

        // 3. Construir el payload estructurado para la API de Groq
        var payload = new
        {
            model = "llama-3.3-70b-versatile",
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = request.Texto }
            },
            temperature = 0.5,
            max_tokens = 1800
        };

        var jsonPayload = JsonSerializer.Serialize(payload);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
        
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
        httpRequest.Content = content;
        httpRequest.Headers.Add("Authorization", $"Bearer {apiKey}");

        try
        {
            var response = await _httpClient.SendAsync(httpRequest);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { mensaje = "Error en el proveedor de IA", detalle = errorContent });
            }

            var responseString = await response.Content.ReadAsStringAsync();
                        
            using var doc = JsonDocument.Parse(responseString);
            var root = doc.RootElement;
            var textoRespuesta = root.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            
            return Ok(textoRespuesta);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
        }
    }
}