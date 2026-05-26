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
                MessageBox.Show(this, message, title, MessageBoxButton.OK, MessageBoxImage.Information);

            vm.ConfirmAction = (message, title) => 
                MessageBox.Show(this, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

            vm.RequestClose += (s, e) => this.Close();

            DataContext = vm;
        }
    }
}
