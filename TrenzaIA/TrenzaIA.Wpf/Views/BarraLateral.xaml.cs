using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TrenzaIA.Wpf.ViewModels;

namespace TrenzaIA.Wpf.Views
{
    public partial class BarraLateral : Window
    {
        // Guarda cuál botón está activo
        private Button? _activeButton;

        public BarraLateral()
        {
            InitializeComponent();
            var vm = new MainViewModel();
            DataContext = vm;

            // Inicio activo por defecto
            MainFrame.Navigate(new InicialPage());
            SetActiveButton(btnInicio);
        }

        // Quita el estilo activo del botón anterior y se lo pone al nuevo
        private void SetActiveButton(Button clicked)
        {
            if (_activeButton != null)
                _activeButton.Style = (Style)FindResource("NavItemStyle");

            _activeButton = clicked;
            _activeButton.Style = (Style)FindResource("ActiveNavItemStyle");
        }

        private void btnInicio_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new InicialPage());
            SetActiveButton(btnInicio);
        }

        private void btnSimulacros_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SimulacrosPage());
            SetActiveButton(btnSimulacros);
        }

        private void btnResultados_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ResultadosPage());
            SetActiveButton(btnResultados);
        }

        private void btnChat_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ChatPage());
            SetActiveButton(btnChat);
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState.Minimized;

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
    }
}