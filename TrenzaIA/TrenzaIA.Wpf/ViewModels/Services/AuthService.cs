using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TrenzaIA.Wpf.Models.Entities;

namespace TrenzaIA.Wpf.ViewModels.Services
{
    public enum RegisterResult
    {
        Success,
        EmailAlreadyExists,
        ServerError
    }
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5121/api/") };
        }

        public async Task<string?> LoginAsync(string correoElectronico, string contraseña)
        {
            var loginRequest = new
            {
                CorreoElectronico = correoElectronico,
                Contraseña = contraseña
            };

            var response = await _httpClient.PostAsJsonAsync("Auth/login", loginRequest);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                return result?.Token;
            }

            return null;
        }

        public async Task<RegisterResult> RegisterAsync(string nombre, string correoElectronico, string contraseña)
        {
            var registerRequest = new
            {
                Nombre = nombre,
                CorreoElectronico = correoElectronico,
                Contraseña = contraseña
            };

            var response = await _httpClient.PostAsJsonAsync("Auth/register", registerRequest);
            
            if (response.IsSuccessStatusCode)
            {
                return RegisterResult.Success;
            }
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return RegisterResult.EmailAlreadyExists;
            }
            return RegisterResult.ServerError;
        }

        private class LoginResponse
        {
            public string Token { get; set; } = string.Empty;
        }
    }
}
