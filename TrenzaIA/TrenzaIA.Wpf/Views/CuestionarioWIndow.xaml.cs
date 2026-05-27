using System.Windows;
using TrenzaIA.Wpf.ViewModels;

namespace TrenzaIA.Wpf.Views
{
    public partial class SimulacroWindow : Window
    {
        public SimulacroWindow(int usuarioId, string tipoCuestionario, bool conTemporizador)
        {
            InitializeComponent();
            // ── Crea el ViewModel con los IDs y carga datos desde la API ──
            var vm = new SimulacroViewModel(usuarioId, tipoCuestionario, conTemporizador);
            DataContext = vm;
        }
    }
}
