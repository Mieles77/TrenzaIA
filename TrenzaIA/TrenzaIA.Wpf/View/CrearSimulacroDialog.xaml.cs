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

namespace TrenzaIA.Wpf
{
    /// <summary>
    /// Lógica de interacción para CrearSimulacroDialog.xaml
    /// </summary>
    public partial class CrearSimulacroDialog : Window
    {
        private bool _conTemporizador = true;

        // Resultado que otras ventanas pueden leer después del ShowDialog()
        public string TipoSeleccionado { get; private set; } = "";
        public bool ConTemporizador { get; private set; } = true;
        public bool Confirmado { get; private set; } = false;

        public CrearSimulacroDialog()
        {
            InitializeComponent();
        }

        private void BtnTemporizador_Click(object sender, RoutedEventArgs e)
        {
            _conTemporizador = true;
            BtnTemporizador.Style = (Style)FindResource("ModeButtonActive");
            BtnSinLimite.Style = (Style)FindResource("ModeButtonInactive");
        }

        private void BtnSinLimite_Click(object sender, RoutedEventArgs e)
        {
            _conTemporizador = false;
            BtnSinLimite.Style = (Style)FindResource("ModeButtonActive");
            BtnTemporizador.Style = (Style)FindResource("ModeButtonInactive");
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e) => Close();

        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
            => Close();

        private void CrearYRevisar_Click(object sender, RoutedEventArgs e)
        {
            TipoSeleccionado = (TipoSimulacro.SelectedItem as ComboBoxItem)?.Content?.ToString()
                               ?? "Completo";
            ConTemporizador = _conTemporizador;
            Confirmado = true;
            Close();

            // Encadena directamente con el diálogo de inicio
            if (Owner != null)
                ModalService.AbrirIniciarSimulacro(Owner, numeroSiguiente: 10,
                                                   conTemporizador: _conTemporizador);
        }
    }
}