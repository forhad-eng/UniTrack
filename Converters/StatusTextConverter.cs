using System.Globalization;
using Microsoft.Maui.Controls;

namespace UniTrack.Converters
{
    public class StatusTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCompleted)
                return isCompleted ? "✅ COMPLETED" : "⏳ IN PROGRESS";
            return "⏳ IN PROGRESS";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}