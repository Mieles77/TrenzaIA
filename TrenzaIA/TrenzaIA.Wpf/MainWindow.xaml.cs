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

namespace TrenzaIA.Wpf
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigate(new InicialPage());
        }

        private void NuevoSimulacro_Click(object sender, RoutedEventArgs e)
        {
            ModalService.AbrirCrearSimulacro(this);
        }
        private void btnInicio_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new InicialPage());
        }

        private void btnSimulatros_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SimulacrosPage());
        }

        private void btnResultados_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ResultadosPage());
        }

        private void btnChat_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ChatPage());
        }

        private void btnMatematicas_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnLectura_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnCienNaturales_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnCienSociales_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnIngles_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
