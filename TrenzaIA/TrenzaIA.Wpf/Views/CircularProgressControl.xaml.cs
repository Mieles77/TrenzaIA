using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace TrenzaIA.Wpf.Views
{
    public partial class CircularProgressControl : UserControl
    {
        public static readonly DependencyProperty PercentageProperty =
            DependencyProperty.Register(nameof(Percentage), typeof(double),
                typeof(CircularProgressControl),
                new PropertyMetadata(0.0, OnPercentageChanged));

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register(nameof(Label), typeof(string),
                typeof(CircularProgressControl),
                new PropertyMetadata("", OnLabelChanged));

        public double Percentage
        {
            get => (double)GetValue(PercentageProperty);
            set => SetValue(PercentageProperty, value);
        }

        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }

        public CircularProgressControl()
        {
            InitializeComponent();
            Loaded += (_, _) => DrawArc();
        }

        private static void OnPercentageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((CircularProgressControl)d).DrawArc();

        private static void OnLabelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((CircularProgressControl)d).LabelText.Text = e.NewValue?.ToString() ?? "";

        private void DrawArc()
        {
            ProgressCanvas.Children.Clear();

            double cx = 36, cy = 36, r = 28, strokeWidth = 7;

            // Background circle
            var bg = new Ellipse
            {
                Width = r * 2, Height = r * 2,
                Stroke = new SolidColorBrush(Color.FromRgb(0xE8, 0xF0, 0xEB)),
                StrokeThickness = strokeWidth,
                Fill = Brushes.Transparent
            };
            Canvas.SetLeft(bg, cx - r);
            Canvas.SetTop(bg, cy - r);
            ProgressCanvas.Children.Add(bg);

            // Foreground arc
            double pct = Math.Clamp(Percentage, 0, 100);
            double angle = pct / 100.0 * 360.0;

            if (angle >= 360) angle = 359.99;

            double radStart = -90 * Math.PI / 180;
            double radEnd = (angle - 90) * Math.PI / 180;

            double x1 = cx + r * Math.Cos(radStart);
            double y1 = cy + r * Math.Sin(radStart);
            double x2 = cx + r * Math.Cos(radEnd);
            double y2 = cy + r * Math.Sin(radEnd);

            bool isLargeArc = angle > 180;

            var arc = new Path
            {
                Stroke = new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x72)),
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

            ProgressCanvas.Children.Add(arc);
            LabelText.Text = Label;
        }
    }
}
