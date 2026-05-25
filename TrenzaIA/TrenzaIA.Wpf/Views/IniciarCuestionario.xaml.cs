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
    /// Lógica de interacción para IniciarCuestionario.xaml
    /// </summary>
    public partial class IniciarCuestionario : UserControl
    {
        private readonly int _numero;
        private readonly bool _conTemporizador;

        public bool Iniciado { get; private set; } = false;

        // Eventos para comunicarse con BarraLateral
        public event Action OnCerrar;
        public event Action<int, bool> OnComenzar; // numero, conTemporizador

        public IniciarCuestionario(int numeroSiguiente, bool conTemporizador = true)
        {
            InitializeComponent();
            _numero = numeroSiguiente;
            _conTemporizador = conTemporizador;

            // Ajusta el texto dinámicamente
            Titulo.Text = $"Iniciar Simulacro #{_numero}";

            var modo = conTemporizador ? "temporizador activo" : "sin límite de tiempo";
            Descripcion.Inlines.Clear();
            Descripcion.Inlines.Add(new Run("Este simulacro cubre "));
            Descripcion.Inlines.Add(new Run("todas las áreas") { FontWeight = FontWeights.Bold });
            Descripcion.Inlines.Add(new Run(" con 90 preguntas y una duración estimada de "));
            Descripcion.Inlines.Add(new Run("90 minutos") { FontWeight = FontWeights.Bold });
            Descripcion.Inlines.Add(new Run($" ({modo}). Una vez iniciado, el temporizador no se puede pausar. ¿Estás listo?"));
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
            => OnCerrar?.Invoke();

        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
            => OnCerrar?.Invoke();

        private void Comenzar_Click(object sender, RoutedEventArgs e)
        {
            Iniciado = true;
            OnComenzar?.Invoke(_numero, _conTemporizador);
        }
    }
}