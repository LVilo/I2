using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Converters
{
    public class PortStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                // Ваша логика преобразования статуса в Color
                // Например:
                return status switch
                {
                    "Open" => Colors.Green,
                    "Closed" => Colors.Red,
                    _ => Colors.Gray
                };
            }
            return Colors.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}