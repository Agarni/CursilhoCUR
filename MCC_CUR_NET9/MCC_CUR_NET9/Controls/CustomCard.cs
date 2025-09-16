using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace MCC_CUR_NET9.Controls;

public class CustomCard : TemplatedControl
{
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<CustomCard, object?>(nameof(Header));

    public static readonly StyledProperty<object?> ContentProperty =
        AvaloniaProperty.Register<CustomCard, object?>(nameof(Content));

    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<CustomCard, object?>(nameof(Footer));

    public static readonly StyledProperty<IBrush?> HeaderBackgroundProperty =
        AvaloniaProperty.Register<CustomCard, IBrush?>(nameof(HeaderBackground), Brush.Parse("#2196F3"));

    public static readonly StyledProperty<IBrush?> ContentBackgroundProperty =
        AvaloniaProperty.Register<CustomCard, IBrush?>(nameof(ContentBackground), Brush.Parse("#FFFFFF"));

    public static readonly StyledProperty<IBrush?> FooterBackgroundProperty =
        AvaloniaProperty.Register<CustomCard, IBrush?>(nameof(FooterBackground), Brush.Parse("#F8F9FA"));

    public static new readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        AvaloniaProperty.Register<CustomCard, CornerRadius>(nameof(CornerRadius), new CornerRadius(10));

    public static readonly StyledProperty<bool> IsHeaderVisibleProperty =
        AvaloniaProperty.Register<CustomCard, bool>(nameof(IsHeaderVisible), true);

    public static readonly StyledProperty<bool> IsFooterVisibleProperty =
        AvaloniaProperty.Register<CustomCard, bool>(nameof(IsFooterVisible), true);

    public static readonly StyledProperty<bool> IsContentScrollableProperty =
        AvaloniaProperty.Register<CustomCard, bool>(nameof(IsContentScrollable), true);

    public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
        AvaloniaProperty.Register<CustomCard, BoxShadows>(nameof(BoxShadow), 
            new BoxShadows(new BoxShadow
            {
                Blur = 10,
                OffsetX = 0,
                OffsetY = 2,
                Spread = 0,
                Color = Color.Parse("#25000000") // 15% preto - sombra uniforme
            }));

    public static readonly StyledProperty<bool> HasShadowProperty =
        AvaloniaProperty.Register<CustomCard, bool>(nameof(HasShadow), true);

    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    public IBrush? HeaderBackground
    {
        get => GetValue(HeaderBackgroundProperty);
        set => SetValue(HeaderBackgroundProperty, value);
    }

    public IBrush? ContentBackground
    {
        get => GetValue(ContentBackgroundProperty);
        set => SetValue(ContentBackgroundProperty, value);
    }

    public IBrush? FooterBackground
    {
        get => GetValue(FooterBackgroundProperty);
        set => SetValue(FooterBackgroundProperty, value);
    }

    public new CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public bool IsHeaderVisible
    {
        get => GetValue(IsHeaderVisibleProperty);
        set => SetValue(IsHeaderVisibleProperty, value);
    }

    public bool IsFooterVisible
    {
        get => GetValue(IsFooterVisibleProperty);
        set => SetValue(IsFooterVisibleProperty, value);
    }

    public bool IsContentScrollable
    {
        get => GetValue(IsContentScrollableProperty);
        set => SetValue(IsContentScrollableProperty, value);
    }

    public BoxShadows BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }

    public bool HasShadow
    {
        get => GetValue(HasShadowProperty);
        set => SetValue(HasShadowProperty, value);
    }
}