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
    public class OpcionService
    {
        private readonly HttpClient _httpClient;

        public OpcionService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5121/api/") };
        }

        public async Task<List<Opcion>> ObtenerOpcionesPorPreguntaId (int preguntaId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Opcion/pregunta/{preguntaId}");
                response.EnsureSuccessStatusCode();
                var opciones = await response.Content.ReadFromJsonAsync<List<Opcion>>();
                return opciones ?? new List<Opcion>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener opciones por pregunta ID: {ex.Message}");
                return new List<Opcion>();
            }
        }
    }
}
