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
    public class SimulacroService
    {
        private readonly HttpClient _httpClient;

        public SimulacroService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5121/api/") };
        }
        public async Task<List<Simulacro>> GetSimulacrosByUsuarioIdAsync(int usuarioId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Simulacro/usuario/{usuarioId}");
                response.EnsureSuccessStatusCode();
                var simulacros = await response.Content.ReadFromJsonAsync<List<Simulacro>>();
                return simulacros ?? new List<Simulacro>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener simulacros por usuario ID: {ex.Message}");
                return new List<Simulacro>();
            }
        }
        public async Task<bool> CreateSimulacroAsync(Simulacro simulacro)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Simulacro", simulacro);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear el simulacro: {ex.Message}");
            }
        }
    }
}
