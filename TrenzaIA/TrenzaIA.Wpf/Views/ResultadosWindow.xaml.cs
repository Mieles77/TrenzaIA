using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using TrenzaIA.Wpf.ViewModels;

namespace TrenzaIA.Wpf.Views
{
    public partial class ResultadosWindow : Window
    {
        public ResultadosWindow(ResultadosViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            Loaded += ResultadosWindow_Loaded;
        }

        private void ResultadosWindow_Loaded(object sender, RoutedEventArgs e)
        {
            dibujarArc();
        }

        private void Header_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                DragMove();
            }
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void dibujarArc()
        {
            ArcCanvas.Children.Clear();
            if (DataContext is not ResultadosViewModel vm) return;

            double cx = 60, cy = 60, r = 48, strokeWidth = 7;

            // 1. Background Ellipse (glowing track base)
            var bgEllipse = new Ellipse
            {
                Width = r * 2,
                Height = r * 2,
                Stroke = new SolidColorBrush(Color.FromRgb(0x1F, 0x1F, 0x27)),
                StrokeThickness = strokeWidth,
                Fill = Brushes.Transparent
            };
            Canvas.SetLeft(bgEllipse, cx - r);
            Canvas.SetTop(bgEllipse, cy - r);
            ArcCanvas.Children.Add(bgEllipse);

            // 2. Foreground Arc (only if we have any score)
            double pct = Math.Clamp(vm.PorcentajeAciertos, 0, 100);
            if (pct <= 0) return;

            double angle = pct / 100.0 * 360.0;
            if (angle >= 360) angle = 359.99;

            double radStart = -90 * Math.PI / 180;
            double radEnd = (angle - 90) * Math.PI / 180;

            double x1 = cx + r * Math.Cos(radStart);
            double y1 = cy + r * Math.Sin(radStart);
            double x2 = cx + r * Math.Cos(radEnd);
            double y2 = cy + r * Math.Sin(radEnd);

            bool isLargeArc = angle > 180;

            // Neon fuchsia/purple or emerald green depending on the score
            var color = pct >= 60 
                ? Color.FromRgb(0x10, 0xB9, 0x81) // Verde esmeralda (#10B981)
                : Color.FromRgb(0xD9, 0x46, 0xEF); // Magenta/Violeta (#D946EF)

            var arcBrush = new SolidColorBrush(color);

            var arc = new Path
            {
                Stroke = arcBrush,
                StrokeThickness = strokeWidth,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                Fill = Brushes.Transparent,
                Data = new PathGeometry(new[]
                {
                    new PathFigure(new Point(x1, y1), new PathSegment[]
                    {
                        new ArcSegment(
                            new Point(x2, y2),
                            new Size(r, r), 0,
                            isLargeArc,
                            SweepDirection.Clockwise, true)
                    }, false)
                })
            };

            // Optional: Subtle drop shadow to give it neon glow
            var glowEffect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = color,
                BlurRadius = 12,
                ShadowDepth = 0,
                Opacity = 0.65
            };
            arc.Effect = glowEffect;

            ArcCanvas.Children.Add(arc);
        }
    }
}
