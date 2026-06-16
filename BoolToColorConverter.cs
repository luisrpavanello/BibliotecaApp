using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace BibliotecaApp;

public class BoolToColorConverter : IValueConverter
{
    public static readonly BoolToColorConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isBorrowed)
        {
            return isBorrowed
                ? new SolidColorBrush(Color.Parse("#E74C3C"))  // Red — borrowed
                : new SolidColorBrush(Color.Parse("#27AE60")); // Green — available
        }
        return new SolidColorBrush(Color.Parse("#95A5A6")); // Grey — unknown
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}