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
    /// Lógica de interacción para SimulacrosPage.xaml
    /// </summary>
    public partial class SimulacrosPage : Page
    {
        public SimulacrosPage()
        {
            InitializeComponent();
        }

        private void AbrirModal_Click(object sender, RoutedEventArgs e)
        {
            ModalService.AbrirCrearSimulacro(Window.GetWindow(this));
        }
        // Botón "Iniciar simulacro" de la tarjeta pendiente
        private void IniciarSimulacro_Click(object sender, RoutedEventArgs e)
        {
            ModalService.AbrirIniciarSimulacro(Window.GetWindow(this), numeroSiguiente: 9);
        }
        // Overlay y cancelar — ya no se usan (los maneja el dialog)
        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e) { }        
        private void Cancelar_Click(object sender, RoutedEventArgs e) { }
        private void CancelarIniciar_Click(object sender, RoutedEventArgs e) { }
        private void BtnTemporizador_Click(object sender, RoutedEventArgs e) { }
        private void BtnSinLimite_Click(object sender, RoutedEventArgs e) { }
        private void CrearSimulacro_Click(object sender, RoutedEventArgs e) { }
        private void Comenzar_Click(object sender, RoutedEventArgs e) { }
       
    }

}
