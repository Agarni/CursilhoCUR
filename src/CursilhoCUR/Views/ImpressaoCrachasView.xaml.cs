using Avalonia.Controls;
using CursilhoCUR.ViewModels;

namespace CursilhoCUR.Views;

public partial class ImpressaoCrachasView : UserControl
{
    public ImpressaoCrachasView()
    {
        var vm = new FunctionalImpressaoCrachasViewModel();
        DataContext = vm;
        Loaded += (_, _) =>
        {
            var storage = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (storage != null) vm.SetStorageProvider(storage);
        };
        InitializeComponent();
    }
}