using Avalonia.Data.Converters;
using System;
using System.Globalization;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Converters;

public class EnumToDescriptionSelectedItemConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // value: Enum (ex: Sexo)
        // parameter: EnumValueDescription[]
        if (value == null || parameter == null)
            return null;
        var enumValue = value;
        var list = parameter as System.Collections.IEnumerable;
        if (list == null)
            return null;
        foreach (var item in list)
        {
            if (item is EnumValueDescription desc && desc.Value?.Equals(enumValue) == true)
                return desc;
        }
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // value: EnumValueDescription
        if (value is EnumValueDescription desc)
            return desc.Value;
        return null;
    }
}
