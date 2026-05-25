using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using TrenzaIA.Wpf.Helpers;

namespace TrenzaIA.Wpf.Views
{
    public partial class LoginSignIn : Window
    {
        public LoginSignIn() => InitializeComponent();

        // ─── Barra de título ─────────────────────────────────────────────────────

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
                WindowState = WindowState == WindowState.Maximized
                    ? WindowState.Normal : WindowState.Maximized;
            else
                DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

        // ─── Panel Switching ─────────────────────────────────────────────────────

        private void ShowRegister_Click(object sender, RoutedEventArgs e)
        {
            ClearLoginErrors();
            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Visible;
        }

        private void ShowLogin_Click(object sender, RoutedEventArgs e)
        {
            ClearRegisterErrors();
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }

        // ─── Login ───────────────────────────────────────────────────────────────

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            ClearLoginErrors();
            bool hasError = false;

            string email = LoginEmail.Text.Trim();
            string password = LoginPassword.Password;

            if (!AutoValidador.IsValidEmail(email))
            {
                SetError(LoginEmailError, "Ingresa un correo electrónico válido.");
                hasError = true;
            }

            if (string.IsNullOrEmpty(password))
            {
                SetError(LoginPasswordError, "La contraseña no puede estar vacía.");
                hasError = true;
            }

            if (hasError) return;

            // TODO: Conectar con tu lógica de autenticación real
            var barraLateral = new BarraLateral();
            barraLateral.Show();
            Close();
        }

        // ─── Register ────────────────────────────────────────────────────────────

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            ClearRegisterErrors();
            bool hasError = false;

            string firstName = RegFirstName.Text.Trim();
            string lastName = RegLastName.Text.Trim();
            string email = RegEmail.Text.Trim();
            string password = RegPassword.Password;
            string confirm = RegConfirmPassword.Password;

            if (string.IsNullOrWhiteSpace(firstName))
            {
                SetError(RegFirstNameError, "Ingresa tu nombre.");
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                SetError(RegLastNameError, "Ingresa tu apellido.");
                hasError = true;
            }

            if (!AutoValidador.IsValidEmail(email))
            {
                SetError(RegEmailError, "Ingresa un correo electrónico válido.");
                hasError = true;
            }

            var (passwordOk, passwordMsg) = AutoValidador.ValidatePassword(password);
            if (!passwordOk)
            {
                SetError(RegPasswordError, passwordMsg);
                hasError = true;
            }
            else if (password != confirm)
            {
                SetError(RegConfirmPasswordError, "Las contraseñas no coinciden.");
                hasError = true;
            }

            if (AcceptTerms.IsChecked != true)
            {
                SetError(RegTermsError, "Debes aceptar los términos y condiciones.");
                hasError = true;
            }

            if (hasError) return;

            // TODO: Conectar con tu lógica de registro real
            ShowLogin_Click(sender, e);
        }

        // ─── Forgot Password ─────────────────────────────────────────────────────

        private void ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            string email = LoginEmail.Text.Trim();

            if (!AutoValidador.IsValidEmail(email))
            {
                SetError(LoginEmailError, "Ingresa tu correo antes de recuperar la contraseña.");
                return;
            }

            // TODO: Enviar email de recuperación
            MessageBox.Show($"Se envió un correo de recuperación a {email}.",
                "Recuperar contraseña", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ─── Helpers ─────────────────────────────────────────────────────────────

        private static void SetError(TextBlock block, string message)
        {
            block.Text = message;
            block.Visibility = Visibility.Visible;
        }

        private void ClearLoginErrors()
        {
            LoginEmailError.Visibility = Visibility.Collapsed;
            LoginPasswordError.Visibility = Visibility.Collapsed;
        }

        private void ClearRegisterErrors()
        {
            RegFirstNameError.Visibility = Visibility.Collapsed;
            RegLastNameError.Visibility = Visibility.Collapsed;
            RegEmailError.Visibility = Visibility.Collapsed;
            RegPasswordError.Visibility = Visibility.Collapsed;
            RegConfirmPasswordError.Visibility = Visibility.Collapsed;
            RegTermsError.Visibility = Visibility.Collapsed;
        }
    }
}