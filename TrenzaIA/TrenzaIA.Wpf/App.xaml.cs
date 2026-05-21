using System.Windows;
using TrenzaIA.Wpf.Converters;
using TrenzaIA.Wpf.Views;

namespace TrenzaIA.Wpf
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Register converters programmatically to avoid designer resolution issues
            Resources.Add("PctWidthConverter", new PercentageToWidthConverter());
            Resources.Add("PctAngleConverter", new PercentageToAngleConverter());
            Resources.Add("ScoreHeightConverter", new ScoreToHeightConverter());
            Resources.Add("CircularProgressControl", new CircularProgressControl());
            Resources.Add("LineChartControl", new LineChartControl());
        }
    }
}
