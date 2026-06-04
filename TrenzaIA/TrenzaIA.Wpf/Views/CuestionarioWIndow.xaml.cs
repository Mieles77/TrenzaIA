using System.Windows;
using TrenzaIA.Wpf.ViewModels;

namespace TrenzaIA.Wpf.Views
{
    public partial class SimulacroWindow : Window
    {
        public SimulacroWindow(int simulacroId, int usuarioId)
        {
            InitializeComponent();
            // ── Crea el ViewModel con los IDs y carga datos desde la API ──
            var vm = new SimulacroViewModel(simulacroId, usuarioId);

            // Vincular delegados y eventos de UI
            vm.ShowMessageAction = (message, title) => 
                TrenzaMessageBox.Show(this, message, title);

            vm.ConfirmAction = (message, title) => 
                TrenzaMessageBox.Show(this, message, title, true);

            vm.ShowResultsAction = (resultadosVM) =>
            {
                var resultadosWindow = new ResultadosWindow(resultadosVM);
                this.Hide();
                resultadosWindow.ShowDialog();
                this.Close();
            };

            vm.RequestClose += (s, e) => this.Close();

            DataContext = vm;
        }
    }
}
