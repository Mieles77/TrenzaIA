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
    public class MateriaService
    {
        private readonly HttpClient _httpClient;

        public MateriaService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5121/api/") };
        }

        public async Task<List<Materia>> ObtenerMaterias()
        {
            try
            {
                var response = await _httpClient.GetAsync("Materia");
                response.EnsureSuccessStatusCode();
                var materias = await response.Content.ReadFromJsonAsync<List<Materia>>();
                return materias ?? new List<Materia>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener materias: {ex.Message}");
                return new List<Materia>();
            }
        }

        public async Task<Materia> ObtenerMateriaPorId(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Materia/{id}");
                response.EnsureSuccessStatusCode();
                var materia = await response.Content.ReadFromJsonAsync<Materia>();
                return materia ?? new Materia();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener materia por ID: {ex.Message}");
                return new Materia();
            }
        }
    }
}
