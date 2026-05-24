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
    public class SubtemaService
    {
        private readonly HttpClient _httpClient;

        public SubtemaService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5121/api/") };
        }

        public async Task<List<Subtema>> ObtenerSubtemasPorMateriaId(int materiaId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Subtema/materia/{materiaId}");
                response.EnsureSuccessStatusCode();
                var subtemas = await response.Content.ReadFromJsonAsync<List<Subtema>>();
                return subtemas ?? new List<Subtema>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener subtemas por materia ID: {ex.Message}");
                return new List<Subtema>();
            }
        }

        public async Task<Subtema> ObtenerSubtemaPorId(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Subtema/{id}");
                response.EnsureSuccessStatusCode();
                var subtema = await response.Content.ReadFromJsonAsync<Subtema>();
                return subtema ?? new Subtema();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener subtema por ID: {ex.Message}");
                return new Subtema();
            }
        }

        public async Task<List<Subtema>> ObtenerSubtemas()
        {
            try
            {
                var response = await _httpClient.GetAsync("Subtema");
                response.EnsureSuccessStatusCode();
                var subtemas = await response.Content.ReadFromJsonAsync<List<Subtema>>();
                return subtemas ?? new List<Subtema>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener subtemas: {ex.Message}");
                return new List<Subtema>();
            }
        }

        public async Task<Materia> ObtenerMateriaPorSubtemaId(int subtemaId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Subtema/{subtemaId}/materia");
                response.EnsureSuccessStatusCode();
                var materia = await response.Content.ReadFromJsonAsync<Materia>();
                return materia ?? new Materia();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener materia por subtema ID: {ex.Message}");
                return new Materia();
            }
        }
    }
}