using Avalonia.Controls;
using MCC_CUR_NET9.ViewModels.GED;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class CursilhosView : UserControl
    {
        public CursilhosView()
        {
            DataContext = new CursilhosViewModel();
            InitializeComponent();
        }
    }
}