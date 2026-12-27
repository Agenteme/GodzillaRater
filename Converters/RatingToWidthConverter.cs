using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace GodzillaRater.Converters;

public class RatingToWidthConverter : IValueConverter
{
    private const double StarWidth = 30;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is double rating ? rating * StarWidth : 0.0;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}