using Avalonia.Controls;
using CursilhoCUR.ViewModels;

namespace CursilhoCUR.Views;

public partial class ImpressaoCrachasView : UserControl
{
    public ImpressaoCrachasView()
    {
        DataContext = new FunctionalImpressaoCrachasViewModel();
        InitializeComponent();
    }
}