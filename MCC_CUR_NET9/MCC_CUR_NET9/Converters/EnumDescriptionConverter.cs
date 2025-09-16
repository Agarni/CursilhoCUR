using System;
using System.ComponentModel;
using System.Globalization;
using Avalonia.Data.Converters;

namespace MCC_CUR_NET9.Converters;

public class EnumDescriptionConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null) return string.Empty;

        var name = value.ToString();
        if (string.IsNullOrEmpty(name))
            return string.Empty;

        var field = value.GetType().GetField(name);
        if (field == null)
            return name;

        var attribute = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;

        return attribute?.Description ?? name;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Aqui convertemos a string de volta para o Enum
        foreach (var field in targetType.GetFields())
        {
            var attribute = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
            if (attribute != null && value is string strValue && attribute.Description == strValue)
                return Enum.Parse(targetType, field.Name);
        }

        if (value is string str)
            return Enum.Parse(targetType, str);
        return null;
    }
}