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
using TrenzaIA.Wpf.Views;

namespace TrenzaIA.Wpf
{
    /// <summary>
    /// Lógica de interacción para SimulacrosPage.xaml
    /// </summary>
    public partial class SimulacrosPage : Page
    {
        // TODO: obtener estos IDs del sistema de sesión/login cuando esté disponible
        private int _usuarioId = 1;

        public SimulacrosPage()
        {
            InitializeComponent();
        }

        private void AbrirModal_Click(object sender, RoutedEventArgs e)
        {
            // Abre la ventana del cuestionario con un simulacro por defecto
            // TODO: implementar flujo de creación de simulacro antes de abrir
            var simulacroWindow = new SimulacroWindow(simulacroId: 1, usuarioId: _usuarioId);
            simulacroWindow.ShowDialog();
        }

        // Botón "Iniciar simulacro" de la tarjeta pendiente
        private void IniciarSimulacro_Click(object sender, RoutedEventArgs e)
        {
            // TODO: obtener el simulacroId del item seleccionado cuando se implemente la lista dinámica
            var simulacroWindow = new SimulacroWindow(simulacroId: 1, usuarioId: _usuarioId);
            simulacroWindow.ShowDialog();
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
