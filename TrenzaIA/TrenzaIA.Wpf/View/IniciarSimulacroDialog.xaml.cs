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
    /// Lógica de interacción para IniciarSimulacroDialog.xaml
    /// </summary>
    public partial class IniciarSimulacroDialog : Window
    {
        private readonly int _numero;
        private readonly bool _conTemporizador;

        public bool Iniciado { get; private set; } = false;

        public IniciarSimulacroDialog(int numeroSiguiente, bool conTemporizador = true)
        {
            InitializeComponent();
            _numero = numeroSiguiente;
            _conTemporizador = conTemporizador;

            // Ajusta el texto dinámicamente según el simulacro
            Titulo.Text = $"Iniciar Simulacro #{_numero}";

            var modo = conTemporizador ? "temporizador activo" : "sin límite de tiempo";
            Descripcion.Inlines.Clear();
            Descripcion.Inlines.Add(new System.Windows.Documents.Run("Este simulacro cubre "));
            Descripcion.Inlines.Add(new System.Windows.Documents.Run("todas las áreas")
            { FontWeight = FontWeights.Bold });
            Descripcion.Inlines.Add(new System.Windows.Documents.Run(" con 90 preguntas y una duración estimada de "));
            Descripcion.Inlines.Add(new System.Windows.Documents.Run("90 minutos")
            { FontWeight = FontWeights.Bold });
            Descripcion.Inlines.Add(new System.Windows.Documents.Run($" ({modo}). Una vez iniciado, el temporizador no se puede pausar. ¿Estás listo?"));
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e) => Close();

        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
            => Close();

        private void Comenzar_Click(object sender, RoutedEventArgs e)
        {
            Iniciado = true;
            Close();

            // TODO: navegar a la pantalla del simulacro activo
            // var ventana = new SimulacroActivoWindow(_numero, _conTemporizador);
            // ventana.Show();
            MessageBox.Show(
                $"¡Iniciando Simulacro #{_numero}!\nModo: {(_conTemporizador ? "Con temporizador" : "Sin límite")}",
                "Comenzar", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}