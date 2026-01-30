using System.Globalization;
using Microsoft.Maui.Graphics;

namespace StackTraceVisioMaui.Converters
{
    public class LineHighlightConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isHighlighted && isHighlighted)
            {
                return Color.FromArgb("#337C3AED"); // Primary with low opacity
            }
            return Colors.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
