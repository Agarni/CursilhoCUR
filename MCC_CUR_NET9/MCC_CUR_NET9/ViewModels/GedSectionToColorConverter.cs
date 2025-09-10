using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace MCC_CUR_NET9.ViewModels;

public class GedSectionToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var selected = value as string;
        var section = parameter as string;
        if (selected == section)
            return new SolidColorBrush(Color.Parse("#D0F0E0")); // Verde claro
        return new SolidColorBrush(Colors.Transparent);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
