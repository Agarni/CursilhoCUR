using Avalonia.Controls;
using CursilhoCUR.ViewModels;

namespace CursilhoCUR.Views;

public partial class CleanImpressoesView : UserControl
{
    public CleanImpressoesView()
    {
        DataContext = new FunctionalImpressoesViewModel();
        InitializeComponent();
    }
}