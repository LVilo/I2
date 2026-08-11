using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Converters
{
    public class StringToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string colorString && !string.IsNullOrEmpty(colorString))
            {
                try
                {
                    // Пытаемся преобразовать строку в Brush (поддерживает #RRGGBB, названия цветов и т.д.)
                    var converter = new BrushConverter();
                    return converter.ConvertFromString(colorString) ?? Brushes.Transparent;
                }
                catch
                {
                    return Brushes.Transparent;
                }
            }
            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}