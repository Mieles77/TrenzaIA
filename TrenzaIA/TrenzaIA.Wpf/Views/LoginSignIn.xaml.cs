using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TrenzaIA.Wpf.Views
{
    /// <summary>
    /// Lógica de interacción para LoginSignIn.xaml
    /// </summary>
    public partial class LoginSignIn : Window
    {
        public LoginSignIn()
        {
            InitializeComponent();
        }
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                WindowState = WindowState == WindowState.Maximized
                    ? WindowState.Normal
                    : WindowState.Maximized;
            }
            else
            {
                DragMove();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // ─── Panel Switching ─────────────────────────────────────────────────────

        private void ShowRegister_Click(object sender, RoutedEventArgs e)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Visible;
        }

        private void ShowLogin_Click(object sender, RoutedEventArgs e)
        {
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }

        // ─── Login ───────────────────────────────────────────────────────────────

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = LoginEmail.Text.Trim();
            string password = LoginPassword.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Por favor, completa todos los campos.", isError: true);
                return;
            }

            // TODO: Conectar con tu lógica de autenticación real
            // Simulación de login exitoso
            ShowMessage($"¡Bienvenido, {email}! Sesión iniciada correctamente.", isError: false);
            var barraLateral   = new BarraLateral();
            barraLateral.Show();
            Close();
        }

        // ─── Register ────────────────────────────────────────────────────────────

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string firstName = RegFirstName.Text.Trim();
            string lastName = RegLastName.Text.Trim();
            string email = RegEmail.Text.Trim();
            string password = RegPassword.Password;
            string confirm = RegConfirmPassword.Password;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Por favor, completa todos los campos.", isError: true);
                return;
            }

            if (password != confirm)
            {
                ShowMessage("Las contraseñas no coinciden.", isError: true);
                return;
            }

            if (!AcceptTerms.IsChecked == true)
            {
                ShowMessage("Debes aceptar los términos y condiciones.", isError: true);
                return;
            }

            // TODO: Conectar con tu lógica de registro real
            ShowMessage($"¡Cuenta creada para {firstName}! Ya puedes iniciar sesión.", isError: false);
            ShowLogin_Click(sender, e);
        }

        // ─── Forgot Password ─────────────────────────────────────────────────────

        private void ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage("Función de recuperación próximamente.", isError: false);
        }

        // ─── Helper ──────────────────────────────────────────────────────────────

        private void ShowMessage(string message, bool isError)
        {
            MessageBox.Show(message,
                isError ? "Error" : "GreenAuth",
                MessageBoxButton.OK,
                isError ? MessageBoxImage.Warning : MessageBoxImage.Information);
        }
    }
}