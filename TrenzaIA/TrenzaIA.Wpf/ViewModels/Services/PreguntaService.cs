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
    public class PreguntaService
    {
        private HttpClient _httpClient;

        public PreguntaService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5121/api/") };
        }

        public async Task<List<Pregunta>> ObtenerPreguntasPorSubtemaId(int subtemaId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Pregunta/subtema/{subtemaId}");
                response.EnsureSuccessStatusCode();
                var preguntas = await response.Content.ReadFromJsonAsync<List<Pregunta>>();
                return preguntas ?? new List<Pregunta>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener preguntas por subtema ID: {ex.Message}");
                return new List<Pregunta>();
            }
        }

        public async Task<Pregunta> ObtenerPreguntaPorId(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Pregunta/{id}");
                response.EnsureSuccessStatusCode();
                var pregunta = await response.Content.ReadFromJsonAsync<Pregunta>();
                return pregunta ?? new Pregunta();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener pregunta por ID: {ex.Message}");
                return new Pregunta();
            }
        }

        public async Task<List<Pregunta>> ObtenerPreguntas()
        {
            try
            {
                var response = await _httpClient.GetAsync("Pregunta");
                response.EnsureSuccessStatusCode();
                var preguntas = await response.Content.ReadFromJsonAsync<List<Pregunta>>();
                return preguntas ?? new List<Pregunta>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener preguntas: {ex.Message}");
                return new List<Pregunta>();
            }
        }

        public async Task<List<Pregunta>> ObtenerPreguntasPorMateriaId(int materiaId, int n)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Pregunta/materia/{materiaId}/random/{n}");
                response.EnsureSuccessStatusCode();
                var preguntas = await response.Content.ReadFromJsonAsync<List<Pregunta>>();
                return preguntas ?? new List<Pregunta>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener preguntas por materia ID: {ex.Message}");
                return new List<Pregunta>();
            }
        }

        public async Task<List<Pregunta>> ObtenerPreguntasRandom(int n)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Pregunta/random/{n}");
                response.EnsureSuccessStatusCode();
                var preguntas = await response.Content.ReadFromJsonAsync<List<Pregunta>>();
                return preguntas ?? new List<Pregunta>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener preguntas random: {ex.Message}");
                return new List<Pregunta>();
            }
        }
    }
}
