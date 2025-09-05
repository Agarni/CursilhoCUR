using Avalonia.Data.Converters;
using Avalonia.Media;
using System.Globalization;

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

public static class BooleanConverters
{
    public static readonly IntToBoolConverter IntToBool = new();
}

public static class GeneralConverters
{
    public static readonly BoolToColorConverter BoolToColor = new();
    public static readonly BoolToFontWeightConverter BoolToFontWeight = new();
    public static readonly NotNullConverter NotNull = new();
    public static readonly TituloConverter Titulo = new();
}