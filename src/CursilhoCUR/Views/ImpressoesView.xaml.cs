using Avalonia.Controls;
using CursilhoCUR.ViewModels;

namespace CursilhoCUR.Views;

public partial class ImpressoesView : UserControl
{
    public ImpressoesView()
    {
        DataContext = new FunctionalImpressoesViewModel();
        InitializeComponent();
    }
}