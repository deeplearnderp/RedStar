using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace RedStar.Converters;

public sealed class ConfidenceToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var raw = value is double d ? d : 0;
        var confidence = raw > 1 ? raw / 100.0 : raw;
        var key = confidence switch
        {
            >= 0.85 => "Brush.Status.Success",
            >= 0.6 => "Brush.Status.Warning",
            _ => "Brush.Status.Error"
        };

        return Application.Current.TryFindResource(key) as Brush
               ?? Brushes.Gray;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
