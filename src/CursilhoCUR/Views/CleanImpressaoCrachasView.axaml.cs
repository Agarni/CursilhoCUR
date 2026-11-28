using Avalonia.Controls;
using CursilhoCUR.ViewModels;

namespace CursilhoCUR.Views;

public partial class CleanImpressaoCrachasView : UserControl
{
    public CleanImpressaoCrachasView()
    {
        DataContext = new FunctionalImpressaoCrachasViewModel();
        InitializeComponent();
    }
}