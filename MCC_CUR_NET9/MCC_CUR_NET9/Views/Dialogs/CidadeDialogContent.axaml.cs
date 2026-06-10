using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace MCC_CUR_NET9.Views.Dialogs;

public partial class CidadeDialogContent : UserControl, IDialogContent
{
    public Action<bool>? CloseAction { get; set; }

    public CidadeDialogContent()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnSalvarClick(object? sender, RoutedEventArgs e)
    {
        CloseAction?.Invoke(true);
    }

    private void OnCancelarClick(object? sender, RoutedEventArgs e)
    {
        CloseAction?.Invoke(false);
    }
}
