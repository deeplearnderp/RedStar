using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using RedStar.Models;

namespace RedStar.Converters;

public sealed class LogLevelToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var key = value is LogLevel level ? level switch
        {
            LogLevel.Trace => "Brush.Log.Trace",
            LogLevel.Debug => "Brush.Log.Debug",
            LogLevel.Info => "Brush.Log.Info",
            LogLevel.Warning => "Brush.Log.Warning",
            LogLevel.Error => "Brush.Log.Error",
            _ => "Brush.Text.Secondary"
        } : "Brush.Text.Secondary";

        return Application.Current.TryFindResource(key) as Brush
               ?? Brushes.Gray;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
