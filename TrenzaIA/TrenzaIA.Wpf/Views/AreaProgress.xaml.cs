using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace TrenzaIA.Wpf
{
    public partial class AreaProgress : UserControl
    {
        public static readonly DependencyProperty AreaNameProperty =
            DependencyProperty.Register("AreaName", typeof(string), typeof(AreaProgress),
                new PropertyMetadata("Área", OnPropsChanged));

        public static readonly DependencyProperty PercentageProperty =
            DependencyProperty.Register("Percentage", typeof(double), typeof(AreaProgress),
                new PropertyMetadata(50.0, OnPropsChanged));

        public static readonly DependencyProperty BarColorProperty =
            DependencyProperty.Register("BarColor", typeof(Brush), typeof(AreaProgress),
                new PropertyMetadata(new SolidColorBrush(Color.FromRgb(45, 138, 78)), OnPropsChanged));

        public string AreaName
        {
            get => (string)GetValue(AreaNameProperty);
            set => SetValue(AreaNameProperty, value);
        }

        public double Percentage
        {
            get => (double)GetValue(PercentageProperty);
            set => SetValue(PercentageProperty, value);
        }

        public Brush BarColor
        {
            get => (Brush)GetValue(BarColorProperty);
            set => SetValue(BarColorProperty, value);
        }

        public AreaProgress()
        {
            InitializeComponent();
        }

        private static void OnPropsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AreaProgress bar)
                bar.UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            AreaLabel.Text = AreaName;
            PercentLabel.Text = $"{Percentage}%";
            FilledBar.Background = BarColor;

            double filled = Percentage;
            double empty = 100 - filled;
            if (filled < 0) filled = 0;
            if (empty < 0) empty = 0;

            FilledCol.Width = new GridLength(filled, GridUnitType.Star);
            EmptyCol.Width = new GridLength(empty, GridUnitType.Star);
        }
    }
}
