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
    /// Lógica de interacción para InicialPage.xaml
    /// </summary>
    public partial class InicialPage : Page
    {
        public InicialPage()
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
    }
}
