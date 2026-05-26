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
using TrenzaIA.Wpf.Views.Overlay;

namespace TrenzaIA.Wpf
{
    /// <summary>
    /// Lógica de interacción para SimulacrosPage.xaml
    /// </summary>
    public partial class SimulacrosPage : Page
    {
        // TODO: obtener estos IDs del sistema de sesión/login cuando esté disponible


        public SimulacrosPage()
        {
            InitializeComponent();
        }

        private void AbrirCrearCuestionario_Click(object sender, RoutedEventArgs e)
        {

            var ventana = Window.GetWindow(this);
            OverlayService.AbrirCrearCuestionario(ventana);
        }

        // Botón "Iniciar cuestionario" de la tarjeta pendiente
        private void AbrirIniciarCuestionario_Click(object sender, RoutedEventArgs e)
        {

            var ventana = Window.GetWindow(this);
            OverlayService.AbrirIniciarCuestionario(ventana, numeroSiguiente: 9);

        }
       
    }

}
