using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using TrenzaIA.Wpf.Models;

namespace TrenzaIA.Wpf.Views
{
    public partial class LineChartControl : UserControl
    {
        public static readonly DependencyProperty DataPointsProperty =
            DependencyProperty.Register(nameof(DataPoints), typeof(List<SimulacroScore>),
                typeof(LineChartControl),
                new PropertyMetadata(null, OnDataChanged));

        public List<SimulacroScore> DataPoints
        {
            get => (List<SimulacroScore>)GetValue(DataPointsProperty);
            set => SetValue(DataPointsProperty, value);
        }

        public LineChartControl()
        {
            InitializeComponent();
            Loaded += (_, _) => DrawChart();
            SizeChanged += (_, _) => DrawChart();
        }

        private static void OnDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ctrl = (LineChartControl)d;
            ctrl.XLabels.ItemsSource = e.NewValue as List<SimulacroScore>;
            ctrl.DrawChart();
        }

        private void DrawChart()
        {
            ChartCanvas.Children.Clear();

            var data = DataPoints;
            if (data == null || data.Count < 2) return;

            double w = ChartCanvas.ActualWidth;
            double h = ChartCanvas.ActualHeight;
            if (w < 10 || h < 10) return;

            double padLeft = 36, padRight = 16, padTop = 20, padBottom = 16;
            double chartW = w - padLeft - padRight;
            double chartH = h - padTop - padBottom;

            int maxScore = 500;
            int minScore = 0;
            double scoreRange = maxScore - minScore;

            int count = data.Count;
            double stepX = chartW / (count - 1);

            // Compute points
            var pts = new Point[count];
            for (int i = 0; i < count; i++)
            {
                double x = padLeft + i * stepX;
                double y = padTop + chartH - (data[i].Score - minScore) / scoreRange * chartH;
                pts[i] = new Point(x, y);
            }

            // Y-axis grid lines + labels
            int[] yTicks = { 0, 100, 200, 300, 400, 500 };
            foreach (var tick in yTicks)
            {
                double y = padTop + chartH - (tick - minScore) / scoreRange * chartH;

                var gridLine = new Line
                {
                    X1 = padLeft, Y1 = y, X2 = w - padRight, Y2 = y,
                    Stroke = new SolidColorBrush(Color.FromArgb(80, 0xCC, 0xDD, 0xCC)),
                    StrokeThickness = 1,
                    StrokeDashArray = new DoubleCollection { 4, 4 }
                };
                ChartCanvas.Children.Add(gridLine);

                var label = new TextBlock
                {
                    Text = tick.ToString(),
                    FontSize = 9,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x9A, 0xAF, 0xA2))
                };
                Canvas.SetLeft(label, 0);
                Canvas.SetTop(label, y - 7);
                ChartCanvas.Children.Add(label);
            }

            // Fill area under curve
            var areaFigure = new PathFigure
            {
                StartPoint = new Point(pts[0].X, padTop + chartH),
                IsClosed = true
            };
            areaFigure.Segments.Add(new LineSegment(pts[0], false));
            for (int i = 1; i < count; i++)
                areaFigure.Segments.Add(new LineSegment(pts[i], true));
            areaFigure.Segments.Add(new LineSegment(new Point(pts[count - 1].X, padTop + chartH), false));

            var areaPath = new Path
            {
                Data = new PathGeometry(new[] { areaFigure }),
                Fill = new LinearGradientBrush(
                    Color.FromArgb(80, 0x4C, 0xAF, 0x72),
                    Color.FromArgb(5, 0x4C, 0xAF, 0x72),
                    new Point(0, 0), new Point(0, 1))
            };
            ChartCanvas.Children.Add(areaPath);

            // Line
            var lineFigure = new PathFigure { StartPoint = pts[0] };
            for (int i = 1; i < count; i++)
                lineFigure.Segments.Add(new LineSegment(pts[i], true));

            var linePath = new Path
            {
                Data = new PathGeometry(new[] { lineFigure }),
                Stroke = new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x72)),
                StrokeThickness = 2.5,
                StrokeLineJoin = PenLineJoin.Round,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            ChartCanvas.Children.Add(linePath);

            // Data points + score labels
            for (int i = 0; i < count; i++)
            {
                var pt = pts[i];
                bool isLast = i == count - 1;

                // Dot
                double dotSize = isLast ? 10 : 7;
                var dot = new Ellipse
                {
                    Width = dotSize, Height = dotSize,
                    Fill = new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x72)),
                    Stroke = Brushes.White,
                    StrokeThickness = 2
                };
                Canvas.SetLeft(dot, pt.X - dotSize / 2);
                Canvas.SetTop(dot, pt.Y - dotSize / 2);
                ChartCanvas.Children.Add(dot);

                // Score label
                var scoreLabel = new Border
                {
                    Background = isLast
                        ? new SolidColorBrush(Color.FromRgb(0x1C, 0x3A, 0x2B))
                        : Brushes.Transparent,
                    CornerRadius = new CornerRadius(4),
                    Padding = isLast ? new Thickness(5, 2, 5, 2) : new Thickness(0)
                };
                var scoreTb = new TextBlock
                {
                    Text = data[i].Score.ToString(),
                    FontSize = 10,
                    FontWeight = isLast ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = isLast
                        ? Brushes.White
                        : new SolidColorBrush(Color.FromRgb(0x7A, 0x8F, 0x82))
                };
                scoreLabel.Child = scoreTb;

                Canvas.SetLeft(scoreLabel, pt.X - (isLast ? 15 : 10));
                Canvas.SetTop(scoreLabel, pt.Y - (isLast ? 24 : 20));
                ChartCanvas.Children.Add(scoreLabel);
            }
        }
    }
}
