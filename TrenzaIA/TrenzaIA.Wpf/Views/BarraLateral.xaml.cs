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
using System.Windows.Navigation;
using System.Windows.Shapes;
using TrenzaIA.Wpf.ViewModels;

namespace TrenzaIA.Wpf.Views
{
    /// <summary>
    /// Lógica de interacción para BarraLateral.xaml
    /// </summary>
    public partial class BarraLateral : Window
    {
        public BarraLateral()
        {
            InitializeComponent();

            MainFrame.Navigate(new InicialPage());

            var vm = new MainViewModel();
            DataContext = vm;
        }

        // Navegación entre páginas: Permite a los usuarios navegar entre diferentes páginas dentro de la aplicación.
        private void UpdateActiveStyle(Button activeButton)
        {
            if (BtnInicio != null) BtnInicio.Style = (Style)FindResource("NavItemStyle");
            if (BtnSimulacros != null) BtnSimulacros.Style = (Style)FindResource("NavItemStyle");
            if (BtnResultados != null) BtnResultados.Style = (Style)FindResource("NavItemStyle");
            if (BtnChat != null) BtnChat.Style = (Style)FindResource("NavItemStyle");

            if (activeButton != null)
                activeButton.Style = (Style)FindResource("ActiveNavItemStyle");
        }

        private void btnInicio_Click(object sender, RoutedEventArgs e)
        {
            UpdateActiveStyle(BtnInicio);
            MainFrame.Navigate(new InicialPage());
        }

        private void btnSimulacros_Click(object sender, RoutedEventArgs e)
        {
            UpdateActiveStyle(BtnSimulacros);
            MainFrame.Navigate(new SimulacrosPage());
        }

        private void btnResultados_Click(object sender, RoutedEventArgs e)
        {
            UpdateActiveStyle(BtnResultados);
            MainFrame.Navigate(new ResultadosPage());
        }

        private void btnChat_Click(object sender, RoutedEventArgs e)
        {
            UpdateActiveStyle(BtnChat);
            MainFrame.Navigate(new ChatPage());
        }


        //Barras de título personalizadas: Permiten a los usuarios arrastrar la ventana haciendo clic en la barra de título personalizada.
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        // Botones de control de ventana: Permiten a los usuarios cerrar, minimizar o maximizar la ventana.
        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState.Minimized;

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;

    }
}
