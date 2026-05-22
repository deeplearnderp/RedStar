using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using RedStar.Models;

namespace RedStar.Converters;

public sealed class ConnectionStateToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var key = value is ConnectionState state ? state switch
        {
            ConnectionState.Connected => "Brush.Status.Success",
            ConnectionState.Connecting => "Brush.Status.Warning",
            ConnectionState.Degraded => "Brush.Status.Warning",
            _ => "Brush.Status.Offline"
        } : "Brush.Status.Offline";

        return Application.Current.TryFindResource(key) as Brush
               ?? Brushes.Gray;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
