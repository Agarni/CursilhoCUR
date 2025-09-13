using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using System.Globalization;

namespace MCC_CUR_NET9.Converters;

public class LiquidGlassBackgroundStateConverter : IMultiValueConverter
{
    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count == 0 || values[0] is not IBrush brush)
            return AvaloniaProperty.UnsetValue;

        var state = parameter?.ToString() ?? "Normal";

        if (brush is ISolidColorBrush solid)
        {
            var color = solid.Color;

            return state switch
            {
                "Hover" => CreateGradient(color, 0xA0, 0x60),   // mais forte
                "Pressed" => CreateGradient(color, 0xE0, 0x90), // bem forte
                "Disabled" => new SolidColorBrush(Color.FromArgb(0x60, color.R, color.G, color.B)),
                _ => CreateGradient(color, 0x80, 0x40),         // Normal
            };
        }

        return brush;
    }

    public object[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture) =>
        Array.Empty<object>();

    private IBrush CreateGradient(Color color, byte alpha1, byte alpha2)
    {
        return new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop { Offset = 0, Color = Color.FromArgb(alpha1, color.R, color.G, color.B) },
                new GradientStop { Offset = 1, Color = Color.FromArgb(alpha2, color.R, color.G, color.B) }
            }
        };
    }
}