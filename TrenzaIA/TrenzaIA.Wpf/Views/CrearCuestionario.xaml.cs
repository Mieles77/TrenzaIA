using System;
using System.Windows;
using System.Windows.Controls;

namespace TrenzaIA.Wpf.Views
{
    /// <summary>
    /// Lógica de interacción para CrearCuestionario.xaml
    /// </summary>
    public partial class CrearCuestionario : UserControl
    {
        private bool _conTemporizador = true;

        // Resultados que el llamador puede leer
        public string TipoSeleccionado { get; private set; } = "General";
        public int CantidadPreguntas { get; private set; } = 20;
        public string NombreSimulacro { get; private set; } = "";
        public string DuracionSeleccionada { get; private set; } = "1:30 min";
        public bool ConTemporizador { get; private set; } = true;
        public bool Confirmado { get; private set; } = false;

        // Eventos para comunicarse con la ventana principal / BarraLateral
        public event Action OnCerrar;
        public event Action<bool> OnCrearYRevisar; // bool = conTemporizador

        public CrearCuestionario()
        {
            InitializeComponent();
        }

        private void SwitchTemporizador_Checked(object sender, RoutedEventArgs e)
        {
            _conTemporizador = true;
        }

        private void SwitchTemporizador_Unchecked(object sender, RoutedEventArgs e)
        {
            _conTemporizador = false;
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
            => OnCerrar?.Invoke();

        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
            => OnCerrar?.Invoke();

        private void CrearYRevisar_Click(object sender, RoutedEventArgs e)
        {
            // Determinar Tipo de Simulacro Seleccionado
            if (RbGeneral.IsChecked == true)
                TipoSeleccionado = "General";
            else if (RbPorMateria.IsChecked == true)
                TipoSeleccionado = "Por materia";
            else if (RbRapido.IsChecked == true)
                TipoSeleccionado = "Rápido";
            else if (RbRepaso.IsChecked == true)
                TipoSeleccionado = "Repaso";

            // Determinar Cantidad de Preguntas
            if (Chip10.IsChecked == true)
                CantidadPreguntas = 10;
            else if (Chip20.IsChecked == true)
                CantidadPreguntas = 20;
            else if (Chip30.IsChecked == true)
                CantidadPreguntas = 30;
            else if (Chip50.IsChecked == true)
                CantidadPreguntas = 50;

            // Determinar Temporizador
            ConTemporizador = _conTemporizador;
            if (ComboDuracion.SelectedItem is ComboBoxItem selectedItem)
            {
                DuracionSeleccionada = selectedItem.Content?.ToString() ?? "1:30 min";
            }

            // Nombre opcional del simulacro
            NombreSimulacro = TxtNombreSimulacro.Text;

            Confirmado = true;

            // Notifica a BarraLateral para que cierre este overlay y abra el siguiente
            OnCrearYRevisar?.Invoke(_conTemporizador);
        }
    }
}