using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Converters;

public class EquipeToBackgroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Equipe equipe)
        {
            return equipe switch
            {
                Equipe.Vanguarda or Equipe.AuxiliarVanguarda => SolidColorBrush.Parse("#E3F2FD"),
                _ => SolidColorBrush.Parse("#FFF3E0"),
            };
        }
        return SolidColorBrush.Parse("#FFF3E0");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class EquipeToForegroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Equipe equipe)
        {
            return equipe switch
            {
                Equipe.Vanguarda or Equipe.AuxiliarVanguarda => SolidColorBrush.Parse("#1565C0"),
                _ => SolidColorBrush.Parse("#E65100"),
            };
        }
        return SolidColorBrush.Parse("#E65100");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}



