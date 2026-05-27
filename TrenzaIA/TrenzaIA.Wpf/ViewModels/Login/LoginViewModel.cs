using System;
using System.Threading.Tasks;
using System.Windows;
using TrenzaIA.Wpf.Models.Entities;
using TrenzaIA.Wpf.ViewModels.Services;

namespace TrenzaIA.Wpf.ViewModels.Login
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;

        // ─── Estado de carga ────────────────────────────────────────────────────

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            private set => SetField(ref _isLoading, value);
        }

        // ─── Mensaje de error para Login ────────────────────────────────────────

        private string _loginError = string.Empty;
        public string LoginError
        {
            get => _loginError;
            private set => SetField(ref _loginError, value);
        }

        // ─── Mensaje de error para Register ─────────────────────────────────────

        private string _registerError = string.Empty;
        public string RegisterError
        {
            get => _registerError;
            private set => SetField(ref _registerError, value);
        }


        // ─── Evento para notificar login exitoso (la View abre BarraLateral) ───

        public event Action? LoginExitoso;

        // ─── Evento para notificar registro exitoso (vuelve a login) ────────────

        public event Action? RegistroExitoso;

        public LoginViewModel()
        {
            _authService = new AuthService();
        }

        // ─── Login ───────────────────────────────────────────────────────────────

        public async Task IniciarSesionAsync(string correo, string contraseña)
        {
            LoginError = string.Empty;
            IsLoading = true;

            try
            {
                var token = await _authService.LoginAsync(correo, contraseña);

                if (token != null)
                {
                    TokenStorage.SetFromToken(token);
                    LoginExitoso?.Invoke();
                }
                else
                {
                    LoginError = "Correo o contraseña incorrectos. Verifica tus datos.";
                }
            }
            catch (Exception ex)
            {
                LoginError = $"Error de conexión: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ─── Registro ────────────────────────────────────────────────────────────

        public async Task RegistrarAsync(string nombre, string correo, string contraseña)
        {
            RegisterError = string.Empty;
            IsLoading = true;

            try
            {
                var result = await _authService.RegisterAsync(nombre, correo, contraseña);

                switch (result)
                {
                    case RegisterResult.Success:
                        RegistroExitoso?.Invoke();
                        break;
                    case RegisterResult.EmailAlreadyExists:
                        RegisterError = "Este correo ya está registrado. Intenta iniciar sesión.";
                        break;
                    default:
                        RegisterError = "No se pudo crear la cuenta. Intenta de nuevo más tarde.";
                        break;
                }
            }
            catch (Exception ex)
            {
                RegisterError = $"Error de conexión: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
