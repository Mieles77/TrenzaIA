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
                ? new SolidColorBrush(Color.FromRgb(254, 249, 235))   // crema dorado al seleccionar
                : new SolidColorBrush(Colors.White);
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Opcion seleccionada → color borde tarjeta
    public class OpcionBorderConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true
                ? new SolidColorBrush(Color.FromRgb(180, 130, 20))    // dorado oscuro
                : new SolidColorBrush(Color.FromRgb(230, 222, 210));  // borde neutro
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Opcion seleccionada → color del círculo letra
    public class LetraCircleBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true
                ? new SolidColorBrush(Color.FromRgb(180, 130, 20))
                : new SolidColorBrush(Color.FromRgb(230, 222, 210));
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Opcion seleccionada → color texto letra
    public class LetraForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true
                ? new SolidColorBrush(Colors.White)
                : new SolidColorBrush(Color.FromRgb(100, 80, 40));
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    // Dot: Activo → negro, Respondida → dorado, nada → gris claro
    public class DotColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type t, object p, CultureInfo c)
        {
            bool activo    = values[0] is true;
            bool respondida = values[1] is true;
            if (activo)     return new SolidColorBrush(Color.FromRgb(30, 25, 15));
            if (respondida) return new SolidColorBrush(Color.FromRgb(180, 130, 20));
            return new SolidColorBrush(Color.FromRgb(210, 200, 185));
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
