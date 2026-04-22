using Avalonia.Controls;
using MCC_CUR_NET9.ViewModels;

namespace MCC_CUR_NET9.Views;

public partial class ImpressaoCrachasView : UserControl
{
    public ImpressaoCrachasView()
    {
        DataContext = new FunctionalImpressaoCrachasViewModel();
        InitializeComponent();
    }
}