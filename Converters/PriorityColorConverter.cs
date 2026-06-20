using System.Globalization;
using Microsoft.Maui.Controls;
using UniTrack.Models;

namespace UniTrack.Converters
{
    public class PriorityColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is PriorityLevel priority)
            {
                return priority switch
                {
                    PriorityLevel.High => Colors.Red,
                    PriorityLevel.Medium => Colors.Orange,
                    PriorityLevel.Low => Colors.Green,
                    _ => Colors.Gray
                };
            }
            return Colors.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}