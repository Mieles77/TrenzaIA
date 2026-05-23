using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TrenzaIA.Wpf.ViewModels;

namespace TrenzaIA.Wpf.Views
{
    /// <summary>
    /// Lógica de interacción para InicialPage.xaml
    /// </summary>
    public partial class InicialPage : Page
    {
        public InicialPage()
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

    }
}
