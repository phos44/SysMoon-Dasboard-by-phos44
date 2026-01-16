using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SysMonDashboard.Converters
{
    /// Конвертер статуса в цвет индикатора
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "Готов" => new SolidColorBrush(Colors.Green),
                    "Активен" => new SolidColorBrush(Colors.Green),
                    "Мониторинг активен" => new SolidColorBrush(Colors.Green),
                    "Приостановлено" => new SolidColorBrush(Colors.Orange),
                    _ => new SolidColorBrush(Colors.Red)
                };
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

