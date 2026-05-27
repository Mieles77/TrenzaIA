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

namespace TrenzaIA.Wpf.Views
{
    /// <summary>
    /// Lógica de interacción para CrearCuestionarioxaml.xaml
    /// </summary>
    public partial class CrearCuestionario : UserControl
    {
        private bool _conTemporizador = true;

        // Resultados que el llamador puede leer
        public string TipoSeleccionado { get; private set; } = "";
        public bool ConTemporizador { get; private set; } = true;
        public bool Confirmado { get; private set; } = false;

        // Eventos para comunicarse con BarraLateral
        public event Action OnCerrar;
        public event Action<bool, string> OnCrearYRevisar; // bool = conTemporizador, string = tipoSeleccionado

        public CrearCuestionario()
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

        private void Cancelar_Click(object sender, RoutedEventArgs e)
            => OnCerrar?.Invoke();

        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
            => OnCerrar?.Invoke();

        private void CrearYRevisar_Click(object sender, RoutedEventArgs e)
        {
            TipoSeleccionado = (TipoSimulacro.SelectedItem as ComboBoxItem)?.Content?.ToString()
                               ?? "Completo";
            ConTemporizador = _conTemporizador;
            Confirmado = true;

            // Notifica a BarraLateral para que cierre este overlay y abra el siguiente
            OnCrearYRevisar?.Invoke(_conTemporizador, TipoSeleccionado);
        }
    }
}