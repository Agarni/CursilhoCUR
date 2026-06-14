using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Material.Icons;
using Material.Icons.Avalonia;

namespace MCC_CUR_NET9.Views.Dialogs;

public partial class ModernDialogWindow : Window
{
    public static readonly StyledProperty<string> MessageProperty =
        AvaloniaProperty.Register<ModernDialogWindow, string>(nameof(Message), string.Empty);

    public static readonly StyledProperty<string> ConfirmTextProperty =
        AvaloniaProperty.Register<ModernDialogWindow, string>(nameof(ConfirmText), "OK");

    public static readonly StyledProperty<string> CancelTextProperty =
        AvaloniaProperty.Register<ModernDialogWindow, string>(nameof(CancelText), "Cancelar");

    public static readonly StyledProperty<bool> ShowCancelProperty =
        AvaloniaProperty.Register<ModernDialogWindow, bool>(nameof(ShowCancel), true);

    public static readonly StyledProperty<ModernDialogIcon> DialogIconProperty =
        AvaloniaProperty.Register<ModernDialogWindow, ModernDialogIcon>(nameof(DialogIcon), ModernDialogIcon.Info);

    public string Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public string ConfirmText
    {
        get => GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    public string CancelText
    {
        get => GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    public bool ShowCancel
    {
        get => GetValue(ShowCancelProperty);
        set => SetValue(ShowCancelProperty, value);
    }

    public ModernDialogIcon DialogIcon
    {
        get => GetValue(DialogIconProperty);
        set => SetValue(DialogIconProperty, value);
    }

    private readonly TaskCompletionSource<bool> _tcs = new();
    private bool _mouseDownForWindowMoving;
    private PointerPoint _originalPoint;

    public Task<bool> Result => _tcs.Task;

    public ModernDialogWindow()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = this;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        CanResize = false;
        SizeToContent = SizeToContent.WidthAndHeight;
        MinWidth = 380;
        MaxWidth = 540;
        UpdateIconDisplay();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        this.FindControl<Button>("ConfirmButton")?.Focus();
    }

    private void UpdateIconDisplay()
    {
        var iconBorder = this.FindControl<Border>("IconBorder");
        var iconControl = this.FindControl<MaterialIcon>("DialogIconControl");
        if (iconBorder == null || iconControl == null) return;

        var (kind, bgColor, fgColor) = DialogIcon switch
        {
            ModernDialogIcon.Warning => (MaterialIconKind.Warning, Color.Parse("#40FF9800"), Color.Parse("#F57C00")),
            ModernDialogIcon.Error => (MaterialIconKind.AlertCircle, Color.Parse("#40F44336"), Color.Parse("#D32F2F")),
            ModernDialogIcon.Question => (MaterialIconKind.HelpCircle, Color.Parse("#401565C0"), Color.Parse("#1565C0")),
            ModernDialogIcon.Success => (MaterialIconKind.CheckCircle, Color.Parse("#404CAF50"), Color.Parse("#388E3C")),
            _ => (MaterialIconKind.Information, Color.Parse("#401565C0"), Color.Parse("#1565C0"))
        };

        iconControl.Kind = kind;
        iconControl.Foreground = new SolidColorBrush(fgColor);
        iconBorder.Background = new SolidColorBrush(bgColor);
    }

    private void HeaderBorder_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (WindowState == WindowState.Maximized || WindowState == WindowState.FullScreen) return;
        _mouseDownForWindowMoving = true;
        _originalPoint = e.GetCurrentPoint(this);
    }

    private void HeaderBorder_OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_mouseDownForWindowMoving) return;
        var currentPoint = e.GetCurrentPoint(this);
        Position = new PixelPoint(
            Position.X + (int)(currentPoint.Position.X - _originalPoint.Position.X),
            Position.Y + (int)(currentPoint.Position.Y - _originalPoint.Position.Y));
    }

    private void HeaderBorder_OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _mouseDownForWindowMoving = false;
    }

    private void OnConfirmClick(object? sender, RoutedEventArgs e)
    {
        _tcs.TrySetResult(true);
        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        _tcs.TrySetResult(false);
        Close();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DialogIconProperty)
            UpdateIconDisplay();
    }

    protected override void OnClosed(EventArgs e)
    {
        _tcs.TrySetResult(false);
        base.OnClosed(e);
    }
}

public enum ModernDialogIcon
{
    Info,
    Warning,
    Error,
    Question,
    Success
}
