using System.Windows;
using System.Windows.Input;
using TrenzaIA.Wpf.ViewModels;

namespace TrenzaIA.Wpf.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var vm = new MainViewModel();
            DataContext = vm;

            // Inject custom controls programmatically to avoid designer namespace errors
            var circularProgress = new CircularProgressControl
            {
                Width = 72,
                Height = 72,
                VerticalAlignment = VerticalAlignment.Center,
                Percentage = vm.GlobalPercentage,
                Label = vm.GlobalPercentageLabel
            };
            CircularProgressHost.Content = circularProgress;

            var lineChart = new LineChartControl
            {
                Height = 220,
                DataPoints = vm.ProgressHistory
            };
            LineChartHost.Content = lineChart;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState.Minimized;

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
    }
}
