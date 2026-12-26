using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace GodzillaRater.Converters;

public class PosterConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string fileName || string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        var uri = new Uri($"avares://GodzillaRater/Assets/Posters/{fileName}");

        if (!AssetLoader.Exists(uri))
        {
            return null;
        }

        return new Bitmap(AssetLoader.Open(uri));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}