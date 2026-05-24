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
    public class UsuarioService
    {
        private readonly HttpClient _httpClient;

        public UsuarioService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5121/api/") };
        }
        public async Task<Usuario> GetUsuarioByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Usuario/{id}");
                response.EnsureSuccessStatusCode();
                var usuario = await response.Content.ReadFromJsonAsync<Usuario>();
                return usuario ?? new Usuario();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al obtener el usuario", ex);
            }
        }

        public async Task<bool> CrearUsuario(Usuario usuario)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Usuario/login", usuario);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al crear el usuario", ex);
            }
        }
    }
}
