using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.ViewModels;

namespace MCC_CUR_NET9.Views;

public partial class CadastrosView : UserControl
{
    private bool _isConfigured;

    public CadastrosView()
    {
        DataContext = new CadastrosViewModel();
        AvaloniaXamlLoader.Load(this);
        
        this.Loaded += OnCadastrosViewLoaded;
    }
    
    private void OnCadastrosViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isConfigured)
        {
            ForceBindingsRefresh();
            return;
        }

        var vm = (CadastrosViewModel)DataContext!;
        vm.CursilhoPadrao = MainWindowViewModel.Config.CursilhoPadrao;

        _isConfigured = true;
    }

    private void ForceBindingsRefresh()
    {
        var current = DataContext;
        DataContext = null;
        DataContext = current;
        this.InvalidateMeasure();
        this.InvalidateArrange();
    }
}
