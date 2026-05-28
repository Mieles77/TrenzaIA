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
        private readonly MainViewModel _vm;
        private CircularProgressControl _circularProgress = null!;
        private LineChartControl _lineChart = null!;

        public InicialPage()
        {
            InitializeComponent();

            _vm = new MainViewModel();
            DataContext = _vm;

            // Controles custom con valores iniciales (pueden estar en 0 mientras carga)
            _circularProgress = new CircularProgressControl
            {
                Width = 72,
                Height = 72,
                VerticalAlignment = VerticalAlignment.Center,
                Percentage = _vm.GlobalPercentage,
                Label = _vm.GlobalPercentageLabel
            };
            CircularProgressHost.Content = _circularProgress;

            _lineChart = new LineChartControl
            {
                Height = 220,
                DataPoints = _vm.ProgressHistory
            };
            LineChartHost.Content = _lineChart;

            // Cuando los datos reales lleguen, refrescamos los controles custom
            _vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.IsCargando) && !_vm.IsCargando)
                {
                    _circularProgress.Percentage = _vm.GlobalPercentage;
                    _circularProgress.Label = _vm.GlobalPercentageLabel;
                    _lineChart.DataPoints = _vm.ProgressHistory;
                }
            };
        }
    }
}

