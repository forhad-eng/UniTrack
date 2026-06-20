using System.Globalization;
using Microsoft.Maui.Controls;

namespace UniTrack.Converters
{
    public class CompleteButtonTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCompleted)
                return isCompleted ? "↩️ Reopen" : "✅ Complete";
            return "✅ Complete";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}