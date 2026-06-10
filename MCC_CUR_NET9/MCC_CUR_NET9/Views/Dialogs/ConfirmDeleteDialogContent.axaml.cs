using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace MCC_CUR_NET9.Views.Dialogs;

public partial class ConfirmDeleteDialogContent : UserControl, IDialogContent
{
    public Action<bool>? CloseAction { get; set; }

    public static readonly StyledProperty<string> MessageProperty =
        AvaloniaProperty.Register<ConfirmDeleteDialogContent, string>(nameof(Message), string.Empty);

    public static readonly StyledProperty<string> ConfirmTextProperty =
        AvaloniaProperty.Register<ConfirmDeleteDialogContent, string>(nameof(ConfirmText), "Confirmar");

    public static readonly StyledProperty<string> CancelTextProperty =
        AvaloniaProperty.Register<ConfirmDeleteDialogContent, string>(nameof(CancelText), "Cancelar");

    public static readonly StyledProperty<bool> ShowCancelButtonProperty =
        AvaloniaProperty.Register<ConfirmDeleteDialogContent, bool>(nameof(ShowCancelButton), true);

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

    public bool ShowCancelButton
    {
        get => GetValue(ShowCancelButtonProperty);
        set => SetValue(ShowCancelButtonProperty, value);
    }

    public ConfirmDeleteDialogContent()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnConfirmClick(object? sender, RoutedEventArgs e)
    {
        CloseAction?.Invoke(true);
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        CloseAction?.Invoke(false);
    }
}
