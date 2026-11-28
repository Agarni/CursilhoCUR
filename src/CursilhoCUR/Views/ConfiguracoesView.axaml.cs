using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CursilhoCUR.ViewModels;

namespace CursilhoCUR.Views;

public partial class ConfiguracoesView : UserControl
{
    public ConfiguracoesView()
    {
        var vm = new ConfiguracoesViewModel();
        DataContext = vm;
        AvaloniaXamlLoader.Load(this);

        Loaded += (_, _) =>
        {
            var storageProvider = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (storageProvider != null)
                vm.SetStorageProvider(storageProvider);
        };
    }
}

