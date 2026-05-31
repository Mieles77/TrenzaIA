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
            Resources.Add("BoolToVisibilityConverter", new BoolToVisibilityConverter());
            Resources.Add("InverseBoolToVisibilityConverter", new InverseBoolToVisibilityConverter());
            Resources.Add("OpcionBackgroundConverter", new OpcionBackgroundConverter());
            Resources.Add("OpcionBorderConverter", new OpcionBorderConverter());
            Resources.Add("LetraCircleBackgroundConverter", new LetraCircleBackgroundConverter());
            Resources.Add("LetraForegroundConverter", new LetraForegroundConverter());
            Resources.Add("DotColorConverter", new DotColorConverter());
            Resources.Add("DotSizeConverter", new DotSizeConverter());
            Resources.Add("ProgresoWidthConverter", new ProgresoWidthConverter());
            Resources.Add("MessageTemplateSelector", new MessageTemplateSelector());
            Resources.Add("YoutubePlayer", new YoutubePlayer());
        }
    }
}
