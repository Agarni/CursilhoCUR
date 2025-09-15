using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Material.Icons;

namespace MCC_CUR_NET9.Converters
{
    public class BoolToIconConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                // Para o caso da mensagem: se EhMeditacao é true, mostra ícone de meditação, senão de mensagem
                return boolValue ? MaterialIconKind.Meditation : MaterialIconKind.MessageText;
            }
            
            return MaterialIconKind.MessageText; // fallback
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}