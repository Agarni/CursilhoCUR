using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;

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

    public Task<bool> Result => _tcs.Task;

    public ModernDialogWindow()
    {
        InitializeComponent();
        DataContext = this;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        CanResize = false;
        SizeToContent = SizeToContent.WidthAndHeight;
        MinWidth = 360;
        MaxWidth = 520;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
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
