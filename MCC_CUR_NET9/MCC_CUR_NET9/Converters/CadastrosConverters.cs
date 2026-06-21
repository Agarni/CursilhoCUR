using Avalonia.Data.Converters;
using Avalonia.Media;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Converters;

public class BoolToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue && boolValue)
        {
            return Brush.Parse("#2E7D32"); // Verde mais escuro quando selecionado
        }
        return Brush.Parse("#4CAF50"); // Verde normal
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BoolToFontWeightConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue && boolValue)
        {
            return Avalonia.Media.FontWeight.Bold;
        }
        return Avalonia.Media.FontWeight.Normal;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class NotNullConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value != null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BoolNegationConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is bool boolValue && !boolValue;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class TituloConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool mostrandoTodos && mostrandoTodos)
        {
            return "?? TODOS OS CURSILHISTAS";
        }
        return "?? CURSILHISTAS FILTRADOS";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class IntToBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is int intValue && intValue != 0;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is bool boolValue && boolValue ? 1 : 0;
    }
}

// Converter simples para destaque de sele��o - usando item comparado com selecionado
public class ItemSelectedConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count >= 2 && values[0] is not null && values[1] is not null)
        {
            // Compara se o item atual é igual ao item selecionado
            var obj1 = values[0];
            var obj2 = values[1];
            bool isSelected = ReferenceEquals(obj1, obj2) || (obj1?.Equals(obj2) == true);
            
            if (parameter?.ToString() == "Background")
            {
                return isSelected ? Brush.Parse("#E3F2FD") : Brush.Parse("Transparent");
            }
            else if (parameter?.ToString() == "Border")
            {
                return isSelected ? Brush.Parse("#2196F3") : Brush.Parse("Transparent");
            }
            else if (parameter?.ToString() == "CursilhistaBackground")
            {
                return isSelected ? Brush.Parse("#E8F5E8") : Brush.Parse("Transparent");
            }
        }
        return Brush.Parse("Transparent");
    }
}

// Converter para indicar se uma cidade tem cursilhistas
public class CidadeComCursilhistasConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int count)
        {
            return count > 0 ? Brush.Parse("#4CAF50") : Brush.Parse("#9E9E9E");
        }
        return Brush.Parse("#9E9E9E");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

// Converter para status de ativo/inativo
public class StatusAtivoConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isAtivo && isAtivo)
        {
            return "Ativo";
        }
        else if (value is int intValue && intValue != 0)
        {
            return "Ativo";
        }
        return "Inativo";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString()?.ToLower() == "ativo";
    }
}

// Converters est�ticos para uso f�cil
public static class BooleanConverters
{
    public static readonly IntToBoolConverter IntToBool = new();
    public static readonly StatusAtivoConverter StatusAtivo = new();
}

public static class GeneralConverters
{
    public static readonly BoolToColorConverter BoolToColor = new();
    public static readonly BoolToFontWeightConverter BoolToFontWeight = new();
    public static readonly NotNullConverter NotNull = new();
    public static readonly BoolNegationConverter BoolNegation = new();
    public static readonly TituloConverter Titulo = new();
    public static readonly CidadeComCursilhistasConverter CidadeComCursilhistas = new();
    public static readonly ItemSelectedConverter ItemSelected = new();
}

// Helper para obter valores de enum com suas descrições
public static class EnumHelper
{
    public static List<EnumValueDescription> GetEnumValues<T>() where T : Enum
    {
        var values = new List<EnumValueDescription>();
        foreach (T enumValue in Enum.GetValues(typeof(T)))
        {
            var fieldInfo = typeof(T).GetField(enumValue.ToString());
            var descriptionAttribute = fieldInfo?.GetCustomAttribute<DescriptionAttribute>();
            values.Add(new EnumValueDescription
            {
                Value = enumValue,
                Description = descriptionAttribute?.Description ?? enumValue.ToString()
            });
        }
        return values;
    }

    public static Array GetValues<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T));
    }
}

public class EnumValueDescription
{
    public object? Value { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class BoolToStringConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue && parameter is string paramString)
        {
            var options = paramString.Split('|');
            if (options.Length == 2)
            {
                return boolValue ? options[0] : options[1];
            }
        }
        return value?.ToString();
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (parameter is string paramString)
        {
            var options = paramString.Split('|');
            if (options.Length == 2 && value is string text)
            {
                if (string.Equals(text, options[0], StringComparison.OrdinalIgnoreCase))
                    return true;

                if (string.Equals(text, options[1], StringComparison.OrdinalIgnoreCase))
                    return false;
            }
        }

        return value is bool boolValue && boolValue;
    }
}

public class DateOnlyToDateTimeConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateOnly dateOnly)
        {
            return dateOnly.ToDateTime(TimeOnly.MinValue);
        }
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime dateTime)
        {
            return DateOnly.FromDateTime(dateTime);
        }
        return null;
    }
}

public class EqualityConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Equals(value, parameter);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}