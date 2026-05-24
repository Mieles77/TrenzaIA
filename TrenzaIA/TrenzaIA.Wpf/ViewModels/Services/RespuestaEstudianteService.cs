using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TrenzaIA.Wpf.Models.Entities;

namespace TrenzaIA.Wpf.ViewModels.Services
{
    public class RespuestaEstudianteService
    {
        private readonly HttpClient _httpClient;

        public RespuestaEstudianteService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5121/api/") };
        }

        public async Task<List<RespuestaEstudiante>> ObtenerRespuestasPorPreguntaId(int preguntaId, int estudianteId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"RespuestaEstudiante/pregunta/{preguntaId}/usuario/{estudianteId}");
                response.EnsureSuccessStatusCode();
                var respuestas = await response.Content.ReadFromJsonAsync<List<RespuestaEstudiante>>();
                return respuestas ?? new List<RespuestaEstudiante>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener respuestas por pregunta ID: {ex.Message}");
                return new List<RespuestaEstudiante>();
            }
        }

        public async Task<RespuestaEstudiante> ObtenerRespuestaPorId(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"RespuestaEstudiante/{id}");
                response.EnsureSuccessStatusCode();
                var respuesta = await response.Content.ReadFromJsonAsync<RespuestaEstudiante>();
                return respuesta ?? new RespuestaEstudiante();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener respuesta por ID: {ex.Message}");
                return new RespuestaEstudiante();
            }
        }

        public async Task<List<RespuestaEstudiante>> ObtenerRespuestasPorSimulacroId(int simulacroId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"RespuestaEstudiante/simulacro/{simulacroId}");
                response.EnsureSuccessStatusCode();
                var respuestas = await response.Content.ReadFromJsonAsync<List<RespuestaEstudiante>>();
                return respuestas ?? new List<RespuestaEstudiante>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener respuestas por simulacro ID: {ex.Message}");
                return new List<RespuestaEstudiante>();
            }
        }

        public async Task<bool> CrearRespuestaEstudiante(RespuestaEstudiante respuesta)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("RespuestaEstudiante", respuesta);
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear respuesta estudiante: {ex.Message}");
                return false;
            }
        }
    }
}