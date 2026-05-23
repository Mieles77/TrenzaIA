using System.Windows;
using TrenzaIA.Wpf.Data;
using TrenzaIA.Wpf.ViewModels;

namespace TrenzaIA.Wpf.Views
{
    public partial class SimulacroWindow : Window
    {
        public SimulacroWindow()
        {
            InitializeComponent();
            // ── Carga los datos y asigna el ViewModel ──────────────────────────
            // Para cargar desde JSON: var sim = JsonSerializer.Deserialize<Models.Simulacro>(File.ReadAllText("preguntas.json"))!;
            var sim = SimulacroData.Cargar();
            DataContext = new SimulacroViewModel(sim);
        }
    }
}
