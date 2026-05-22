using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace RedStar.Converters;

public sealed class RouteEqualsConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Length < 2) return false;
        var route = values[0]?.ToString();
        var selected = values[1]?.ToString();
        return string.Equals(route, selected, StringComparison.OrdinalIgnoreCase);
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
