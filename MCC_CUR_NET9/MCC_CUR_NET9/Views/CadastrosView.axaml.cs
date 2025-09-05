using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.ViewModels;

namespace MCC_CUR_NET9.Views;

public partial class CadastrosView : UserControl
{
    public CadastrosView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new CadastrosViewModel();
    }
}