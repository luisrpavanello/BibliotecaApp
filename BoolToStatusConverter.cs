using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace BibliotecaApp;

public class BoolToStatusConverter : IValueConverter
{
    public static readonly BoolToStatusConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isBorrowed)
        {
            return isBorrowed ? "❌ Emprestado" : "✅ Disponível";
        }
        return "❓ Desconhecido";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}