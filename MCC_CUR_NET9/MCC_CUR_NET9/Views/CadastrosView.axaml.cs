using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.ViewModels;

namespace MCC_CUR_NET9.Views;

public partial class CadastrosView : UserControl
{
    public CadastrosView()
    {
        AvaloniaXamlLoader.Load(this);
        var vm = new CadastrosViewModel();
        DataContext = vm;
        // Tenta obter o MainWindowViewModel do DataContext do MainWindow
        if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
            desktop.MainWindow?.DataContext is MCC_CUR_NET9.ViewModels.MainWindowViewModel mainVm)
        {
            vm.CursilhoPadrao = mainVm.CursilhoPadrao;
            mainVm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                {
                    vm.CursilhoPadrao = mainVm.CursilhoPadrao;
                }
            };
        }
    }
}