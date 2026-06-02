using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace TrenzaIA.Wpf.Converters
{
    // Bool → Visibility
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Bool → Visibility (inverso)
    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Opcion seleccionada → color de fondo de la tarjeta
    public class OpcionBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true
                ? new SolidColorBrush(Color.FromArgb(204, 59, 40, 110))   // glassy active purple #CC3B286E
                : new SolidColorBrush(Color.FromArgb(204, 19, 16, 30));    // glassy card dark #CC13101E
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Opcion seleccionada → color borde tarjeta
    public class OpcionBorderConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true
                ? new SolidColorBrush(Color.FromRgb(124, 58, 237))    // vibrant purple #7C3AED
                : new SolidColorBrush(Color.FromRgb(42, 34, 68));     // neutral dark purple border #2A2244
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Opcion seleccionada → color del círculo letra
    public class LetraCircleBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true
                ? new SolidColorBrush(Color.FromRgb(124, 58, 237))
                : new SolidColorBrush(Color.FromRgb(42, 34, 68));
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Opcion seleccionada → color texto letra
    public class LetraForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true
                ? new SolidColorBrush(Colors.White)
                : new SolidColorBrush(Color.FromRgb(165, 161, 184));  // light gray-purple
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Dot: Activo → violet, Respondida → purple, nada → dark purple border
    public class DotColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type t, object p, CultureInfo c)
        {
            bool activo    = values[0] is true;
            bool respondida = values[1] is true;
            if (activo)     return new SolidColorBrush(Color.FromRgb(167, 139, 250)); // lavender
            if (respondida) return new SolidColorBrush(Color.FromRgb(124, 58, 237)); // purple
            return new SolidColorBrush(Color.FromRgb(42, 34, 68));                  // dark purple border
        }
        public object[] ConvertBack(object v, Type[] t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Dot size: activo → 12, normal → 9
    public class DotSizeConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true ? 12.0 : 9.0;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Progreso double → GridLength para la barra
    public class ProgresoWidthConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type t, object p, CultureInfo c)
        {
            if (values[0] is double progreso && values[1] is double totalWidth)
                return totalWidth * progreso / 100.0;
            return 0.0;
        }
        public object[] ConvertBack(object v, Type[] t, object p, CultureInfo c) => throw new NotImplementedException();
    }
}
